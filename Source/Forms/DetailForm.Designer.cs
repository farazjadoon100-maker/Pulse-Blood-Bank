using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class DetailForm
    {
        private Panel card;
        private Label title;
        private DataGridView records;
        private Button close;
        private Label notice;

        private void InitializeComponent()
        {
            this.card = new Panel();
            this.title = new Label();
            this.records = new DataGridView();
            this.close = new Button();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(948, 526);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "DetailForm";
            this.Text = "Details   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // card
            card.Name = "card";
            card.Location = new Point(12, 12);
            card.Size = new Size(924, 502);
            card.TabIndex = 0;
            card.Tag = "card";

            // title
            title.Name = "title";
            title.Location = new Point(22, 16);
            title.Size = new Size(879, 47);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Details";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // records
            records.Name = "records";
            records.Location = new Point(21, 78);
            records.Size = new Size(880, 326);
            records.TabIndex = 1;
            records.AllowUserToAddRows = false;
            records.ReadOnly = true;
            records.RowHeadersVisible = false;
            records.BackgroundColor = Color.White;
            records.BorderStyle = BorderStyle.None;

            // close
            close.Name = "close";
            close.Location = new Point(755, 432);
            close.Size = new Size(145, 42);
            close.TabIndex = 2;
            close.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            close.Text = "Close";
            close.Tag = "secondary";
            close.FlatStyle = FlatStyle.Flat;
            close.UseVisualStyleBackColor = false;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(22, 424);
            notice.Size = new Size(718, 60);
            notice.TabIndex = 3;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            card.Controls.Add(title);
            card.Controls.Add(records);
            card.Controls.Add(close);
            card.Controls.Add(notice);

            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
