using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class LoginForm
    {
        private Panel brand;
        private Label brandName;
        private PictureBox logo;
        private Label tagline;
        private Label serve;
        private Panel card;
        private Label title;
        private Label intro;
        private Label usernameLabel;
        private Panel usernameFrame;
        private TextBox username;
        private Label passwordLabel;
        private Panel passwordFrame;
        private TextBox password;
        private CheckBox remember;
        private CheckBox showPassword;
        private Label notice;
        private Button signIn;
        private Button register;
        private Label privacy;

        private void InitializeComponent()
        {
            this.brand = new Panel();
            this.brandName = new Label();
            this.logo = new PictureBox();
            this.tagline = new Label();
            this.serve = new Label();
            this.card = new Panel();
            this.title = new Label();
            this.intro = new Label();
            this.usernameLabel = new Label();
            this.usernameFrame = new Panel();
            this.username = new TextBox();
            this.passwordLabel = new Label();
            this.passwordFrame = new Panel();
            this.password = new TextBox();
            this.remember = new CheckBox();
            this.showPassword = new CheckBox();
            this.notice = new Label();
            this.signIn = new Button();
            this.register = new Button();
            this.privacy = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(974, 594);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "LoginForm";
            this.Text = "Sign in   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // brand
            brand.Name = "brand";
            brand.Location = new Point(16, 16);
            brand.Size = new Size(436, 562);
            brand.TabIndex = 0;
            brand.Tag = "brand";

            // brandName
            brandName.Name = "brandName";
            brandName.Location = new Point(20, 27);
            brandName.Size = new Size(396, 32);
            brandName.TabIndex = 0;
            brandName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            brandName.Text = "P U L S E    /    B L O O D   B A N K";
            brandName.Tag = "accent";
            brandName.AutoEllipsis = true;
            brandName.TextAlign = ContentAlignment.MiddleCenter;
            brandName.UseMnemonic = false;

            // logo
            logo.Name = "logo";
            logo.Location = new Point(82, 76);
            logo.Size = new Size(272, 278);
            logo.TabIndex = 1;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabStop = false;
            logo.BackColor = Color.Transparent;

            // tagline
            tagline.Name = "tagline";
            tagline.Location = new Point(22, 359);
            tagline.Size = new Size(392, 108);
            tagline.TabIndex = 2;
            tagline.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            tagline.Text = "Donate Blood.\nSave Lives.";
            tagline.AutoEllipsis = true;
            tagline.TextAlign = ContentAlignment.MiddleCenter;
            tagline.UseMnemonic = false;

            // serve
            serve.Name = "serve";
            serve.Location = new Point(20, 476);
            serve.Size = new Size(396, 35);
            serve.TabIndex = 3;
            serve.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            serve.Text = "Serve Humanity.";
            serve.Tag = "accent";
            serve.AutoEllipsis = true;
            serve.TextAlign = ContentAlignment.MiddleCenter;
            serve.UseMnemonic = false;

            // card
            card.Name = "card";
            card.Location = new Point(465, 16);
            card.Size = new Size(493, 562);
            card.TabIndex = 1;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(38, 32);
            title.Size = new Size(416, 56);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Welcome back";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // intro
            intro.Name = "intro";
            intro.Location = new Point(40, 94);
            intro.Size = new Size(423, 35);
            intro.TabIndex = 1;
            intro.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            intro.Text = "Sign in to the Blood Bank Management System.";
            intro.Tag = "muted";
            intro.AutoEllipsis = true;
            intro.TextAlign = ContentAlignment.MiddleLeft;
            intro.UseMnemonic = false;

            // usernameLabel
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Location = new Point(40, 146);
            usernameLabel.Size = new Size(413, 24);
            usernameLabel.TabIndex = 2;
            usernameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            usernameLabel.Text = "Username";
            usernameLabel.AutoEllipsis = true;
            usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            usernameLabel.UseMnemonic = false;

            // usernameFrame
            usernameFrame.Name = "usernameFrame";
            usernameFrame.Location = new Point(40, 174);
            usernameFrame.Size = new Size(413, 43);
            usernameFrame.TabIndex = 3;
            usernameFrame.Tag = "field";

            // username
            username.Name = "username";
            username.Location = new Point(11, 10);
            username.Size = new Size(391, 26);
            username.TabIndex = 0;
            username.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            username.BorderStyle = BorderStyle.None;
            username.MaxLength = 50;

            // passwordLabel
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Location = new Point(40, 231);
            passwordLabel.Size = new Size(413, 24);
            passwordLabel.TabIndex = 4;
            passwordLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            passwordLabel.Text = "Password";
            passwordLabel.AutoEllipsis = true;
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            passwordLabel.UseMnemonic = false;

            // passwordFrame
            passwordFrame.Name = "passwordFrame";
            passwordFrame.Location = new Point(40, 259);
            passwordFrame.Size = new Size(413, 43);
            passwordFrame.TabIndex = 5;
            passwordFrame.Tag = "field";

            // password
            password.Name = "password";
            password.Location = new Point(11, 10);
            password.Size = new Size(391, 26);
            password.TabIndex = 0;
            password.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            password.BorderStyle = BorderStyle.None;
            password.MaxLength = 128;
            password.UseSystemPasswordChar = true;

            // remember
            remember.Name = "remember";
            remember.Location = new Point(41, 312);
            remember.Size = new Size(198, 28);
            remember.TabIndex = 6;
            remember.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            remember.Text = "Remember me";

            // showPassword
            showPassword.Name = "showPassword";
            showPassword.Location = new Point(277, 312);
            showPassword.Size = new Size(177, 28);
            showPassword.TabIndex = 7;
            showPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            showPassword.Text = "Show password";

            // notice
            notice.Name = "notice";
            notice.Location = new Point(41, 346);
            notice.Size = new Size(413, 49);
            notice.TabIndex = 8;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // signIn
            signIn.Name = "signIn";
            signIn.Location = new Point(40, 403);
            signIn.Size = new Size(413, 49);
            signIn.TabIndex = 9;
            signIn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            signIn.Text = "Sign in";
            signIn.Tag = "primary";
            signIn.FlatStyle = FlatStyle.Flat;
            signIn.UseVisualStyleBackColor = false;

            // register
            register.Name = "register";
            register.Location = new Point(40, 466);
            register.Size = new Size(413, 46);
            register.TabIndex = 10;
            register.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            register.Text = "Apply for staff access";
            register.Tag = "secondary";
            register.FlatStyle = FlatStyle.Flat;
            register.UseVisualStyleBackColor = false;

            // privacy
            privacy.Name = "privacy";
            privacy.Location = new Point(40, 518);
            privacy.Size = new Size(413, 26);
            privacy.TabIndex = 11;
            privacy.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            privacy.Text = "Remember me saves your username only.";
            privacy.Tag = "muted";
            privacy.AutoEllipsis = true;
            privacy.TextAlign = ContentAlignment.MiddleCenter;
            privacy.UseMnemonic = false;
            this.AcceptButton = signIn;

            passwordFrame.Controls.Add(password);

            usernameFrame.Controls.Add(username);

            card.Controls.Add(title);
            card.Controls.Add(intro);
            card.Controls.Add(usernameLabel);
            card.Controls.Add(usernameFrame);
            card.Controls.Add(passwordLabel);
            card.Controls.Add(passwordFrame);
            card.Controls.Add(remember);
            card.Controls.Add(showPassword);
            card.Controls.Add(notice);
            card.Controls.Add(signIn);
            card.Controls.Add(register);
            card.Controls.Add(privacy);

            brand.Controls.Add(brandName);
            brand.Controls.Add(logo);
            brand.Controls.Add(tagline);
            brand.Controls.Add(serve);

            this.Controls.Add(brand);
            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
