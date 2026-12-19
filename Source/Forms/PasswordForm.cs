using System.Windows.Forms;

namespace BloodBankSystem
{
   // Pass both new values to the service, which also verifies the current password.
   public partial class PasswordForm : Form
   {
      public PasswordForm()
      {
         InitializeComponent();
         Style.Apply(this);
         cancel.Click += (s,e) => Close();
         save.Click += (s,e) => Style.Submit(this,save,notice,() =>
         {
            Style.Check(current, () => Rules.Require(current.Text.Length>0,"Enter your current password."));
            Style.CheckPassword(password,confirm);
            Style.Check(password, () => Rules.Require(current.Text!=password.Text,"Choose a different password."));
            Program.Session.ChangePassword(current.Text,password.Text,confirm.Text);
            DialogResult = DialogResult.OK;
         });
      }
   }
}
