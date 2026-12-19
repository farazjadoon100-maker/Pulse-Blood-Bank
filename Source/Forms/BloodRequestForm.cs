using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BloodBankSystem
{
    public partial class BloodRequestForm : Form
    {
        private readonly string[] headings = { "Pending", "Approved", "Closed" };
        private readonly ListBox[] lanes = new ListBox[3];
        private readonly Label[] captions = new Label[3];
        private readonly Dictionary<int,DataRow> requests = new Dictionary<int,DataRow>();
        private readonly Dictionary<string,int> stock = new Dictionary<string,int>();
        private readonly Font heading = Style.Font(12,true);
        private readonly Font bold = Style.Font(10,true);
        private readonly ToolTip detailsTip = new ToolTip();
        private int? selectedId;
        private bool binding;
        private bool loaded;
        private bool busy;
        private bool compact;
        public bool RequestJustSaved { get; set; }

        public BloodRequestForm()
        {
            InitializeComponent();
            selection.AutoEllipsis = true;
            BuildBoard();
            Style.Apply(this);
            Disposed += (s,e) => { detailsTip.Dispose(); heading.Dispose(); bold.Dispose(); };
            groupFilter.Items.Add("All groups");
            groupFilter.Items.AddRange(Rules.Groups);
            groupFilter.SelectedIndex = 0;
            Load += (s,e) =>
            {
                bool admin = Program.Session.Current?.IsAdmin == true;
                action0.Visible = action1.Visible = action2.Visible = action3.Visible = admin;
                Arrange();
                Reload(RequestJustSaved ? "Request submitted." : "");
            };
            Resize += (s,e) => Arrange();
            records.SelectionChanged += (s,e) =>
            {
                if (!binding && compact && records.CurrentRow?.DataBoundItem is DataRowView row)
                    SelectRequest(Convert.ToInt32(row["ID"]));
            };
            records.CellDoubleClick += (s,e) => { if (e.RowIndex >= 0) History(); };
            find.Click += (s,e) => Reload();
            groupFilter.SelectedIndexChanged += (s,e) => { if (!binding) Reload(); };
            reset.Click += (s,e) =>
            {
                binding = true;
                search.Clear();
                groupFilter.SelectedIndex = 0;
                binding = false;
                Reload();
                search.Focus();
            };
            create.Click += (s,e) => Add(new NewRequestForm());
            emergency.Click += (s,e) => Add(new EmergencyRequestForm());
            action0.Click += (s,e) => Change("Approved");
            action1.Click += (s,e) => Change("Rejected");
            action2.Click += (s,e) => Change("Cancelled");
            action3.Click += (s,e) => Change("Fulfilled");
            action4.Click += (s,e) => Style.Try(this,() =>
                DetailForm.Candidates(this,Selected()["ABO"].ToString()),notice);
            action5.Click += (s,e) => History();
            Arrange();
        }

        private void Arrange()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            bool shortPage = h < 560;
            int pad = shortPage ? 10 : 20;
            title.SetBounds(pad,10,w-420,40);
            emergency.SetBounds(w-pad-194,10,194,40);
            create.SetBounds(emergency.Left-175,10,163,40);
            subtitle.Visible = !shortPage;
            subtitle.SetBounds(pad,52,w-2*pad,25);
            int y = shortPage ? 60 : 86;
            card.SetBounds(pad,y,w-2*pad,h-y-pad);
            w = card.Width;
            h = card.Height;
            int box = Math.Clamp(w-462,160,450);
            searchFrame.SetBounds(12,12,box,42);
            search.Width = box-22;
            groupFilter.SetBounds(searchFrame.Right+10,20,118,28);
            find.SetBounds(groupFilter.Right+10,12,83,42);
            reset.SetBounds(find.Right+8,12,72,42);
            result.SetBounds(reset.Right+10,12,w-reset.Right-20,42);
            int bottom = h-80;
            Button[] actions = { action0,action1,action2,action3,action4,action5 };
            int[] sizes = { 92,76,141,69,116,83 };
            int x = 12;
            for (int i=0; i<actions.Length; i++)
            {
                actions[i].SetBounds(x,bottom,sizes[i],38);
                if (i>=4 || Program.Session.Current?.IsAdmin == true) x += sizes[i]+8;
            }
            notice.SetBounds(12,h-41,w-24,40);
            selection.SetBounds(12,bottom-32,w-24,30);
            board.SetBounds(8,63,w-16,bottom-98);
            records.SetBounds(12,63,w-24,bottom-98);
            bool useGrid = w < 892 || h < 404;
            if (compact != useGrid)
            {
                compact = useGrid;
                binding = true;
                board.Visible = !compact;
                records.Visible = compact;
                SyncSelection();
                binding = false;
            }
        }

        // Owner-drawn list items keep native keyboard navigation and independent scrolling.
        private void BuildBoard()
        {
            for (int i=0; i<3; i++)
            {
                var label = new Label { Text = headings[i], Dock = DockStyle.Fill, Font = heading,
                    TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(7,0,7,0) };
                var lane = new ListBox { Name = "lane"+i, AccessibleName = headings[i],
                    Dock = DockStyle.Fill, Margin = new Padding(6,0,6,0),
                    BorderStyle = BorderStyle.None, BackColor = Style.Canvas, ForeColor = Style.Ink,
                    DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 117, IntegralHeight = false,
                    TabIndex = i, DisplayMember = "Description" };
                lane.DrawItem += DrawCard;
                lane.SelectedIndexChanged += (s,e) =>
                {
                    if (!binding && !compact && lane.SelectedItem is RequestItem item)
                        SelectRequest(item.Id);
                };
                lane.DoubleClick += (s,e) => { if (lane.SelectedIndex >= 0) History(); };
                captions[i] = label;
                lanes[i] = lane;
                board.Controls.Add(label,i,0);
                board.Controls.Add(lane,i,1);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && loaded && selectedId.HasValue &&
                (records.ContainsFocus || lanes.Any(l => l.Focused && l.SelectedIndex >= 0)))
            {
                History();
                return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }

        private sealed class RequestItem
        {
            public int Id { get; }
            public string Description { get; }
            public RequestItem(DataRow row)
            {
                Id = Convert.ToInt32(row["ID"]);
                Description = $"#{Id}  {row["ABO"]}  ·  {row["Units"]} units, {row["Hospital"]}, " +
                    $"{row["Requested"]:dd MMM yyyy HH:mm}, {row["Priority"]}, {row["Status"]}";
            }
            public override string ToString() => Description;
        }

        private void DrawCard(object sender, DrawItemEventArgs e)
        {
            var lane = (ListBox)sender;
            if (e.Index < 0 || e.Index >= lane.Items.Count) return;
            var item = (RequestItem)lane.Items[e.Index];
            if (!requests.TryGetValue(item.Id,out var row)) return;
            var rect = Rectangle.Inflate(e.Bounds,-3,-4);
            bool chosen = selectedId == item.Id;
            using var border = new Pen(chosen ? Style.Red : Style.Line,chosen ? 2 : 1);
            using var fill = new SolidBrush(chosen ? Style.Pale : Color.White);
            e.Graphics.FillRectangle(fill,rect);
            e.Graphics.DrawRectangle(border,rect);
            void Draw(string text, int y, Color color, Font font)
            {
                var line = new Rectangle(rect.Left+10,rect.Top+y,rect.Width-20,23);
                TextRenderer.DrawText(e.Graphics,text,font,line,color,TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
            }
            string priority = row["Priority"].ToString();
            string unit = Convert.ToInt32(row["Units"]) == 1 ? "unit" : "units";
            Draw($"#{item.Id}    {row["ABO"]}    {row["Units"]} {unit}",7,Style.Ink,bold);
            Draw(row["Hospital"].ToString(),31,Style.Ink,Font);
            Draw($"{row["Requested"]:dd MMM yyyy, HH:mm}",54,Style.Muted,Font);
            Draw(priority+"   /   "+row["Status"],78,Style.Status(priority),bold);
            if (chosen && lane.Focused) ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(rect,-3,-3));
        }

        private static int Priority(DataRow row)
        {
            return row["Priority"].ToString() switch { "Critical" => 0, "Urgent" => 1, _ => 2 };
        }

        private static int Column(DataRow row)
        {
            return row["Status"].ToString() switch
            {
                "Pending" => 0, "Approved" => 1,
                "Rejected" or "Cancelled" or "Fulfilled" => 2,
                _ => throw new InputError("Unknown request status. Refresh the queue.")
            };
        }

        private void BindQueue(DataTable data, DataTable availability)
        {
            var rows = data.AsEnumerable()
                .Where(r => groupFilter.SelectedIndex == 0 || r.Field<string>("ABO") == groupFilter.Text)
                .OrderBy(Priority).ThenBy(r => r["Requested"]).ThenBy(r => r["ID"]).ToArray();
            var visible = data.Clone();
            int scroll = records.FirstDisplayedScrollingRowIndex;
            int[] tops = lanes.Select(l => l.TopIndex).ToArray();
            binding = true;
            foreach (var lane in lanes) lane.BeginUpdate();
            try
            {
                stock.Clear();
                foreach (DataRow r in availability.Rows) stock[r["ABO"].ToString()] = Convert.ToInt32(r["Units"]);
                requests.Clear();
                foreach (var lane in lanes) lane.Items.Clear();
                foreach (var row in rows)
                {
                    var item = new RequestItem(row);
                    requests.Add(item.Id,row);
                    lanes[Column(row)].Items.Add(item);
                    visible.ImportRow(row);
                }
                Style.Bind(records,visible);
                for (int i=0; i<3; i++) captions[i].Text = headings[i]+"  ("+lanes[i].Items.Count+")";
                if (!selectedId.HasValue || !requests.ContainsKey(selectedId.Value))
                    selectedId = rows.Length == 0 ? null : Convert.ToInt32(rows[0]["ID"]);
                SyncSelection();
                for (int i=0; i<3; i++)
                    if (tops[i]>=0 && tops[i]<lanes[i].Items.Count) lanes[i].TopIndex = tops[i];
                if (compact && scroll>=0 && scroll<records.RowCount) records.FirstDisplayedScrollingRowIndex = scroll;
                bool filtered = search.Text.Trim().Length>0 || groupFilter.SelectedIndex>0;
                result.Text = Style.Count(rows.Length,"requests",filtered);
                board.Enabled = records.Enabled = true;
                loaded = true;
                find.Text = "Search";
                notice.ForeColor = Style.Muted;
                notice.Text = "Search by ID, patient, hospital, group, priority or status. Closed includes fulfilled, rejected and cancelled requests.";
                UpdateActions();
            }
            finally
            {
                foreach (var lane in lanes) lane.EndUpdate();
                binding = false;
            }
        }

        private void SyncSelection()
        {
            foreach (var lane in lanes)
            {
                lane.ClearSelected();
                for (int i=0; i<lane.Items.Count; i++)
                    if (((RequestItem)lane.Items[i]).Id == selectedId) { lane.SelectedIndex = i; break; }
            }
            if (compact && selectedId.HasValue)
                foreach (DataGridViewRow row in records.Rows)
                    if (row.DataBoundItem is DataRowView view && Convert.ToInt32(view["ID"]) == selectedId)
                    {
                        records.CurrentCell = row.Cells["ID"];
                        break;
                    }
        }

        private void SelectRequest(int id)
        {
            if (!requests.ContainsKey(id)) return;
            selectedId = id;
            binding = true;
            if (!compact)
                foreach (var lane in lanes)
                    if (lane.SelectedItem is RequestItem item && item.Id != id) lane.ClearSelected();
            binding = false;
            UpdateActions();
        }

        private void UpdateActions()
        {
            DataRow row = null;
            if (loaded && selectedId.HasValue) requests.TryGetValue(selectedId.Value,out row);
            bool admin = Program.Session.Current?.IsAdmin == true;
            string status = row?["Status"].ToString();
            action0.Enabled = action1.Enabled = admin && status == "Pending";
            action3.Enabled = admin && status == "Approved";
            action2.Enabled = action0.Enabled || action3.Enabled;
            action4.Enabled = action5.Enabled = row != null;
            selection.Text = "";
            detailsTip.SetToolTip(selection,"");
            if (row == null) return;
            string group = row["ABO"].ToString();
            string text = stock.TryGetValue(group,out int count) ? count+" available" : "stock unknown";
            selection.Text = $"#{selectedId}   /   {group}   /   {text}   /   {row["Hospital"]}";
            detailsTip.SetToolTip(selection,selection.Text);
        }

        private DataRow Selected()
        {
            Rules.Require(loaded && selectedId.HasValue && requests.ContainsKey(selectedId.Value),"Select a request first.");
            return requests[selectedId.Value];
        }

        private void History()
        {
            Style.Try(this,() =>
            {
                int id = Convert.ToInt32(Selected()["ID"]);
                DetailForm.View(this,"Request history #"+id,Program.Session.History(id),"Events appear in the order recorded.");
            },notice);
        }

        private void Add(Form dialog)
        {
            using (dialog)
                if (dialog.ShowDialog(this) == DialogResult.OK) Reload("Request submitted.");
        }

        private void Change(string status)
        {
            if (busy) return;
            busy = true;
            try
            {
                Style.Try(this,() =>
                {
                    DataRow row = Selected();
                    int id = Convert.ToInt32(row["ID"]);
                    bool issue = status == "Fulfilled";
                    string prompt = $"Set request #{id} for {row["Patient"]} to {status}?";
                    if (issue) prompt = $"Issue {row["Units"]} unit(s) of {row["ABO"]} for request #{id} at {row["Hospital"]}?\n\n" +
                        "Confirm independent compatibility testing and professional medical approval. Group matching alone is insufficient.";
                    if (!Style.Confirm(this,prompt)) return;
                    Program.Session.Decide(id,status,issue);
                    Reload($"Request #{id} updated to {status}.");
                },notice);
            }
            finally { busy = false; }
        }

        private void Reload(string saved = "")
        {
            bool ok = Style.Try(this,() =>
            {
                var data = Program.Session.Requests(search.Text);
                var availability = Program.Session.Report("Blood availability");
                BindQueue(data,availability);
            },notice);
            if (IsDisposed) return;
            if (!ok)
            {
                find.Text = "Retry";
                loaded = false;
                UpdateActions();
                board.Enabled = records.Enabled = false;
                result.Text = "Read failed";
                notice.Text = (saved.Length > 0 ? saved+" " : "")+"Queue unavailable. Retry reloads the list only.";
            }
            else if (saved.Length>0) { notice.ForeColor = Style.Green; notice.Text = saved; }
        }
    }
}
