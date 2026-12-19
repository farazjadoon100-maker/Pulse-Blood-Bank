using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class EmergencyRequestForm
    {
        private Panel card;
        private Label title;
        private Label description;
        private Label patientLabel;
        private Panel patientFrame;
        private TextBox patient;
        private Label hospitalLabel;
        private Panel hospitalFrame;
        private TextBox hospital;
        private Label contactLabel;
        private Panel contactFrame;
        private TextBox contact;
        private Label priorityLabel;
        private Panel priorityFrame;
        private ComboBox priority;
        private Label groupLabel;
        private Panel groupFrame;
        private ComboBox group;
        private Label unitsLabel;
        private Panel unitsFrame;
        private NumericUpDown units;
        private Label stock;
        private Button candidates;
        private Label timestamp;
        private Label notice;
        private Button cancel;
        private Button save;

        private void InitializeComponent()
        {
            this.card = new Panel();
            this.title = new Label();
            this.description = new Label();
            this.patientLabel = new Label();
            this.patientFrame = new Panel();
            this.patient = new TextBox();
            this.hospitalLabel = new Label();
            this.hospitalFrame = new Panel();
            this.hospital = new TextBox();
            this.contactLabel = new Label();
            this.contactFrame = new Panel();
            this.contact = new TextBox();
            this.priorityLabel = new Label();
            this.priorityFrame = new Panel();
            this.priority = new ComboBox();
            this.groupLabel = new Label();
            this.groupFrame = new Panel();
            this.group = new ComboBox();
            this.unitsLabel = new Label();
            this.unitsFrame = new Panel();
            this.units = new NumericUpDown();
            this.stock = new Label();
            this.candidates = new Button();
            this.timestamp = new Label();
            this.notice = new Label();
            this.cancel = new Button();
            this.save = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(640, 631);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "EmergencyRequestForm";
            this.Text = "Emergency request   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(616, 607);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(27, 20);
            title.Size = new Size(554, 42);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Emergency request";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // description
            description.Name = "description";
            description.Location = new Point(29, 63);
            description.Size = new Size(550, 30);
            description.TabIndex = 1;
            description.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            description.Text = "Stock counts are for planning. Clinical clearance is required before issue.";
            description.Tag = "muted";
            description.AutoEllipsis = true;
            description.TextAlign = ContentAlignment.MiddleLeft;
            description.UseMnemonic = false;

            // patientLabel
            patientLabel.Name = "patientLabel";
            patientLabel.Location = new Point(29, 105);
            patientLabel.Size = new Size(269, 24);
            patientLabel.TabIndex = 2;
            patientLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            patientLabel.Text = "Patient name";
            patientLabel.AutoEllipsis = true;
            patientLabel.TextAlign = ContentAlignment.MiddleLeft;
            patientLabel.UseMnemonic = false;

            // patientFrame
            patientFrame.Name = "patientFrame";
            patientFrame.Location = new Point(29, 133);
            patientFrame.Size = new Size(269, 43);
            patientFrame.TabIndex = 3;
            patientFrame.Tag = "field";

            // patient
            patient.Name = "patient";
            patient.Location = new Point(11, 10);
            patient.Size = new Size(247, 26);
            patient.TabIndex = 0;
            patient.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            patient.BorderStyle = BorderStyle.None;
            patient.MaxLength = 100;

            // hospitalLabel
            hospitalLabel.Name = "hospitalLabel";
            hospitalLabel.Location = new Point(313, 105);
            hospitalLabel.Size = new Size(269, 24);
            hospitalLabel.TabIndex = 4;
            hospitalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            hospitalLabel.Text = "Hospital";
            hospitalLabel.AutoEllipsis = true;
            hospitalLabel.TextAlign = ContentAlignment.MiddleLeft;
            hospitalLabel.UseMnemonic = false;

            // hospitalFrame
            hospitalFrame.Name = "hospitalFrame";
            hospitalFrame.Location = new Point(313, 133);
            hospitalFrame.Size = new Size(269, 43);
            hospitalFrame.TabIndex = 5;
            hospitalFrame.Tag = "field";

            // hospital
            hospital.Name = "hospital";
            hospital.Location = new Point(11, 10);
            hospital.Size = new Size(247, 26);
            hospital.TabIndex = 0;
            hospital.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            hospital.BorderStyle = BorderStyle.None;
            hospital.MaxLength = 140;

            // contactLabel
            contactLabel.Name = "contactLabel";
            contactLabel.Location = new Point(29, 193);
            contactLabel.Size = new Size(269, 24);
            contactLabel.TabIndex = 6;
            contactLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            contactLabel.Text = "Contact number";
            contactLabel.AutoEllipsis = true;
            contactLabel.TextAlign = ContentAlignment.MiddleLeft;
            contactLabel.UseMnemonic = false;

            // contactFrame
            contactFrame.Name = "contactFrame";
            contactFrame.Location = new Point(29, 221);
            contactFrame.Size = new Size(269, 43);
            contactFrame.TabIndex = 7;
            contactFrame.Tag = "field";

            // contact
            contact.Name = "contact";
            contact.Location = new Point(11, 10);
            contact.Size = new Size(247, 26);
            contact.TabIndex = 0;
            contact.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            contact.BorderStyle = BorderStyle.None;
            contact.MaxLength = 25;

            // priorityLabel
            priorityLabel.Name = "priorityLabel";
            priorityLabel.Location = new Point(313, 193);
            priorityLabel.Size = new Size(269, 24);
            priorityLabel.TabIndex = 8;
            priorityLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            priorityLabel.Text = "Priority";
            priorityLabel.AutoEllipsis = true;
            priorityLabel.TextAlign = ContentAlignment.MiddleLeft;
            priorityLabel.UseMnemonic = false;

            // priorityFrame
            priorityFrame.Name = "priorityFrame";
            priorityFrame.Location = new Point(313, 221);
            priorityFrame.Size = new Size(269, 43);
            priorityFrame.TabIndex = 9;
            priorityFrame.Tag = "field";

            // priority
            priority.Name = "priority";
            priority.Location = new Point(11, 8);
            priority.Size = new Size(247, 26);
            priority.TabIndex = 0;
            priority.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            priority.DropDownStyle = ComboBoxStyle.DropDownList;
            priority.FlatStyle = FlatStyle.Flat;

            // groupLabel
            groupLabel.Name = "groupLabel";
            groupLabel.Location = new Point(29, 281);
            groupLabel.Size = new Size(269, 24);
            groupLabel.TabIndex = 10;
            groupLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupLabel.Text = "Required group";
            groupLabel.AutoEllipsis = true;
            groupLabel.TextAlign = ContentAlignment.MiddleLeft;
            groupLabel.UseMnemonic = false;

            // groupFrame
            groupFrame.Name = "groupFrame";
            groupFrame.Location = new Point(29, 309);
            groupFrame.Size = new Size(269, 43);
            groupFrame.TabIndex = 11;
            groupFrame.Tag = "field";

            // group
            group.Name = "group";
            group.Location = new Point(11, 8);
            group.Size = new Size(247, 26);
            group.TabIndex = 0;
            group.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            group.DropDownStyle = ComboBoxStyle.DropDownList;
            group.FlatStyle = FlatStyle.Flat;

            // unitsLabel
            unitsLabel.Name = "unitsLabel";
            unitsLabel.Location = new Point(313, 281);
            unitsLabel.Size = new Size(269, 24);
            unitsLabel.TabIndex = 12;
            unitsLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            unitsLabel.Text = "Units requested";
            unitsLabel.AutoEllipsis = true;
            unitsLabel.TextAlign = ContentAlignment.MiddleLeft;
            unitsLabel.UseMnemonic = false;

            // unitsFrame
            unitsFrame.Name = "unitsFrame";
            unitsFrame.Location = new Point(313, 309);
            unitsFrame.Size = new Size(269, 43);
            unitsFrame.TabIndex = 13;
            unitsFrame.Tag = "field";

            // units
            units.Name = "units";
            units.Location = new Point(11, 8);
            units.Size = new Size(247, 26);
            units.TabIndex = 0;
            units.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            units.Maximum = new decimal(120);
            units.Minimum = new decimal(1);
            units.Value = new decimal(1);
            units.BorderStyle = BorderStyle.None;

            // stock
            stock.Name = "stock";
            stock.Location = new Point(29, 367);
            stock.Size = new Size(325, 45);
            stock.TabIndex = 14;
            stock.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            stock.Text = "Checking stock";
            stock.Tag = "accent";
            stock.AutoEllipsis = true;
            stock.TextAlign = ContentAlignment.MiddleLeft;
            stock.UseMnemonic = false;

            // candidates
            candidates.Name = "candidates";
            candidates.Location = new Point(374, 367);
            candidates.Size = new Size(208, 42);
            candidates.TabIndex = 15;
            candidates.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            candidates.Text = "Find donors";
            candidates.Tag = "secondary";
            candidates.FlatStyle = FlatStyle.Flat;
            candidates.UseVisualStyleBackColor = false;

            // timestamp
            timestamp.Name = "timestamp";
            timestamp.Location = new Point(29, 421);
            timestamp.Size = new Size(553, 45);
            timestamp.TabIndex = 16;
            timestamp.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            timestamp.Text = "Request time is recorded by MySQL on save.";
            timestamp.Tag = "muted";
            timestamp.AutoEllipsis = true;
            timestamp.TextAlign = ContentAlignment.MiddleLeft;
            timestamp.UseMnemonic = false;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(29, 480);
            notice.Size = new Size(555, 49);
            notice.TabIndex = 17;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            // cancel
            cancel.Name = "cancel";
            cancel.Location = new Point(261, 537);
            cancel.Size = new Size(122, 42);
            cancel.TabIndex = 18;
            cancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancel.Text = "Cancel";
            cancel.Tag = "secondary";
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.UseVisualStyleBackColor = false;

            // save
            save.Name = "save";
            save.Location = new Point(395, 537);
            save.Size = new Size(190, 42);
            save.TabIndex = 19;
            save.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            save.Text = "Submit request";
            save.Tag = "primary";
            save.FlatStyle = FlatStyle.Flat;
            save.UseVisualStyleBackColor = false;
            this.AcceptButton = save;

            unitsFrame.Controls.Add(units);

            groupFrame.Controls.Add(group);

            priorityFrame.Controls.Add(priority);

            contactFrame.Controls.Add(contact);

            hospitalFrame.Controls.Add(hospital);

            patientFrame.Controls.Add(patient);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(patientLabel);
            card.Controls.Add(patientFrame);
            card.Controls.Add(hospitalLabel);
            card.Controls.Add(hospitalFrame);
            card.Controls.Add(contactLabel);
            card.Controls.Add(contactFrame);
            card.Controls.Add(priorityLabel);
            card.Controls.Add(priorityFrame);
            card.Controls.Add(groupLabel);
            card.Controls.Add(groupFrame);
            card.Controls.Add(unitsLabel);
            card.Controls.Add(unitsFrame);
            card.Controls.Add(stock);
            card.Controls.Add(candidates);
            card.Controls.Add(timestamp);
            card.Controls.Add(notice);
            card.Controls.Add(cancel);
            card.Controls.Add(save);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
