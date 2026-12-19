using System;
using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // Restrict the donor list and require an explicit expiry date before recording a collection.
   public partial class CollectionForm : Form
   {
      public CollectionForm()
      {
         InitializeComponent();
         Style.Apply(this);
         units.Maximum = 50;
         collected.MaxDate = DateTime.Today;
         expires.ShowCheckBox = true;
         expires.Checked = false;
         Load += (s,e) => Style.Try(this,() =>
         {
            DataTable people = Program.Session.Donors();
            people.Columns.Add("Display",typeof(string));
            foreach (DataRow row in people.Rows)
               row["Display"] = "#"+row["ID"]+" / "+row["Name"]+" / "+row["ABO"];
            people.DefaultView.RowFilter = "Status='Active' AND Eligible='Yes'";
            donor.DisplayMember = "Display";
            donor.ValueMember = "ID";
            donor.DataSource = people.DefaultView;
            donor.SelectedIndex = -1;
            donorLabel.Text = "Donor and blood group ("+people.DefaultView.Count+" eligible)";
            notice.Text = people.DefaultView.Count==0 ? "No eligible donors available." : "Tick the expiry date and enter the recorded value.";
         },notice);
         cancel.Click += (s,e) => Close();
         save.Click += (s,e) => Style.Submit(this,save,notice,() =>
         {
            Style.Check(donor, () => Rules.Require(donor.SelectedIndex>=0,"Select an eligible donor."));
            Style.Check(reference, () => Rules.Text(reference.Text,"Collection reference",40));
            Style.Check(expires, () => Rules.Require(expires.Checked && expires.Value.Date > collected.Value.Date,
               "Tick expiry and select a date after collection."));
            var item = new Donation { DonorId=Convert.ToInt32(donor.SelectedValue), Reference=reference.Text,
               Collected=collected.Value.Date, Expires=expires.Value.Date, Units=(int)units.Value };
            Program.Session.Collect(item);
            DialogResult = DialogResult.OK;
         });
      }
   }
}
