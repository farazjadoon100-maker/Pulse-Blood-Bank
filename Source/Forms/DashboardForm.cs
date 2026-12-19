using System;
using System.Drawing;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The selected module occupies the workspace and shares the current session.
   public partial class DashboardForm : Form
   {
      private Form page;
      private Button selected;
      public DashboardForm()
      {
         InitializeComponent();
         Style.Apply(this);
         MinimumSize = new Size(880,460);
         WindowState = FormWindowState.Maximized;
         Resize += (s,e) => LayoutSidebar();
         LayoutSidebar();
         Load += Start;
         navOverview.Click += (s,e) => Navigate(navOverview,new OverviewForm());
         navDonors.Click += (s,e) => Navigate(navDonors,new DonorForm());
         navDonations.Click += (s,e) => Navigate(navDonations,new DonationForm());
         navInventory.Click += (s,e) => Navigate(navInventory,new BloodStockForm());
         navRequests.Click += (s,e) => Navigate(navRequests,new BloodRequestForm());
         navStaff.Click += (s,e) => Navigate(navStaff,new StaffForm());
         navReports.Click += (s,e) => Navigate(navReports,new ReportsForm());
         navLogout.Click += (s,e) => Close();
         navPassword.Click += (s,e) =>
         {
            using (var dialog = new PasswordForm())
               if (dialog.ShowDialog(this)==DialogResult.OK)
                 MessageBox.Show(this,"Your password has been changed.");
         };
         FormClosed += (s,e) => Program.Session.Logout();
      }
      private void Start(object sender, EventArgs args)
      {
         User user = Program.Session.Current;

         if (user == null) { Close(); return; }
         userName.Text = user.Name;
         var tip = new ToolTip();
         tip.SetToolTip(userName,user.Name);
         Disposed += (s,e) => tip.Dispose();
         userRole.Text = user.Role;
         navStaff.Visible = user.IsAdmin;
         Navigate(navOverview,new OverviewForm());
      }
      // Keep one module visible. Opening it afresh also refreshes its database rows.
      private void Navigate(Button button, Form next)
      {
         if (button == navStaff && Program.Session.Current?.IsAdmin != true)
         {
            next.Dispose();
            return;
         }
         if (selected != null) Style.ButtonStyle(selected,"nav");
         if (page != null)
         {
            workspace.Controls.Remove(page);
            page.Dispose();
         }
         selected = button;
         Style.ButtonStyle(button,"active");
         page = next;
         page.TopLevel = false;
         page.StartPosition = FormStartPosition.Manual;
         page.Dock = DockStyle.Fill;
         workspace.Controls.Add(page);

         page.Show();
      }
      private void LayoutSidebar()
      {
         bool compact = ClientSize.Height < 600;
         int width = ClientSize.Width < 1050 ? 166 : 196;
         sidebar.Width = width;
         work.Visible = !compact;
         kind.Visible = !compact;
         logo.SetBounds(12,compact ? 4 : 15,42,compact ? 38 : 56);
         name.SetBounds(62,compact ? 3 : 15,width-65,36);
         kind.SetBounds(64,50,width-66,22);
         work.SetBounds(21,80,width-24,24);
         int y = compact ? 43 : 112;
         int step = compact ? Math.Clamp((sidebar.Height-174)/7,36,43) : 46;
         foreach (var button in new[] { navOverview,navDonors,navDonations,navInventory,navRequests,navReports,navStaff })
         {
            button.SetBounds(8,y,width-16,compact ? 35 : 40);
            y += step;
         }
         int h = compact ? 127 : 161;
         profile.SetBounds(0,sidebar.Height-h,width,h);
         userName.SetBounds(16,0,width-26,25);
         userRole.SetBounds(16,25,width-24,21);
         navPassword.SetBounds(8,compact ? 48 : 56,width-16,compact ? 36 : 40);
         navLogout.SetBounds(8,compact ? 86 : 104,width-16,compact ? 36 : 40);
      }
      public void ShowRequests(bool saved = false)
      {
         Navigate(navRequests,new BloodRequestForm { RequestJustSaved = saved });
      }
   }
}
