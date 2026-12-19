using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class PasswordForm
    {
        private Panel card;
        private Label title;
        private Label description;
        private Label currentLabel;
        private Panel currentFrame;
        private TextBox current;
        private Label passwordLabel;
        private Panel passwordFrame;
        private TextBox password;
        private Label confirmLabel;
        private Panel confirmFrame;
        private TextBox confirm;
        private Label notice;
        private Button cancel;
        private Button save;

        private void InitializeComponent()
        {
            this.card = new Panel();
            this.title = new Label();
            this.description = new Label();
            this.currentLabel = new Label();
            this.currentFrame = new Panel();
            this.current = new TextBox();
            this.passwordLabel = new Label();
            this.passwordFrame = new Panel();
            this.password = new TextBox();
            this.confirmLabel = new Label();
            this.confirmFrame = new Panel();
            this.confirm = new TextBox();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 435);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "PasswordForm";
            this.Text = "Change password   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 411);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Change password";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "Use 8 or more characters with at least one letter and one digit.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // currentLabel
            currentLabel.Name = "currentLabel";
            currentLabel.Location = new Point(29, 107);
            currentLabel.Size = new Size(554, 24);
            currentLabel.TabIndex = 2;
            currentLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            currentLabel.Text = "Current password";
            currentLabel.AutoEllipsis = true;
            currentLabel.TextAlign = ContentAlignment.MiddleLeft;
            currentLabel.UseMnemonic = false;

            // currentFrame
            currentFrame.Name = "currentFrame";
            currentFrame.Location = new Point(29, 135);
            currentFrame.Size = new Size(554, 43);
            currentFrame.TabIndex = 3;
            currentFrame.Tag = "field";

            // current
            current.Name = "current";
            current.Location = new Point(11, 10);
            current.Size = new Size(532, 26);
            current.TabIndex = 0;
            current.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            current.BorderStyle = BorderStyle.None;
            current.MaxLength = 128;
            current.UseSystemPasswordChar = true;

            // passwordLabel
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Location = new Point(29, 197);
            passwordLabel.Size = new Size(265, 24);
            passwordLabel.TabIndex = 4;
            passwordLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            passwordLabel.Text = "New password";
            passwordLabel.AutoEllipsis = true;
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            passwordLabel.UseMnemonic = false;

            // passwordFrame
            passwordFrame.Name = "passwordFrame";
            passwordFrame.Location = new Point(29, 225);
            passwordFrame.Size = new Size(265, 43);
            passwordFrame.TabIndex = 5;
            passwordFrame.Tag = "field";

            // password
            password.Name = "password";
            password.Location = new Point(11, 10);
            password.Size = new Size(243, 26);
            password.TabIndex = 0;
            password.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            password.BorderStyle = BorderStyle.None;
            password.MaxLength = 128;
            password.UseSystemPasswordChar = true;

            // confirmLabel
            confirmLabel.Name = "confirmLabel";
            confirmLabel.Location = new Point(312, 197);
            confirmLabel.Size = new Size(271, 24);
            confirmLabel.TabIndex = 6;
            confirmLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            confirmLabel.Text = "Confirm password";
            confirmLabel.AutoEllipsis = true;
            confirmLabel.TextAlign = ContentAlignment.MiddleLeft;
            confirmLabel.UseMnemonic = false;

            // confirmFrame
            confirmFrame.Name = "confirmFrame";
            confirmFrame.Location = new Point(312, 225);
            confirmFrame.Size = new Size(271, 43);
            confirmFrame.TabIndex = 7;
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

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 284);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 8;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 341);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 9;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 341);
            save.Size = new Size(190, 42);
            save.TabIndex = 10;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Update password";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            confirmFrame.Controls.Add(confirm);

            passwordFrame.Controls.Add(password);

            currentFrame.Controls.Add(current);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(currentLabel);
            card.Controls.Add(currentFrame);
            card.Controls.Add(passwordLabel);
            card.Controls.Add(passwordFrame);
            card.Controls.Add(confirmLabel);
            card.Controls.Add(confirmFrame);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
