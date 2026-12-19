using System.Windows.Forms;

namespace BloodBankSystem
{
   // Public applications do not supply a role or grant access to the workspace.
   public partial class RegisterForm : Form
   {
      public RegisterForm()
      {
         InitializeComponent();
         Style.Apply(this);
         cancel.Click += (s,e) => Close();
         show.CheckedChanged += (s,e) => password.UseSystemPasswordChar = confirm.UseSystemPasswordChar = !show.Checked;
         save.Click += (s,e) => Style.Submit(this,save,notice,() =>
         {
            Style.CheckStaff(fullName,username,email,contact);
            Style.CheckPassword(password,confirm);
            var person = new Staff { Name=fullName.Text, Username=username.Text, Email=email.Text, Phone=contact.Text };
            Program.Session.Register(person,password.Text,confirm.Text);
            DialogResult = DialogResult.OK;
         });
      }
   }
}
