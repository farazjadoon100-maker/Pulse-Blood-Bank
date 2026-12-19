using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class ReportsForm
    {
        private Label title;
        private Label subtitle;
        private Panel card;
        private Panel reportFrame;
        private ComboBox report;
        private Button refresh;
        private Label result;
        private Panel chart;
        private DataGridView records;
        private Label notice;

        private void InitializeComponent()
        {
            this.title = new Label();
            this.subtitle = new Label();
            this.card = new Panel();
            this.reportFrame = new Panel();
            this.report = new ComboBox();
            this.refresh = new Button();
            this.result = new Label();
            this.chart = new Panel();
            this.records = new DataGridView();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 688);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "ReportsForm";
            this.Text = "Reports   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;

            // title
            title.Name = "title";
            title.Location = new Point(18, 8);
            title.Size = new Size(585, 48);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Reports";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // subtitle
            subtitle.Name = "subtitle";
            subtitle.Location = new Point(20, 56);
            subtitle.Size = new Size(985, 26);
            subtitle.TabIndex = 1;
            subtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            subtitle.Text = "Select a report to review the underlying records and the latest totals.";
            subtitle.Tag = "muted";
            subtitle.AutoEllipsis = true;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.UseMnemonic = false;

            // card
            card.Name = "card";
            card.Location = new Point(17, 95);
            card.Size = new Size(1005, 575);
            card.TabIndex = 2;
            card.Tag = "card";

            // reportFrame
            reportFrame.Name = "reportFrame";
            reportFrame.Location = new Point(18, 19);
            reportFrame.Size = new Size(307, 43);
            reportFrame.TabIndex = 0;
            reportFrame.Tag = "field";

            // report
            report.Name = "report";
            report.Location = new Point(11, 8);
            report.Size = new Size(285, 26);
            report.TabIndex = 0;
            report.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            report.DropDownStyle = ComboBoxStyle.DropDownList;
            report.FlatStyle = FlatStyle.Flat;

            // refresh
            refresh.Name = "refresh";
            refresh.Location = new Point(335, 19);
            refresh.Size = new Size(130, 42);
            refresh.TabIndex = 1;
            refresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            refresh.Text = "Refresh";
            refresh.Tag = "secondary";
            refresh.FlatStyle = FlatStyle.Flat;
            refresh.UseVisualStyleBackColor = false;

            // result
            result.Name = "result";
            result.Location = new Point(494, 19);
            result.Size = new Size(485, 43);
            result.TabIndex = 2;
            result.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            result.Tag = "muted";
            result.AutoEllipsis = true;
            result.TextAlign = ContentAlignment.MiddleRight;
            result.UseMnemonic = false;

            // chart
            chart.Name = "chart";
            chart.Location = new Point(18, 77);
            chart.Size = new Size(969, 124);
            chart.TabIndex = 3;
            chart.Tag = "white";

            // records
            records.Name = "records";
            records.Location = new Point(18, 213);
            records.Size = new Size(969, 298);
            records.TabIndex = 4;
            records.AllowUserToAddRows = false;
            records.ReadOnly = true;
            records.RowHeadersVisible = false;
            records.BackgroundColor = Color.White;
            records.BorderStyle = BorderStyle.None;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(19, 519);
            notice.Size = new Size(965, 40);
            notice.TabIndex = 5;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            reportFrame.Controls.Add(report);

            card.Controls.Add(reportFrame);
            card.Controls.Add(refresh);
            card.Controls.Add(result);
            card.Controls.Add(chart);
            card.Controls.Add(records);
            card.Controls.Add(notice);

            this.Controls.Add(title);
            this.Controls.Add(subtitle);
            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
