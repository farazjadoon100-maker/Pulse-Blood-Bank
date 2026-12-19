using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BloodBankSystem
{
    public partial class OverviewForm : Form
    {
        private readonly Timer clock = new Timer { Interval = 60000 };
        private readonly Panel[] metrics;
        private readonly Panel[] cards;
        private DateTime? updated;

        public OverviewForm()
        {
            InitializeComponent();
            Style.Apply(this);
            metrics = new[] { metric0, metric1, metric2, metric3 };
            cards = new[] { stock0, stock1, stock2, stock3, stock4, stock5, stock6, stock7 };
            Resize += (s,e) => Arrange();
            prayer.Resize += (s,e) => FitVerse();
            Load += (s,e) => { Arrange(); Reload(); if (!IsDisposed) clock.Start(); };
            refresh.Click += (s,e) => Reload();
            clock.Tick += (s,e) => Reload();
            Disposed += (s,e) => clock.Dispose();
            emergency.Click += (s,e) =>
            {
                using var dialog = new EmergencyRequestForm();
                if (dialog.ShowDialog(this) == DialogResult.OK && TopLevelControl is DashboardForm home)
                    home.ShowRequests(true);
            };
            Arrange();
        }

        // Use the three Designer fonts for every measurement, even when the text wraps.
        private int Measure(Label line, int width)
        {
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
            if (line == arabic2) flags |= TextFormatFlags.RightToLeft;
            return TextRenderer.MeasureText(line.Text, line.Font, new Size(width, 1000), flags).Height
                + (line == arabic2 ? 8 : 2);
        }

        private int VerseHeight(int width)
        {
            return Measure(arabic2,width) + Measure(translation2,width) + Measure(citation2,width);
        }

        private void FitVerse()
        {
            int width = Math.Max(1, prayer.Width - 20);
            int y = Math.Max(2, (prayer.Height - VerseHeight(width)) / 2);
            foreach (var line in new[] { arabic2, translation2, citation2 })
            {
                int height = Measure(line,width);
                line.SetBounds(10,y,width,height);
                y += height;
            }
        }

        private void Arrange()
        {
            bool small = ClientSize.Height < 555;
            int pad = small ? 10 : 20;
            int gap = small ? 6 : 12;
            int width = ClientSize.Width;
            header.Height = small ? 57 : 78;
            title.SetBounds(pad, small ? 0 : 5, 228, 36);
            stamp.SetBounds(pad, small ? 34 : 42, Math.Max(240,width-2*pad-302), small ? 22 : 31);
            emergency.SetBounds(width-pad-192, (header.Height-40)/2,192,40);
            refresh.SetBounds(emergency.Left-112,emergency.Top,100,40);
            body.SuspendLayout();
            body.Padding = new Padding(pad-gap/2,0,pad-gap/2,small ? 0 : 6);
            foreach (Control c in body.Controls) c.Margin = new Padding(gap/2);
            section.Margin = footnote.Margin = new Padding(gap/2,0,gap/2,0);
            int verse = VerseHeight(Math.Max(100,width-2*pad-40)) + (small ? 6 : 24) + gap;
            int totals = (small ? 88 : Math.Clamp(ClientSize.Height/6,102,138)) + gap;
            int heading = small ? 29 : 42;
            int foot = small ? 24 : 36;
            body.RowStyles[0].Height = verse;
            body.RowStyles[1].Height = totals;
            body.RowStyles[2].Height = heading;
            body.RowStyles[5].Height = foot;
            body.Height = Math.Max(viewport.ClientSize.Height,
                verse+totals+heading+foot+2*(gap+(small ? 54 : 68))+body.Padding.Bottom);
            body.ResumeLayout(true);
            FitVerse();
            stockTitle.SetBounds(0,0,225,section.Height);
            stockNote.SetBounds(226,0,Math.Max(0,section.Width-228),section.Height);
            for (int i=0; i<metrics.Length; i++)
            {
                var panel = metrics[i];
                int mid = panel.Height/2;
                int w = panel.Width-4;
                panel.Controls["metricName"+i].SetBounds(2,mid-43,w,22);
                panel.Controls["value"+i].SetBounds(2,mid-21,w,42);
                panel.Controls["detail"+i].SetBounds(2,mid+21,w,22);
            }
            for (int i=0; i<cards.Length; i++)
            {
                var card = cards[i];
                int split = Math.Max(55,card.Width*37/100);
                int y = card.Height/2;
                card.Controls["group"+i].SetBounds(1,0,split,card.Height);
                card.Controls["units"+i].SetBounds(split,y-23,card.Width-split-3,24);
                card.Controls["state"+i].SetBounds(split,y+1,card.Width-split-3,22);
            }
        }

        private void Reload()
        {
            if (!refresh.Enabled) return;
            refresh.Enabled = false;
            bool ok = Style.Try(this, () =>
            {
                var totals = Program.Session.Report("Dashboard");
                var stock = Program.Session.Report("Blood availability");
                Display(totals.Rows[0], stock);
            },stamp);
            if (IsDisposed) return;
            refresh.Enabled = true;
            if (!ok)
            {
                refresh.Text = "Retry";
                stamp.ForeColor = Style.Red;
                stamp.Text = updated.HasValue ? "Refresh failed. Last update " + updated.Value.ToString("dd MMM, HH:mm:ss")
                    : "Data unavailable. Check MySQL and retry.";
            }
        }

        // Validate both reports before changing any displayed value. Zero is a valid count.
        private void Display(DataRow totals, DataTable stock)
        {
            int Count(string key) => Convert.ToInt32(totals[key]);
            var values = new[] { Count("donors"), Count("units"), Count("pending"), Count("completed") };
            int expired = Count("expired");
            var details = new[] {
                $"{Count("active_staff")} of {Count("staff")} staff active",
                $"{Count("near_expiry")} near expiry",
                $"{Count("emergencies")} open emergencies",
                expired + (expired == 1 ? " expired unit" : " expired units")
            };
            string note = $"{Count("low_stock")} low-stock groups  /  {Count("unavailable")} unavailable";
            var byGroup = stock.AsEnumerable().ToDictionary(r => r.Field<string>("ABO"));
            var rows = Rules.Groups.Select(group =>
            {
                var row = byGroup[group];
                int count = Convert.ToInt32(row["Units"]);
                string status = row.Field<string>("Status");
                Rules.Choice(status,"Available","Low stock","Unavailable");
                return (group,count,status);
            }).ToArray();

            for (int i=0; i<metrics.Length; i++)
            {
                metrics[i].Controls["value"+i].Text = values[i].ToString();
                metrics[i].Controls["detail"+i].Text = details[i];
            }
            stockNote.Text = note;
            for (int i=0; i<cards.Length; i++)
            {
                var (group,count,status) = rows[i];
                var labels = cards[i].Controls;
                labels["group"+i].Text = group;
                labels["units"+i].Text = count + (count == 1 ? " unit" : " units");
                labels["state"+i].Text = status;
                labels["state"+i].ForeColor = Style.Status(status);
            }
            refresh.Text = "Refresh";
            updated = DateTime.Now;
            stamp.ForeColor = Style.Muted;
            stamp.Text = "Updated " + updated.Value.ToString("dd MMM yyyy, HH:mm:ss");
        }
    }
}
