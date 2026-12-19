using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class CollectionForm
    {
        private Panel card;
        private Label title;
        private Label description;
        private Label donorLabel;
        private Panel donorFrame;
        private ComboBox donor;
        private Label referenceLabel;
        private Panel referenceFrame;
        private TextBox reference;
        private Label unitsLabel;
        private Panel unitsFrame;
        private NumericUpDown units;
        private Label collectedLabel;
        private Panel collectedFrame;
        private DateTimePicker collected;
        private Label expiresLabel;
        private Panel expiresFrame;
        private DateTimePicker expires;
        private Label notice;
        private Button cancel;
        private Button save;

        private void InitializeComponent()
        {
            this.card = new Panel();
            this.title = new Label();
            this.description = new Label();
            this.donorLabel = new Label();
            this.donorFrame = new Panel();
            this.donor = new ComboBox();
            this.referenceLabel = new Label();
            this.referenceFrame = new Panel();
            this.reference = new TextBox();
            this.unitsLabel = new Label();
            this.unitsFrame = new Panel();
            this.units = new NumericUpDown();
            this.collectedLabel = new Label();
            this.collectedFrame = new Panel();
            this.collected = new DateTimePicker();
            this.expiresLabel = new Label();
            this.expiresFrame = new Panel();
            this.expires = new DateTimePicker();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 519);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "CollectionForm";
            this.Text = "Record a donation   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 495);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Record a donation";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "Select an eligible donor. The group comes from the donor profile.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // donorLabel
            donorLabel.Name = "donorLabel";
            donorLabel.Location = new Point(29, 107);
            donorLabel.Size = new Size(553, 24);
            donorLabel.TabIndex = 2;
            donorLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            donorLabel.Text = "Donor and blood group";
            donorLabel.AutoEllipsis = true;
            donorLabel.TextAlign = ContentAlignment.MiddleLeft;
            donorLabel.UseMnemonic = false;

            // donorFrame
            donorFrame.Name = "donorFrame";
            donorFrame.Location = new Point(29, 135);
            donorFrame.Size = new Size(553, 43);
            donorFrame.TabIndex = 3;
            donorFrame.Tag = "field";

            // donor
            donor.Name = "donor";
            donor.Location = new Point(11, 8);
            donor.Size = new Size(531, 26);
            donor.TabIndex = 0;
            donor.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            donor.DropDownStyle = ComboBoxStyle.DropDownList;
            donor.FlatStyle = FlatStyle.Flat;

            // referenceLabel
            referenceLabel.Name = "referenceLabel";
            referenceLabel.Location = new Point(29, 197);
            referenceLabel.Size = new Size(326, 24);
            referenceLabel.TabIndex = 4;
            referenceLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            referenceLabel.Text = "Collection reference";
            referenceLabel.AutoEllipsis = true;
            referenceLabel.TextAlign = ContentAlignment.MiddleLeft;
            referenceLabel.UseMnemonic = false;

            // referenceFrame
            referenceFrame.Name = "referenceFrame";
            referenceFrame.Location = new Point(29, 225);
            referenceFrame.Size = new Size(326, 43);
            referenceFrame.TabIndex = 5;
            referenceFrame.Tag = "field";

            // reference
            reference.Name = "reference";
            reference.Location = new Point(11, 10);
            reference.Size = new Size(304, 26);
            reference.TabIndex = 0;
            reference.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            reference.BorderStyle = BorderStyle.None;
            reference.MaxLength = 40;

            // unitsLabel
            unitsLabel.Name = "unitsLabel";
            unitsLabel.Location = new Point(370, 197);
            unitsLabel.Size = new Size(212, 24);
            unitsLabel.TabIndex = 6;
            unitsLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            unitsLabel.Text = "Units";
            unitsLabel.AutoEllipsis = true;
            unitsLabel.TextAlign = ContentAlignment.MiddleLeft;
            unitsLabel.UseMnemonic = false;

            // unitsFrame
            unitsFrame.Name = "unitsFrame";
            unitsFrame.Location = new Point(370, 225);
            unitsFrame.Size = new Size(212, 43);
            unitsFrame.TabIndex = 7;
            unitsFrame.Tag = "field";

            // units
            units.Name = "units";
            units.Location = new Point(11, 8);
            units.Size = new Size(190, 26);
            units.TabIndex = 0;
            units.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            units.Maximum = new decimal(120);
            units.Minimum = new decimal(1);
            units.Value = new decimal(1);
            units.BorderStyle = BorderStyle.None;

            // collectedLabel
            collectedLabel.Name = "collectedLabel";
            collectedLabel.Location = new Point(29, 286);
            collectedLabel.Size = new Size(269, 24);
            collectedLabel.TabIndex = 8;
            collectedLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            collectedLabel.Text = "Collection date";
            collectedLabel.AutoEllipsis = true;
            collectedLabel.TextAlign = ContentAlignment.MiddleLeft;
            collectedLabel.UseMnemonic = false;

            // collectedFrame
            collectedFrame.Name = "collectedFrame";
            collectedFrame.Location = new Point(29, 314);
            collectedFrame.Size = new Size(269, 43);
            collectedFrame.TabIndex = 9;
            collectedFrame.Tag = "field";

            // collected
            collected.Name = "collected";
            collected.Location = new Point(11, 8);
            collected.Size = new Size(247, 26);
            collected.TabIndex = 0;
            collected.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            collected.Format = DateTimePickerFormat.Custom;
            collected.CustomFormat = "dd MMM yyyy";

            // expiresLabel
            expiresLabel.Name = "expiresLabel";
            expiresLabel.Location = new Point(313, 286);
            expiresLabel.Size = new Size(269, 24);
            expiresLabel.TabIndex = 10;
            expiresLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            expiresLabel.Text = "Recorded expiry date";
            expiresLabel.AutoEllipsis = true;
            expiresLabel.TextAlign = ContentAlignment.MiddleLeft;
            expiresLabel.UseMnemonic = false;

            // expiresFrame
            expiresFrame.Name = "expiresFrame";
            expiresFrame.Location = new Point(313, 314);
            expiresFrame.Size = new Size(269, 43);
            expiresFrame.TabIndex = 11;
            expiresFrame.Tag = "field";

            // expires
            expires.Name = "expires";
            expires.Location = new Point(11, 8);
            expires.Size = new Size(247, 26);
            expires.TabIndex = 0;
            expires.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            expires.Format = DateTimePickerFormat.Custom;
            expires.CustomFormat = "dd MMM yyyy";

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 368);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 12;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 425);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 13;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 425);
            save.Size = new Size(190, 42);
            save.TabIndex = 14;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Record on hold";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            expiresFrame.Controls.Add(expires);

            collectedFrame.Controls.Add(collected);

            unitsFrame.Controls.Add(units);

            referenceFrame.Controls.Add(reference);

            donorFrame.Controls.Add(donor);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(donorLabel);
            card.Controls.Add(donorFrame);
            card.Controls.Add(referenceLabel);
            card.Controls.Add(referenceFrame);
            card.Controls.Add(unitsLabel);
            card.Controls.Add(unitsFrame);
            card.Controls.Add(collectedLabel);
            card.Controls.Add(collectedFrame);
            card.Controls.Add(expiresLabel);
            card.Controls.Add(expiresFrame);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
