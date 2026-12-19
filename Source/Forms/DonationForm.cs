using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // Administrative review changes all held units in one transaction.
   public partial class DonationForm : Form
   {
      public DonationForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Style.ListLayout(this,card,records,result,notice);
         Load += (s,e) =>
         {
            action0.Visible = action1.Visible = Program.Session.Current.IsAdmin;
            Reload();
         };
         refresh.Click += (s,e) => Reload();
         create.Click += (s,e) =>
         {
            using (var form = new CollectionForm())
               if (form.ShowDialog(this)==DialogResult.OK) Reload("Donation recorded. All units are on hold.");
         };
         action0.Click += (s,e) => Review(true);
         action1.Click += (s,e) => Review(false);
      }
      private void Review(bool approved)
      {
         Style.Try(this,() =>
         {
            DataRow row = Style.Selected(records);
            string prompt = approved ? "Confirm documented screening approval and release " : "Reject and discard ";
            if (!Style.Confirm(this,prompt+row["Units"]+" unit(s) for "+row["Reference"] +"?")) return;
            Program.Session.Screen((int)row["ID"],approved);
            Reload(approved ? "Approved units released." : "Rejected units discarded.");
         },notice);
      }
      private void Reload(string feedback = "")
      {
         Style.ReadList(this,records,refresh,result,notice,() =>
         {
            DataTable rows = Program.Session.Donations();
            Style.Bind(records,rows);
            result.Text = rows.Rows.Count==0 ? "No collections yet" : rows.Rows.Count+" collections / "+rows.Select("Screening='Pending'").Length+" awaiting review";
            notice.ForeColor = Style.Muted;
            notice.Text = "Use the screening decision recorded by qualified personnel.";
         },feedback);
      }
   }
}
