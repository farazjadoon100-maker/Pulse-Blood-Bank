using System.Windows.Forms;

namespace BloodBankSystem
{
   // The standard form fixes priority so it cannot accidentally create an emergency.
   public partial class NewRequestForm : Form
   {
      public NewRequestForm()
      {
         InitializeComponent();
         Style.Apply(this);
         RequestEditor.Connect(this,false,group,priority,patient,hospital,contact,units,
            stock,timestamp,notice,candidates,save,cancel);
      }
   }
}
