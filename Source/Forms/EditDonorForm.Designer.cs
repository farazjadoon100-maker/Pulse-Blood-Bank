using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class EditDonorForm
    {
        private Panel card;
        private Label title;
        private Label description;
        private Label fullNameLabel;
        private Panel fullNameFrame;
        private TextBox fullName;
        private Label contactLabel;
        private Panel contactFrame;
        private TextBox contact;
        private Label ageLabel;
        private Panel ageFrame;
        private NumericUpDown age;
        private Label genderLabel;
        private Panel genderFrame;
        private ComboBox gender;
        private Label groupLabel;
        private Panel groupFrame;
        private ComboBox group;
        private Label addressLabel;
        private Panel addressFrame;
        private TextBox address;
        private CheckBox eligible;
        private CheckBox available;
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
            this.contactLabel = new Label();
            this.contactFrame = new Panel();
            this.contact = new TextBox();
            this.ageLabel = new Label();
            this.ageFrame = new Panel();
            this.age = new NumericUpDown();
            this.genderLabel = new Label();
            this.genderFrame = new Panel();
            this.gender = new ComboBox();
            this.groupLabel = new Label();
            this.groupFrame = new Panel();
            this.group = new ComboBox();
            this.addressLabel = new Label();
            this.addressFrame = new Panel();
            this.address = new TextBox();
            this.eligible = new CheckBox();
            this.available = new CheckBox();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 552);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "EditDonorForm";
            this.Text = "Donor profile   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 528);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Donor profile";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "Use demonstration data only. Eligibility is recorded by qualified staff.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // fullNameLabel
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Location = new Point(29, 104);
            fullNameLabel.Size = new Size(269, 24);
            fullNameLabel.TabIndex = 2;
            fullNameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            fullNameLabel.Text = "Full name";
            fullNameLabel.AutoEllipsis = true;
            fullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            fullNameLabel.UseMnemonic = false;

            // fullNameFrame
            fullNameFrame.Name = "fullNameFrame";
            fullNameFrame.Location = new Point(29, 132);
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

            // contactLabel
            contactLabel.Name = "contactLabel";
            contactLabel.Location = new Point(313, 104);
            contactLabel.Size = new Size(270, 24);
            contactLabel.TabIndex = 4;
            contactLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            contactLabel.Text = "Phone";
            contactLabel.AutoEllipsis = true;
            contactLabel.TextAlign = ContentAlignment.MiddleLeft;
            contactLabel.UseMnemonic = false;

            // contactFrame
            contactFrame.Name = "contactFrame";
            contactFrame.Location = new Point(313, 132);
            contactFrame.Size = new Size(270, 43);
            contactFrame.TabIndex = 5;
            contactFrame.Tag = "field";

            // contact
            contact.Name = "contact";
            contact.Location = new Point(11, 10);
            contact.Size = new Size(248, 26);
            contact.TabIndex = 0;
            contact.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            contact.BorderStyle = BorderStyle.None;
            contact.MaxLength = 25;

            // ageLabel
            ageLabel.Name = "ageLabel";
            ageLabel.Location = new Point(29, 192);
            ageLabel.Size = new Size(117, 24);
            ageLabel.TabIndex = 6;
            ageLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ageLabel.Text = "Age";
            ageLabel.AutoEllipsis = true;
            ageLabel.TextAlign = ContentAlignment.MiddleLeft;
            ageLabel.UseMnemonic = false;

            // ageFrame
            ageFrame.Name = "ageFrame";
            ageFrame.Location = new Point(29, 220);
            ageFrame.Size = new Size(117, 43);
            ageFrame.TabIndex = 7;
            ageFrame.Tag = "field";

            // age
            age.Name = "age";
            age.Location = new Point(11, 8);
            age.Size = new Size(95, 26);
            age.TabIndex = 0;
            age.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            age.Maximum = new decimal(120);
            age.Minimum = new decimal(1);
            age.Value = new decimal(1);
            age.BorderStyle = BorderStyle.None;

            // genderLabel
            genderLabel.Name = "genderLabel";
            genderLabel.Location = new Point(161, 192);
            genderLabel.Size = new Size(183, 24);
            genderLabel.TabIndex = 8;
            genderLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            genderLabel.Text = "Gender";
            genderLabel.AutoEllipsis = true;
            genderLabel.TextAlign = ContentAlignment.MiddleLeft;
            genderLabel.UseMnemonic = false;

            // genderFrame
            genderFrame.Name = "genderFrame";
            genderFrame.Location = new Point(161, 220);
            genderFrame.Size = new Size(183, 43);
            genderFrame.TabIndex = 9;
            genderFrame.Tag = "field";

            // gender
            gender.Name = "gender";
            gender.Location = new Point(11, 8);
            gender.Size = new Size(161, 26);
            gender.TabIndex = 0;
            gender.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            gender.DropDownStyle = ComboBoxStyle.DropDownList;
            gender.FlatStyle = FlatStyle.Flat;

            // groupLabel
            groupLabel.Name = "groupLabel";
            groupLabel.Location = new Point(360, 192);
            groupLabel.Size = new Size(223, 24);
            groupLabel.TabIndex = 10;
            groupLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupLabel.Text = "Blood group";
            groupLabel.AutoEllipsis = true;
            groupLabel.TextAlign = ContentAlignment.MiddleLeft;
            groupLabel.UseMnemonic = false;

            // groupFrame
            groupFrame.Name = "groupFrame";
            groupFrame.Location = new Point(360, 220);
            groupFrame.Size = new Size(223, 43);
            groupFrame.TabIndex = 11;
            groupFrame.Tag = "field";

            // group
            group.Name = "group";
            group.Location = new Point(11, 8);
            group.Size = new Size(201, 26);
            group.TabIndex = 0;
            group.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            group.DropDownStyle = ComboBoxStyle.DropDownList;
            group.FlatStyle = FlatStyle.Flat;

            // addressLabel
            addressLabel.Name = "addressLabel";
            addressLabel.Location = new Point(29, 280);
            addressLabel.Size = new Size(554, 24);
            addressLabel.TabIndex = 12;
            addressLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            addressLabel.Text = "Address";
            addressLabel.AutoEllipsis = true;
            addressLabel.TextAlign = ContentAlignment.MiddleLeft;
            addressLabel.UseMnemonic = false;

            // addressFrame
            addressFrame.Name = "addressFrame";
            addressFrame.Location = new Point(29, 308);
            addressFrame.Size = new Size(554, 43);
            addressFrame.TabIndex = 13;
            addressFrame.Tag = "field";

            // address
            address.Name = "address";
            address.Location = new Point(11, 10);
            address.Size = new Size(532, 26);
            address.TabIndex = 0;
            address.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            address.BorderStyle = BorderStyle.None;
            address.MaxLength = 200;

            // eligible
            eligible.Name = "eligible";
            eligible.Location = new Point(30, 362);
            eligible.Size = new Size(265, 28);
            eligible.TabIndex = 14;
            eligible.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            eligible.Text = "Eligibility confirmed";

            // available
            available.Name = "available";
            available.Location = new Point(312, 362);
            available.Size = new Size(275, 28);
            available.TabIndex = 15;
            available.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            available.Text = "Available for contact";

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 401);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 16;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 458);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 17;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 458);
            save.Size = new Size(190, 42);
            save.TabIndex = 18;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Save donor";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            addressFrame.Controls.Add(address);

            groupFrame.Controls.Add(group);

            genderFrame.Controls.Add(gender);

            ageFrame.Controls.Add(age);

            contactFrame.Controls.Add(contact);

            fullNameFrame.Controls.Add(fullName);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(fullNameLabel);
            card.Controls.Add(fullNameFrame);
            card.Controls.Add(contactLabel);
            card.Controls.Add(contactFrame);
            card.Controls.Add(ageLabel);
            card.Controls.Add(ageFrame);
            card.Controls.Add(genderLabel);
            card.Controls.Add(genderFrame);
            card.Controls.Add(groupLabel);
            card.Controls.Add(groupFrame);
            card.Controls.Add(addressLabel);
            card.Controls.Add(addressFrame);
            card.Controls.Add(eligible);
            card.Controls.Add(available);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
