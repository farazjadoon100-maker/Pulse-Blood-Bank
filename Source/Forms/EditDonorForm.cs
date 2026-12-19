using System;
using System.Data;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // A new record keeps ID zero. An existing record keeps the ID loaded from the grid.
   public partial class EditDonorForm : Form
   {
      private int id;
      public EditDonorForm()
      {
         InitializeComponent();
         Style.Apply(this);
         group.Items.AddRange(Rules.Groups);
         gender.Items.AddRange(new [] {"Unspecified","Female","Male","Other"});
         gender.SelectedIndex = 0;
         age.Value = 18;
         cancel.Click += (s,e) => Close();
         save.Click += (s,e) => Style.Submit(this,save,notice,() =>
         {
            Style.Check(fullName, () => Rules.Text(fullName.Text,"Full name",100));
            Style.Check(contact, () => Rules.Phone(contact.Text));
            Style.Check(group, () => Rules.Require(group.SelectedIndex >= 0,"Choose a blood group."));
            Style.Check(address, () => Rules.Text(address.Text,"Address",200));
            var donor = new Donor { Id=id, Name=fullName.Text, Phone=contact.Text, Age=(int)age.Value,
               Gender=gender.Text, Group=group.Text, Address=address.Text, Eligible=eligible.Checked,
               Available=available.Checked };
            Program.Session.SaveDonor(donor);
            DialogResult = DialogResult.OK;
         });
      }
      public EditDonorForm(DataRow row) : this()
      {
         id = (int)row["ID"];
         fullName.Text = row["Name"].ToString();
         contact.Text = row["Phone"].ToString();
         group.SelectedItem = row["ABO"].ToString();
         gender.SelectedItem = row["Gender"].ToString();
         age.Value = Convert.ToDecimal(row["Age"]);
         address.Text = row["Address"].ToString();
         eligible.Checked = row["Eligible"].ToString()=="Yes";
         available.Checked = row["Available"].ToString()=="Yes";
      }
   }
}
