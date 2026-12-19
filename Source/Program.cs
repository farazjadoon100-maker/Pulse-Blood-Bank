using System;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The application opens one dashboard per successful login.
   internal static class Program
   {
      internal static readonly Bank Session = new Bank();
      [STAThread]
      static void Main()
      {
         ApplicationConfiguration.Initialize();
         // Closing the workspace ends its session before another user can sign in.
         while (true)
         {
            using (var login = new LoginForm())
               if (login.ShowDialog() != DialogResult.OK) break;
            using (var dashboard = new DashboardForm()) dashboard.ShowDialog();
            Session.Logout();
         }
      }
   }
}
