using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The selected view determines whether an administrator can edit a minimum or discard a unit.
   public partial class BloodStockForm : Form
   {
      public BloodStockForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Style.ListLayout(this,card,records,result,notice);
         view.AccessibleName = "Inventory view";
         group.AccessibleName = "Blood group";
         minimum.AccessibleName = "Minimum units";
         view.Items.AddRange(new [] {"Unit register","Blood availability","Low stock","Expired units","Near expiry","Movement history"});
         group.Items.Add("All groups");
         group.Items.AddRange(Rules.Groups);
         view.SelectedIndex = group.SelectedIndex = 0;
         view.SelectedIndexChanged += (s,e) => Reload();
         group.SelectedIndexChanged += (s,e) => Reload();
         minimumLabel.Visible = minimum.Visible = setMinimum.Visible = action0.Visible = false;
         records.SelectionChanged += (s,e) => ShowMinimum();
         setMinimum.Click += (s,e) => Style.Try(this,() =>
         {
            string label = Style.Selected(records)["ABO"].ToString();
            int count = 0;
            Style.Check(minimum, () => Rules.Require(int.TryParse(minimum.Text,out count) &&
               count >= 1 && count <= 999,"Enter a whole number between 1 and 999."));
            Program.Session.SetMinimum(label, count);
            Reload("Minimum updated for " + label + ".");
         }, notice);
         Load += (s,e) => Reload();
         refresh.Click += (s,e) => Reload();
         create.Click += (s,e) =>
         {
            using (var form = new CollectionForm())
               if (form.ShowDialog(this)==DialogResult.OK) Reload("Collection recorded. Review it under Donations.");
         };
         action0.Click += (s,e) => Style.Try(this,() =>
         {
            int id = Style.Id(records);

            if (!Style.Confirm(this,"Permanently discard unit #"+id+"?")) return;
            Program.Session.Discard(id);
            Reload("Unit discarded. Movement recorded.");
         },notice);
      }
      private void ShowMinimum()
      {
         DataRowView row = records.CurrentRow?.DataBoundItem as DataRowView;
         bool show = Program.Session.Current?.IsAdmin == true && row != null &&
            row.DataView.Table.Columns.Contains("Minimum") && view.Text == "Blood availability";
         minimumLabel.Visible = minimum.Visible = setMinimum.Visible = show;
         if (!show) return;
         minimumLabel.Text = row["ABO"] + " / Minimum units";
         minimum.Text = row["Minimum"].ToString();
      }
      private void Reload(string feedback = "")
      {
         Style.ReadList(this,records,refresh,result,notice,() =>
         {
            DataTable data = Program.Session.Report(view.Text);
            if (group.SelectedIndex>0)
            {
               var filtered = data.Clone();
               foreach (DataRow row in data.Rows)
                 if (row["ABO"].ToString()==group.Text) filtered.ImportRow(row);
               data = filtered;
            }
            Style.Bind(records,data);
            ShowMinimum();
            result.Text = Style.Count(data.Rows.Count,"records",group.SelectedIndex>0);
            action0.Visible = Program.Session.Current.IsAdmin &&
               (view.Text=="Unit register" || view.Text=="Near expiry" || view.Text=="Expired units");
            notice.ForeColor = Style.Muted;
            notice.Text = "Available units exclude expired and unapproved stock. Near expiry means the next 7 days.";
         },feedback);
         if (!records.Enabled) minimumLabel.Visible = minimum.Visible = setMinimum.Visible = action0.Visible = false;
      }
   }
}
