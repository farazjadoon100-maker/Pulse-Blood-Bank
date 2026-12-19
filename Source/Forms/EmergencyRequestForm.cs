using System.Windows.Forms;
namespace BloodBankSystem
{
   // The shared editor restricts an emergency to Urgent or Critical priority.
   public partial class EmergencyRequestForm : Form
   {
      public EmergencyRequestForm()
      {
         InitializeComponent();
         Style.Apply(this);
         RequestEditor.Connect(this,true,group,priority,patient,hospital,contact,units,
            stock,timestamp,notice,candidates,save,cancel);
      }
   }
}
