using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class EditStaffForm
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
        private Label roleLabel;
        private Panel roleFrame;
        private ComboBox role;
        private Label statusLabel;
        private Panel statusFrame;
        private ComboBox status;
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
            this.roleLabel = new Label();
            this.roleFrame = new Panel();
            this.role = new ComboBox();
            this.statusLabel = new Label();
            this.statusFrame = new Panel();
            this.status = new ComboBox();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 516);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "EditStaffForm";
            this.Text = "Staff account   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 492);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Staff account";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "Choose Active to approve an applicant. Review role changes carefully.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // fullNameLabel
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Location = new Point(29, 106);
            fullNameLabel.Size = new Size(269, 24);
            fullNameLabel.TabIndex = 2;
            fullNameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            fullNameLabel.Text = "Full name";
            fullNameLabel.AutoEllipsis = true;
            fullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            fullNameLabel.UseMnemonic = false;

            // fullNameFrame
            fullNameFrame.Name = "fullNameFrame";
            fullNameFrame.Location = new Point(29, 134);
            fullNameFrame.Size = new Size(269, 43);
            fullNameFrame.TabIndex = 3;
            fullNameFrame.Tag = "field";

            // fullName
            fullName.Name = "fullName";
            fullName.Location = new Point(11, 10);
            fullName.Size = new Size(247, 26);
            fullName.TabIndex = 0;
            fullName.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            fullName.BorderStyle = BorderStyle.None;
            fullName.MaxLength = 100;

            // usernameLabel
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Location = new Point(313, 106);
            usernameLabel.Size = new Size(269, 24);
            usernameLabel.TabIndex = 4;
            usernameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            usernameLabel.Text = "Username";
            usernameLabel.AutoEllipsis = true;
            usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            usernameLabel.UseMnemonic = false;

            // usernameFrame
            usernameFrame.Name = "usernameFrame";
            usernameFrame.Location = new Point(313, 134);
            usernameFrame.Size = new Size(269, 43);
            usernameFrame.TabIndex = 5;
            usernameFrame.Tag = "field";

            // username
            username.Name = "username";
            username.Location = new Point(11, 10);
            username.Size = new Size(247, 26);
            username.TabIndex = 0;
            username.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            username.BorderStyle = BorderStyle.None;
            username.MaxLength = 50;

            // emailLabel
            emailLabel.Name = "emailLabel";
            emailLabel.Location = new Point(29, 195);
            emailLabel.Size = new Size(269, 24);
            emailLabel.TabIndex = 6;
            emailLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            emailLabel.Text = "Email";
            emailLabel.AutoEllipsis = true;
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            emailLabel.UseMnemonic = false;

            // emailFrame
            emailFrame.Name = "emailFrame";
            emailFrame.Location = new Point(29, 223);
            emailFrame.Size = new Size(269, 43);
            emailFrame.TabIndex = 7;
            emailFrame.Tag = "field";

            // email
            email.Name = "email";
            email.Location = new Point(11, 10);
            email.Size = new Size(247, 26);
            email.TabIndex = 0;
            email.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            email.BorderStyle = BorderStyle.None;
            email.MaxLength = 120;

            // contactLabel
            contactLabel.Name = "contactLabel";
            contactLabel.Location = new Point(313, 195);
            contactLabel.Size = new Size(269, 24);
            contactLabel.TabIndex = 8;
            contactLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            contactLabel.Text = "Phone";
            contactLabel.AutoEllipsis = true;
            contactLabel.TextAlign = ContentAlignment.MiddleLeft;
            contactLabel.UseMnemonic = false;

            // contactFrame
            contactFrame.Name = "contactFrame";
            contactFrame.Location = new Point(313, 223);
            contactFrame.Size = new Size(269, 43);
            contactFrame.TabIndex = 9;
            contactFrame.Tag = "field";

            // contact
            contact.Name = "contact";
            contact.Location = new Point(11, 10);
            contact.Size = new Size(247, 26);
            contact.TabIndex = 0;
            contact.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            contact.BorderStyle = BorderStyle.None;
            contact.MaxLength = 25;

            // roleLabel
            roleLabel.Name = "roleLabel";
            roleLabel.Location = new Point(29, 284);
            roleLabel.Size = new Size(269, 24);
            roleLabel.TabIndex = 10;
            roleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            roleLabel.Text = "Role";
            roleLabel.AutoEllipsis = true;
            roleLabel.TextAlign = ContentAlignment.MiddleLeft;
            roleLabel.UseMnemonic = false;

            // roleFrame
            roleFrame.Name = "roleFrame";
            roleFrame.Location = new Point(29, 312);
            roleFrame.Size = new Size(269, 43);
            roleFrame.TabIndex = 11;
            roleFrame.Tag = "field";

            // role
            role.Name = "role";
            role.Location = new Point(11, 8);
            role.Size = new Size(247, 26);
            role.TabIndex = 0;
            role.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.FlatStyle = FlatStyle.Flat;

            // statusLabel
            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(313, 284);
            statusLabel.Size = new Size(269, 24);
            statusLabel.TabIndex = 12;
            statusLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            statusLabel.Text = "Account status";
            statusLabel.AutoEllipsis = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.UseMnemonic = false;

            // statusFrame
            statusFrame.Name = "statusFrame";
            statusFrame.Location = new Point(313, 312);
            statusFrame.Size = new Size(269, 43);
            statusFrame.TabIndex = 13;
            statusFrame.Tag = "field";

            // status
            status.Name = "status";
            status.Location = new Point(11, 8);
            status.Size = new Size(247, 26);
            status.TabIndex = 0;
            status.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            status.DropDownStyle = ComboBoxStyle.DropDownList;
            status.FlatStyle = FlatStyle.Flat;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 365);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 14;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 422);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 15;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 422);
            save.Size = new Size(190, 42);
            save.TabIndex = 16;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Save account";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            statusFrame.Controls.Add(status);

            roleFrame.Controls.Add(role);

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
            card.Controls.Add(roleLabel);
            card.Controls.Add(roleFrame);
            card.Controls.Add(statusLabel);
            card.Controls.Add(statusFrame);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
