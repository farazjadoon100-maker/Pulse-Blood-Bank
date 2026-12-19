using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class RegisterForm
    {
        private Panel card;
        private Label title;
        private Label description;
        private Label fullNameLabel;
        private Panel fullNameFrame;
        private TextBox fullName;
        private Label usernameLabel;
        private Panel usernameFrame;
        private TextBox username;
        private Label emailLabel;
        private Panel emailFrame;
        private TextBox email;
        private Label contactLabel;
        private Panel contactFrame;
        private TextBox contact;
        private Label passwordLabel;
        private Panel passwordFrame;
        private TextBox password;
        private Label confirmLabel;
        private Panel confirmFrame;
        private TextBox confirm;
        private CheckBox show;
        private Label policy;
        private Label notice;
        private Button cancel;
        private Button save;

        private void InitializeComponent()
        {
            this.card = new Panel();
            this.title = new Label();
            this.description = new Label();
            this.fullNameLabel = new Label();
            this.fullNameFrame = new Panel();
            this.fullName = new TextBox();
            this.usernameLabel = new Label();
            this.usernameFrame = new Panel();
            this.username = new TextBox();
            this.emailLabel = new Label();
            this.emailFrame = new Panel();
            this.email = new TextBox();
            this.contactLabel = new Label();
            this.contactFrame = new Panel();
            this.contact = new TextBox();
            this.passwordLabel = new Label();
            this.passwordFrame = new Panel();
            this.password = new TextBox();
            this.confirmLabel = new Label();
            this.confirmFrame = new Panel();
            this.confirm = new TextBox();
            this.show = new CheckBox();
            this.policy = new Label();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 545);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "RegisterForm";
            this.Text = "Apply for staff access   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 521);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Apply for staff access";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "An administrator must approve your account before you can sign in.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // fullNameLabel
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Location = new Point(29, 103);
            fullNameLabel.Size = new Size(266, 24);
            fullNameLabel.TabIndex = 2;
            fullNameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            fullNameLabel.Text = "Full name";
            fullNameLabel.AutoEllipsis = true;
            fullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            fullNameLabel.UseMnemonic = false;

            // fullNameFrame
            fullNameFrame.Name = "fullNameFrame";
            fullNameFrame.Location = new Point(29, 131);
            fullNameFrame.Size = new Size(266, 43);
            fullNameFrame.TabIndex = 3;
            fullNameFrame.Tag = "field";

            // fullName
            fullName.Name = "fullName";
            fullName.Location = new Point(11, 10);
            fullName.Size = new Size(244, 26);
            fullName.TabIndex = 0;
            fullName.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            fullName.BorderStyle = BorderStyle.None;
            fullName.MaxLength = 100;

            // usernameLabel
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Location = new Point(312, 103);
            usernameLabel.Size = new Size(271, 24);
            usernameLabel.TabIndex = 4;
            usernameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            usernameLabel.Text = "Username";
            usernameLabel.AutoEllipsis = true;
            usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            usernameLabel.UseMnemonic = false;

            // usernameFrame
            usernameFrame.Name = "usernameFrame";
            usernameFrame.Location = new Point(312, 131);
            usernameFrame.Size = new Size(271, 43);
            usernameFrame.TabIndex = 5;
            usernameFrame.Tag = "field";

            // username
            username.Name = "username";
            username.Location = new Point(11, 10);
            username.Size = new Size(249, 26);
            username.TabIndex = 0;
            username.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            username.BorderStyle = BorderStyle.None;
            username.MaxLength = 50;

            // emailLabel
            emailLabel.Name = "emailLabel";
            emailLabel.Location = new Point(29, 192);
            emailLabel.Size = new Size(266, 24);
            emailLabel.TabIndex = 6;
            emailLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            emailLabel.Text = "Email";
            emailLabel.AutoEllipsis = true;
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            emailLabel.UseMnemonic = false;

            // emailFrame
            emailFrame.Name = "emailFrame";
            emailFrame.Location = new Point(29, 220);
            emailFrame.Size = new Size(266, 43);
            emailFrame.TabIndex = 7;
            emailFrame.Tag = "field";

            // email
            email.Name = "email";
            email.Location = new Point(11, 10);
            email.Size = new Size(244, 26);
            email.TabIndex = 0;
            email.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            email.BorderStyle = BorderStyle.None;
            email.MaxLength = 120;

            // contactLabel
            contactLabel.Name = "contactLabel";
            contactLabel.Location = new Point(312, 192);
            contactLabel.Size = new Size(271, 24);
            contactLabel.TabIndex = 8;
            contactLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            contactLabel.Text = "Contact number";
            contactLabel.AutoEllipsis = true;
            contactLabel.TextAlign = ContentAlignment.MiddleLeft;
            contactLabel.UseMnemonic = false;

            // contactFrame
            contactFrame.Name = "contactFrame";
            contactFrame.Location = new Point(312, 220);
            contactFrame.Size = new Size(271, 43);
            contactFrame.TabIndex = 9;
            contactFrame.Tag = "field";

            // contact
            contact.Name = "contact";
            contact.Location = new Point(11, 10);
            contact.Size = new Size(249, 26);
            contact.TabIndex = 0;
            contact.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            contact.BorderStyle = BorderStyle.None;
            contact.MaxLength = 25;

            // passwordLabel
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Location = new Point(29, 281);
            passwordLabel.Size = new Size(266, 24);
            passwordLabel.TabIndex = 10;
            passwordLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            passwordLabel.Text = "Password";
            passwordLabel.AutoEllipsis = true;
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            passwordLabel.UseMnemonic = false;

            // passwordFrame
            passwordFrame.Name = "passwordFrame";
            passwordFrame.Location = new Point(29, 309);
            passwordFrame.Size = new Size(266, 43);
            passwordFrame.TabIndex = 11;
            passwordFrame.Tag = "field";

            // password
            password.Name = "password";
            password.Location = new Point(11, 10);
            password.Size = new Size(244, 26);
            password.TabIndex = 0;
            password.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            password.BorderStyle = BorderStyle.None;
            password.MaxLength = 128;
            password.UseSystemPasswordChar = true;

            // confirmLabel
            confirmLabel.Name = "confirmLabel";
            confirmLabel.Location = new Point(312, 281);
            confirmLabel.Size = new Size(271, 24);
            confirmLabel.TabIndex = 12;
            confirmLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            confirmLabel.Text = "Confirm password";
            confirmLabel.AutoEllipsis = true;
            confirmLabel.TextAlign = ContentAlignment.MiddleLeft;
            confirmLabel.UseMnemonic = false;

            // confirmFrame
            confirmFrame.Name = "confirmFrame";
            confirmFrame.Location = new Point(312, 309);
            confirmFrame.Size = new Size(271, 43);
            confirmFrame.TabIndex = 13;
            confirmFrame.Tag = "field";

            // confirm
            confirm.Name = "confirm";
            confirm.Location = new Point(11, 10);
            confirm.Size = new Size(249, 26);
            confirm.TabIndex = 0;
            confirm.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            confirm.BorderStyle = BorderStyle.None;
            confirm.MaxLength = 128;
            confirm.UseSystemPasswordChar = true;

            // show
            show.Name = "show";
            show.Location = new Point(29, 361);
            show.Size = new Size(210, 28);
            show.TabIndex = 14;
            show.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            show.Text = "Show passwords";

            // policy
            policy.Name = "policy";
            policy.Location = new Point(251, 360);
            policy.Size = new Size(332, 28);
            policy.TabIndex = 15;
            policy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            policy.Text = "8+ characters, a letter and a digit";
            policy.Tag = "muted";
            policy.AutoEllipsis = true;
            policy.TextAlign = ContentAlignment.MiddleRight;
            policy.UseMnemonic = false;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 394);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 16;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 451);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 17;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 451);
            save.Size = new Size(190, 42);
            save.TabIndex = 18;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Apply";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            confirmFrame.Controls.Add(confirm);

            passwordFrame.Controls.Add(password);

            contactFrame.Controls.Add(contact);

            emailFrame.Controls.Add(email);

            usernameFrame.Controls.Add(username);

            fullNameFrame.Controls.Add(fullName);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(fullNameLabel);
            card.Controls.Add(fullNameFrame);
            card.Controls.Add(usernameLabel);
            card.Controls.Add(usernameFrame);
            card.Controls.Add(emailLabel);
            card.Controls.Add(emailFrame);
            card.Controls.Add(contactLabel);
            card.Controls.Add(contactFrame);
            card.Controls.Add(passwordLabel);
            card.Controls.Add(passwordFrame);
            card.Controls.Add(confirmLabel);
            card.Controls.Add(confirmFrame);
            card.Controls.Add(show);
            card.Controls.Add(policy);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
