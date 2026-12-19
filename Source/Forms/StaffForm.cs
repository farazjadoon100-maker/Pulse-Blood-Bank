using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   public partial class StaffForm : Form
   {
      public StaffForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Style.ListLayout(this,card,records,result,notice);
         Load += (s,e) => Reload();
         search.AccessibleName = "Search staff";
         find.Click += (s,e) => Reload();
         reset.Click += (s,e) => { search.Clear(); Reload(); };
         create.Click += (s,e) =>
         {
            using (var form = new RegisterForm())
               if (form.ShowDialog(this)==DialogResult.OK) { search.Clear(); Reload("New application awaiting approval."); }
         };
         action0.Click += (s,e) => Style.Try(this,() =>
         {
            Rules.Require(Style.Id(records)!=Program.Session.Current.Id,"Use Password to change your own password.");
            using (var form = new EditStaffForm(Style.Selected(records)))
               if (form.ShowDialog(this)==DialogResult.OK) Reload("Account updated.");
         },notice);
      }
      private void Reload(string feedback = "")
      {
         Style.ReadList(this,records,find,result,notice,() =>
         {
            DataTable rows = Program.Session.StaffList(search.Text);
            Style.Bind(records,rows);
            result.Text = rows.Rows.Count==0 ? Style.Count(0,"accounts",search.Text.Trim().Length>0) : rows.Rows.Count+" accounts / "+rows.Select("Status='Pending'").Length+" pending";
            notice.ForeColor = Style.Muted;
            notice.Text = "Search by name, username, email or account status.";
         },feedback);
      }
   }
}
