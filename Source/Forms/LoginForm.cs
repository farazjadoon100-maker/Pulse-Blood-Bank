using System;
using System.IO;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The saved username is optional. The password stays in this form until sign-in.
   public partial class LoginForm : Form
   {
      private readonly string file = Path.Combine(Environment.GetFolderPath(
         Environment.SpecialFolder.LocalApplicationData),"PulseBloodBank","username.txt");
      public LoginForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Load += ReadName;
         showPassword.CheckedChanged += (s,e) => password.UseSystemPasswordChar = ! showPassword.Checked;
         register.Click += (s,e) =>
         {
            using (var form = new RegisterForm())
               if (form.ShowDialog(this)==DialogResult.OK)
               {
                 notice.ForeColor = Style.Green;
                 notice.Text = "Application received. Wait for administrator approval.";
               }
         };
         signIn.Click += SignIn;
      }

      private void ReadName(object sender, EventArgs args)
      {
         try
         {
            if (!File.Exists(file)) return;
            username.Text = File.ReadAllText(file);
            remember.Checked = true;
            ActiveControl = password;
         }
         catch (Exception) { notice.Text = "Could not load the remembered username."; }
      }
      private void SignIn(object sender, EventArgs args)
      {
         if (!signIn.Enabled) return;
         signIn.Enabled = false;
         if (!Style.Try(this,() =>
         {
            Style.Check(username, () => Rules.Text(username.Text,"Username",50));
            Style.Check(password, () => Rules.Require(password.Text.Length>0,"Enter your password."));
            Program.Session.SignIn(username.Text,password.Text);
         },notice))
         {
            signIn.Enabled = true;
            if (username.Text.Trim().Length>0) { password.Focus(); password.SelectAll(); }
            return;
         }
         password.Clear();
         try
         {
            if (remember.Checked)
            {
               Directory.CreateDirectory(Path.GetDirectoryName(file));
               File.WriteAllText(file,username.Text.Trim());
            }
            else if (File.Exists(file)) File.Delete(file);
         }
         catch (Exception) { MessageBox.Show(this,"Could not update the saved username."); }
         DialogResult = DialogResult.OK;
      }
   }
}
