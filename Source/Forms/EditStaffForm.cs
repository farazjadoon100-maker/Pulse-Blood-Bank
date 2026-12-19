using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // A pending application must receive an explicit decision before it can be saved.
   public partial class EditStaffForm : Form
   {
      private int id;
      public EditStaffForm()
      {
         InitializeComponent();
         Style.Apply(this);
         role.Items.AddRange(new [] {"Staff","Administrator"});
         status.Items.AddRange(new [] {"Active","Inactive","Rejected"});
         cancel.Click += (s,e) => Close();
         save.Click += (s,e) => Style.Submit(this,save,notice,() =>
         {
            Style.CheckStaff(fullName,username,email,contact);
            Style.Check(role, () => Rules.Require(role.SelectedIndex>=0,"Choose a role."));
            Style.Check(status, () => Rules.Require(status.SelectedIndex>=0,"Choose an account status."));
            var account = new Staff { Id=id, Name=fullName.Text, Username=username.Text,
               Email=email.Text, Phone=contact.Text, Role=role.Text, Status=status.Text };
            if (!Style.Confirm(this,"Apply "+role.Text+" / "+status.Text+" to "+username.Text+"?")) return;
            Program.Session.EditStaff(account);
            DialogResult = DialogResult.OK;
         });
      }
      public EditStaffForm(DataRow row) : this()
      {
         id = (int)row["ID"];
         fullName.Text = row["Name"].ToString();
         username.Text = row["Username"].ToString();
         contact.Text = row["Phone"].ToString();
         email.Text = row["Email"].ToString();
         role.SelectedItem = row["Role"].ToString();
         string current = row["Status"].ToString();
         status.SelectedItem = current;
         if (current=="Pending") notice.Text = "Pending application. Choose Active to approve, or Rejected to decline.";
      }
   }
}
