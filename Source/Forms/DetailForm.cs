using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The same read-only dialog displays candidate lists and histories.
   public partial class DetailForm : Form
   {
      public DetailForm()
      {
         InitializeComponent();
         Style.Apply(this);
         close.Click += (s,e) => Close();
      }
      public static void View(Form owner, string caption, DataTable data, string note)
      {
         using (var dialog = new DetailForm())
         {
            dialog.title.Text = caption;
            dialog.notice.Text = data.Rows.Count+" record(s). "+note;
            dialog.Load += (s,e) => Style.Bind(dialog.records,data);
            dialog.ShowDialog(owner);
         }
      }
      public static void Candidates(Form owner, string group)
      {
         Rules.Choice(group,Rules.Groups);
         DataTable people = Program.Session.Donors("",group,true);
         DetailForm.View(owner,"Potential donors / "+group,people,
            "Contact list only. Verify eligibility and compatibility independently.");
      }
   }
}
