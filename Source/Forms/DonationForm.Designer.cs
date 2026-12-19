using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class DonationForm
    {
        private Label title;
        private Label subtitle;
        private Button create;
        private Panel card;
        private Button refresh;
        private Label result;
        private DataGridView records;
        private Button action0;
        private Button action1;
        private Label notice;

        private void InitializeComponent()
        {
            this.title = new Label();
            this.subtitle = new Label();
            this.create = new Button();
            this.card = new Panel();
            this.refresh = new Button();
            this.result = new Label();
            this.records = new DataGridView();
            this.action0 = new Button();
            this.action1 = new Button();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 688);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "DonationForm";
            this.Text = "Donations   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;

            // title
            title.Name = "title";
            title.Location = new Point(18, 8);
            title.Size = new Size(585, 48);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Donations";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // subtitle
            subtitle.Name = "subtitle";
            subtitle.Location = new Point(20, 56);
            subtitle.Size = new Size(985, 26);
            subtitle.TabIndex = 1;
            subtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            subtitle.Text = "Each new donation stays on hold until an administrator records a screening decision.";
            subtitle.Tag = "muted";
            subtitle.AutoEllipsis = true;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.UseMnemonic = false;

            // create
            create.Name = "create";
            create.Location = new Point(815, 10);
            create.Size = new Size(205, 42);
            create.TabIndex = 2;
            create.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            create.Text = "+  Record donation";
            create.Tag = "primary";
            create.FlatStyle = FlatStyle.Flat;
            create.UseVisualStyleBackColor = false;

            // card
            card.Name = "card";
            card.Location = new Point(17, 95);
            card.Size = new Size(1005, 575);
            card.TabIndex = 3;
            card.Tag = "card";

            // refresh
            refresh.Name = "refresh";
            refresh.Location = new Point(18, 19);
            refresh.Size = new Size(122, 42);
            refresh.TabIndex = 0;
            refresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            refresh.Text = "Refresh";
            refresh.Tag = "secondary";
            refresh.FlatStyle = FlatStyle.Flat;
            refresh.UseVisualStyleBackColor = false;

            // result
            result.Name = "result";
            result.Location = new Point(151, 19);
            result.Size = new Size(831, 44);
            result.TabIndex = 1;
            result.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            result.Tag = "muted";
            result.AutoEllipsis = true;
            result.TextAlign = ContentAlignment.MiddleRight;
            result.UseMnemonic = false;

            // records
            records.Name = "records";
            records.Location = new Point(18, 82);
            records.Size = new Size(970, 356);
            records.TabIndex = 2;
            records.AllowUserToAddRows = false;
            records.ReadOnly = true;
            records.RowHeadersVisible = false;
            records.BackgroundColor = Color.White;
            records.BorderStyle = BorderStyle.None;

            // action0
            action0.Name = "action0";
            action0.Location = new Point(18, 458);
            action0.Size = new Size(210, 42);
            action0.TabIndex = 3;
            action0.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action0.Text = "Approve screening";
            action0.Tag = "primary";
            action0.FlatStyle = FlatStyle.Flat;
            action0.UseVisualStyleBackColor = false;

            // action1
            action1.Name = "action1";
            action1.Location = new Point(239, 458);
            action1.Size = new Size(210, 42);
            action1.TabIndex = 4;
            action1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action1.Text = "Reject screening";
            action1.Tag = "danger";
            action1.FlatStyle = FlatStyle.Flat;
            action1.UseVisualStyleBackColor = false;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(18, 512);
            notice.Size = new Size(967, 46);
            notice.TabIndex = 5;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            card.Controls.Add(refresh);
            card.Controls.Add(result);
            card.Controls.Add(records);
            card.Controls.Add(action0);
            card.Controls.Add(action1);
            card.Controls.Add(notice);

            this.Controls.Add(title);
            this.Controls.Add(subtitle);
            this.Controls.Add(create);
            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
