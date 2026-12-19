using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The registry refreshes after a profile change so its grid reflects the committed data.
   public partial class DonorForm : Form
   {
      public DonorForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Style.ListLayout(this,card,records,result,notice);
         Load += (s,e) => { remove.Visible = action2.Visible = Program.Session.Current.IsAdmin; Reload(); };
         search.AccessibleName = "Search donors";
         find.Click += (s,e) => Reload();
         reset.Click += (s,e) => { search.Clear(); Reload(); };
         create.Click += (s,e) => Edit(false);
         action0.Click += (s,e) => Edit(true);
         action1.Click += (s,e) => Style.Try(this,() =>
            DetailForm.View(this,"Donation history",Program.Session.Donations(Style.Id(records)),
               "Last donation includes collections awaiting review."),notice);
         remove.Click += (s,e) => Style.Try(this,() =>
         {
            DataRow row = Style.Selected(records);
            if (!Style.Confirm(this, "Permanently delete the unused profile for " + row["Name"] + "?")) return;
            Program.Session.DeleteDonor((int)row["ID"]);
            Reload("Unused donor profile deleted.");
         },notice);
         action2.Click += (s,e) => Style.Try(this,() =>
         {
            DataRow row = Style.Selected(records);

            bool activate = row["Status"].ToString()=="Inactive";
            string change = activate ? "Reactivate " : "Deactivate ";
            if (!Style.Confirm(this,change+row["Name"]+"? Existing history will be retained.")) return;
            Program.Session.SetActive((int)row["ID"],activate);
            Reload("Donor status updated.");
         },notice);
      }
      private void Edit(bool existing)
      {
         Style.Try(this,() =>
         {
            using (var editor = existing ? new EditDonorForm(Style.Selected(records)) : new EditDonorForm())
               if (editor.ShowDialog(this)==DialogResult.OK) { search.Clear(); Reload("Donor saved."); }
         },notice);
      }
      private void Reload(string feedback = "")
      {
         Style.ReadList(this,records,find,result,notice,() =>
         {
            DataTable rows = Program.Session.Donors(search.Text);
            Style.Bind(records,rows);
            result.Text = Style.Count(rows.Rows.Count,"donors",search.Text.Trim().Length>0);
            notice.ForeColor = Style.Muted;
            notice.Text = "Select Edit profile to view age, gender and address.";
         },feedback);
      }
   }
}
