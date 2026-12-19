using System;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // Standard and emergency forms share validation while keeping distinct entry points.
   internal static class RequestEditor
   {
      public static void Connect(Form owner, bool emergency, ComboBox group, ComboBox priority,
         TextBox patient, TextBox hospital, TextBox contact, NumericUpDown units, Label stock,
         Label timestamp, Label notice, Button candidates, Button save, Button cancel)
      {
         priority.Items.AddRange(emergency ? new [] {"Critical","Urgent"} : new []
{"Standard"});
         priority.SelectedIndex = 0;
         priority.Enabled = emergency;
         units.Maximum = 100;
         group.Items.AddRange(Rules.Groups);
         stock.Text = "Choose a blood group";
         timestamp.Text = "Opened "+DateTime.Now.ToString("dd MMM yyyy, HH:mm")+" / MySQL records the submission time.";
         cancel.Click += (s,e) => owner.Close();
         group.SelectedIndexChanged += (s,e) => Style.Try(owner,() =>
         {
            stock.Text = "Stock unavailable";
            stock.ForeColor = Style.Red;
            int count = Program.Session.Available(group.Text);
            stock.Text = group.Text+" / "+count+(count==1 ? " unit available" : " units available");
            notice.Text = "";
            stock.ForeColor = count>0 ? Style.Green : Style.Red;
         },notice);
         candidates.Click += (s,e) => Style.Try(owner,() => DetailForm.Candidates(owner,group.Text),notice);
         save.Click += (s,e) => Style.Submit(owner,save,notice,() =>
         {
            Style.Check(patient, () => Rules.Text(patient.Text,"Patient name",100));
            Style.Check(hospital, () => Rules.Text(hospital.Text,"Hospital name",140));
            Style.Check(contact, () => Rules.Phone(contact.Text));
            Style.Check(group, () => Rules.Require(group.SelectedIndex>=0,"Choose a blood group."));
            var request = new BloodRequest { Patient=patient.Text, Hospital=hospital.Text, Phone=contact.Text,
               Group=group.Text, Units=(int)units.Value, Priority=priority.Text };
            Program.Session.Request(request);
            owner.DialogResult = DialogResult.OK;
         });
      }
   }
}
