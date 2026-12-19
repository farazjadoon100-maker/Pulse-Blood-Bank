using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class DashboardForm
    {
        private Panel sidebar;
        private PictureBox logo;
        private Label name;
        private Label kind;
        private Label work;
        private Button navOverview;
        private Button navDonors;
        private Button navDonations;
        private Button navInventory;
        private Button navRequests;
        private Button navReports;
        private Button navStaff;
        private Panel profile;
        private Label userName;
        private Label userRole;
        private Button navPassword;
        private Button navLogout;
        private Panel workspace;

        private void InitializeComponent()
        {
            this.sidebar = new Panel();
            this.logo = new PictureBox();
            this.name = new Label();
            this.kind = new Label();
            this.work = new Label();
            this.navOverview = new Button();
            this.navDonors = new Button();
            this.navDonations = new Button();
            this.navInventory = new Button();
            this.navRequests = new Button();
            this.navReports = new Button();
            this.navStaff = new Button();
            this.profile = new Panel();
            this.userName = new Label();
            this.userRole = new Label();
            this.navPassword = new Button();
            this.navLogout = new Button();
            this.workspace = new Panel();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1260, 710);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "DashboardForm";
            this.Text = "Workspace   |   Pulse Blood Bank";

            // sidebar
            sidebar.Name = "sidebar";
            sidebar.Location = new Point(0, 0);
            sidebar.Size = new Size(208, 710);
            sidebar.TabIndex = 0;
            sidebar.Tag = "nav";
            sidebar.Dock = DockStyle.Left;

            // logo
            logo.Name = "logo";
            logo.Location = new Point(14, 20);
            logo.Size = new Size(46, 55);
            logo.TabIndex = 0;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabStop = false;
            logo.BackColor = Color.Transparent;

            // name
            name.Name = "name";
            name.Location = new Point(65, 17);
            name.Size = new Size(139, 37);
            name.TabIndex = 1;
            name.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            name.Text = "Pulse";
            name.Tag = "light";
            name.AutoEllipsis = true;
            name.TextAlign = ContentAlignment.MiddleLeft;
            name.UseMnemonic = false;

            // kind
            kind.Name = "kind";
            kind.Location = new Point(67, 52);
            kind.Size = new Size(136, 22);
            kind.TabIndex = 2;
            kind.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            kind.Text = "BLOOD BANK";
            kind.Tag = "dim";
            kind.AutoEllipsis = true;
            kind.TextAlign = ContentAlignment.MiddleLeft;
            kind.UseMnemonic = false;

            // work
            work.Name = "work";
            work.Location = new Point(23, 98);
            work.Size = new Size(164, 27);
            work.TabIndex = 3;
            work.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            work.Text = "WORKSPACE";
            work.Tag = "dim";
            work.AutoEllipsis = true;
            work.TextAlign = ContentAlignment.MiddleLeft;
            work.UseMnemonic = false;

            // navOverview
            navOverview.Name = "navOverview";
            navOverview.Location = new Point(12, 132);
            navOverview.Size = new Size(184, 42);
            navOverview.TabIndex = 4;
            navOverview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navOverview.Text = "Overview";
            navOverview.Tag = "nav";
            navOverview.FlatStyle = FlatStyle.Flat;
            navOverview.UseVisualStyleBackColor = false;

            // navDonors
            navDonors.Name = "navDonors";
            navDonors.Location = new Point(12, 180);
            navDonors.Size = new Size(184, 42);
            navDonors.TabIndex = 5;
            navDonors.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navDonors.Text = "Donors";
            navDonors.Tag = "nav";
            navDonors.FlatStyle = FlatStyle.Flat;
            navDonors.UseVisualStyleBackColor = false;

            // navDonations
            navDonations.Name = "navDonations";
            navDonations.Location = new Point(12, 228);
            navDonations.Size = new Size(184, 42);
            navDonations.TabIndex = 6;
            navDonations.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navDonations.Text = "Donations";
            navDonations.Tag = "nav";
            navDonations.FlatStyle = FlatStyle.Flat;
            navDonations.UseVisualStyleBackColor = false;

            // navInventory
            navInventory.Name = "navInventory";
            navInventory.Location = new Point(12, 276);
            navInventory.Size = new Size(184, 42);
            navInventory.TabIndex = 7;
            navInventory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navInventory.Text = "Inventory";
            navInventory.Tag = "nav";
            navInventory.FlatStyle = FlatStyle.Flat;
            navInventory.UseVisualStyleBackColor = false;

            // navRequests
            navRequests.Name = "navRequests";
            navRequests.Location = new Point(12, 324);
            navRequests.Size = new Size(184, 42);
            navRequests.TabIndex = 8;
            navRequests.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navRequests.Text = "Requests";
            navRequests.Tag = "nav";
            navRequests.FlatStyle = FlatStyle.Flat;
            navRequests.UseVisualStyleBackColor = false;

            // navReports
            navReports.Name = "navReports";
            navReports.Location = new Point(12, 372);
            navReports.Size = new Size(184, 42);
            navReports.TabIndex = 9;
            navReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navReports.Text = "Reports";
            navReports.Tag = "nav";
            navReports.FlatStyle = FlatStyle.Flat;
            navReports.UseVisualStyleBackColor = false;

            // navStaff
            navStaff.Name = "navStaff";
            navStaff.Location = new Point(12, 420);
            navStaff.Size = new Size(184, 42);
            navStaff.TabIndex = 10;
            navStaff.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navStaff.Text = "Staff";
            navStaff.Tag = "nav";
            navStaff.FlatStyle = FlatStyle.Flat;
            navStaff.UseVisualStyleBackColor = false;

            // profile
            profile.Name = "profile";
            profile.Location = new Point(0, 514);
            profile.Size = new Size(208, 196);
            profile.TabIndex = 11;
            profile.Tag = "nav";

            // userName
            userName.Name = "userName";
            userName.Location = new Point(21, 3);
            userName.Size = new Size(175, 31);
            userName.TabIndex = 0;
            userName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            userName.Text = "User";
            userName.Tag = "light";
            userName.AutoEllipsis = true;
            userName.TextAlign = ContentAlignment.MiddleLeft;
            userName.UseMnemonic = false;

            // userRole
            userRole.Name = "userRole";
            userRole.Location = new Point(22, 34);
            userRole.Size = new Size(175, 23);
            userRole.TabIndex = 1;
            userRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            userRole.Text = "Role";
            userRole.Tag = "dim";
            userRole.AutoEllipsis = true;
            userRole.TextAlign = ContentAlignment.MiddleLeft;
            userRole.UseMnemonic = false;

            // navPassword
            navPassword.Name = "navPassword";
            navPassword.Location = new Point(12, 73);
            navPassword.Size = new Size(184, 42);
            navPassword.TabIndex = 2;
            navPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navPassword.Text = "Password";
            navPassword.Tag = "nav";
            navPassword.FlatStyle = FlatStyle.Flat;
            navPassword.UseVisualStyleBackColor = false;

            // navLogout
            navLogout.Name = "navLogout";
            navLogout.Location = new Point(12, 120);
            navLogout.Size = new Size(184, 42);
            navLogout.TabIndex = 3;
            navLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            navLogout.Text = "Sign out";
            navLogout.Tag = "nav";
            navLogout.FlatStyle = FlatStyle.Flat;
            navLogout.UseVisualStyleBackColor = false;

            // workspace
            workspace.Name = "workspace";
            workspace.Location = new Point(208, 0);
            workspace.Size = new Size(1052, 710);
            workspace.TabIndex = 1;
            workspace.Tag = "canvas";
            workspace.Dock = DockStyle.Fill;
            workspace.AutoScroll = false;

            profile.Controls.Add(userName);
            profile.Controls.Add(userRole);
            profile.Controls.Add(navPassword);
            profile.Controls.Add(navLogout);

            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(name);
            sidebar.Controls.Add(kind);
            sidebar.Controls.Add(work);
            sidebar.Controls.Add(navOverview);
            sidebar.Controls.Add(navDonors);
            sidebar.Controls.Add(navDonations);
            sidebar.Controls.Add(navInventory);
            sidebar.Controls.Add(navRequests);
            sidebar.Controls.Add(navReports);
            sidebar.Controls.Add(navStaff);
            sidebar.Controls.Add(profile);

            this.Controls.Add(workspace);
            this.Controls.Add(sidebar);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
