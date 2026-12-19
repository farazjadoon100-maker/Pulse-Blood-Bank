using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class OverviewForm
    {
        private Panel header;
        private Panel viewport;
        private TableLayoutPanel body;
        private Panel section;
        private Label title;
        private Label stamp;
        private Button refresh;
        private Button emergency;
        private Panel prayer;
        private Label arabic2;
        private Label translation2;
        private Label citation2;
        private Panel metric0;
        private Label metricName0;
        private Label value0;
        private Label detail0;
        private Panel metric1;
        private Label metricName1;
        private Label value1;
        private Label detail1;
        private Panel metric2;
        private Label metricName2;
        private Label value2;
        private Label detail2;
        private Panel metric3;
        private Label metricName3;
        private Label value3;
        private Label detail3;
        private Label stockTitle;
        private Label stockNote;
        private Panel stock0;
        private Label group0;
        private Label units0;
        private Label state0;
        private Panel stock1;
        private Label group1;
        private Label units1;
        private Label state1;
        private Panel stock2;
        private Label group2;
        private Label units2;
        private Label state2;
        private Panel stock3;
        private Label group3;
        private Label units3;
        private Label state3;
        private Panel stock4;
        private Label group4;
        private Label units4;
        private Label state4;
        private Panel stock5;
        private Label group5;
        private Label units5;
        private Label state5;
        private Panel stock6;
        private Label group6;
        private Label units6;
        private Label state6;
        private Panel stock7;
        private Label group7;
        private Label units7;
        private Label state7;
        private Label footnote;

        private void InitializeComponent()
        {
            header = new Panel();
            viewport = new Panel();
            body = new TableLayoutPanel();
            section = new Panel();
            title = new Label();
            stamp = new Label();
            refresh = new Button();
            emergency = new Button();
            prayer = new Panel();
            arabic2 = new Label();
            translation2 = new Label();
            citation2 = new Label();
            metric0 = new Panel();
            metricName0 = new Label();
            value0 = new Label();
            detail0 = new Label();
            metric1 = new Panel();
            metricName1 = new Label();
            value1 = new Label();
            detail1 = new Label();
            metric2 = new Panel();
            metricName2 = new Label();
            value2 = new Label();
            detail2 = new Label();
            metric3 = new Panel();
            metricName3 = new Label();
            value3 = new Label();
            detail3 = new Label();
            stockTitle = new Label();
            stockNote = new Label();
            stock0 = new Panel();
            group0 = new Label();
            units0 = new Label();
            state0 = new Label();
            stock1 = new Panel();
            group1 = new Label();
            units1 = new Label();
            state1 = new Label();
            stock2 = new Panel();
            group2 = new Label();
            units2 = new Label();
            state2 = new Label();
            stock3 = new Panel();
            group3 = new Label();
            units3 = new Label();
            state3 = new Label();
            stock4 = new Panel();
            group4 = new Label();
            units4 = new Label();
            state4 = new Label();
            stock5 = new Panel();
            group5 = new Label();
            units5 = new Label();
            state5 = new Label();
            stock6 = new Panel();
            group6 = new Label();
            units6 = new Label();
            state6 = new Label();
            stock7 = new Panel();
            group7 = new Label();
            units7 = new Label();
            state7 = new Label();
            footnote = new Label();
            SuspendLayout();
            body.SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1052, 710);
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            Name = "OverviewForm";
            Text = "Overview | Pulse Blood Bank";
            Font = new Font("Segoe UI", 10F);
            header.Name = "header";
            header.Dock = DockStyle.Top;
            header.Height = 80;
            viewport.Name = "viewport";
            viewport.Dock = DockStyle.Fill;
            viewport.AutoScroll = true;
            viewport.TabIndex = 1;
            body.Name = "body";
            body.Dock = DockStyle.Top;
            body.Height = 630;
            body.ColumnCount = 4;
            body.RowCount = 6;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            title.Name = "title";
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Overview";
            title.UseMnemonic = false;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Location = new Point(20, 4);
            title.Size = new Size(345, 40);
            header.Controls.Add(title);

            stamp.Name = "stamp";
            stamp.Font = new Font("Segoe UI", 10F);
            stamp.Text = "Fetching dashboard data…";
            stamp.UseMnemonic = false;
            stamp.TextAlign = ContentAlignment.MiddleLeft;
            stamp.Tag = "muted";
            stamp.Location = new Point(20, 44);
            stamp.Size = new Size(610, 28);
            header.Controls.Add(stamp);
            refresh.Name = "refresh";
            refresh.Text = "Refresh";
            refresh.Tag = "secondary";
            refresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            refresh.TabIndex = 0;
            refresh.Location = new Point(714, 18);
            refresh.Size = new Size(106, 42);
            header.Controls.Add(refresh);
            emergency.Name = "emergency";
            emergency.Text = "Emergency request";
            emergency.Tag = "primary";
            emergency.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            emergency.TabIndex = 1;
            emergency.Location = new Point(832, 18);
            emergency.Size = new Size(200, 42);
            header.Controls.Add(emergency);

            prayer.Name = "prayer";
            prayer.Dock = DockStyle.Fill;
            prayer.Margin = new Padding(6);
            prayer.Tag = "card";
            body.Controls.Add(prayer, 0, 0);
            body.SetColumnSpan(prayer, 4);

            arabic2.Name = "arabic2";
            arabic2.Font = new Font("Segoe UI", 19F);
            arabic2.Text = "وَمَنْ أَحْيَاهَا فَكَأَنَّمَا أَحْيَا النَّاسَ جَمِيعًا";
            arabic2.UseMnemonic = false;
            arabic2.TextAlign = ContentAlignment.MiddleCenter;
            arabic2.Tag = "arabic";
            arabic2.RightToLeft = RightToLeft.Yes;
            arabic2.Location = new Point(8, 8);
            arabic2.Size = new Size(1024, 46);
            prayer.Controls.Add(arabic2);

            translation2.Name = "translation2";
            translation2.Font = new Font("Segoe UI", 11F);
            translation2.Text = "And whoever saves a life, it is as if they had saved all of humanity.";
            translation2.UseMnemonic = false;
            translation2.TextAlign = ContentAlignment.MiddleCenter;
            translation2.Location = new Point(8, 54);
            translation2.Size = new Size(1024, 26);
            prayer.Controls.Add(translation2);

            citation2.Name = "citation2";
            citation2.Font = new Font("Segoe UI", 10F);
            citation2.Text = "Surah Al-Ma’idah 5:32 (excerpt)";
            citation2.UseMnemonic = false;
            citation2.TextAlign = ContentAlignment.MiddleCenter;
            citation2.Tag = "muted";
            citation2.Location = new Point(8, 82);
            citation2.Size = new Size(1024, 24);
            prayer.Controls.Add(citation2);

            metric0.Name = "metric0";
            metric0.Dock = DockStyle.Fill;
            metric0.Margin = new Padding(6);
            metric0.Tag = "card";
            body.Controls.Add(metric0, 0, 1);

            metricName0.Name = "metricName0";
            metricName0.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            metricName0.Text = "Registered donors";
            metricName0.UseMnemonic = false;
            metricName0.TextAlign = ContentAlignment.MiddleCenter;
            metricName0.Location = new Point(4, 8);
            metricName0.Size = new Size(240, 24);
            metric0.Controls.Add(metricName0);

            value0.Name = "value0";
            value0.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            value0.Text = "–";
            value0.UseMnemonic = false;
            value0.TextAlign = ContentAlignment.MiddleCenter;
            value0.Location = new Point(4, 34);
            value0.Size = new Size(240, 44);
            metric0.Controls.Add(value0);

            detail0.Name = "detail0";
            detail0.Font = new Font("Segoe UI", 10F);
            detail0.Text = "";
            detail0.UseMnemonic = false;
            detail0.TextAlign = ContentAlignment.MiddleCenter;
            detail0.Tag = "muted";
            detail0.Location = new Point(4, 78);
            detail0.Size = new Size(240, 26);
            metric0.Controls.Add(detail0);

            metric1.Name = "metric1";
            metric1.Dock = DockStyle.Fill;
            metric1.Margin = new Padding(6);
            metric1.Tag = "card";
            body.Controls.Add(metric1, 1, 1);

            metricName1.Name = "metricName1";
            metricName1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            metricName1.Text = "Available units";
            metricName1.UseMnemonic = false;
            metricName1.TextAlign = ContentAlignment.MiddleCenter;
            metricName1.Location = new Point(4, 8);
            metricName1.Size = new Size(240, 24);
            metric1.Controls.Add(metricName1);

            value1.Name = "value1";
            value1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            value1.Text = "–";
            value1.UseMnemonic = false;
            value1.TextAlign = ContentAlignment.MiddleCenter;
            value1.Location = new Point(4, 34);
            value1.Size = new Size(240, 44);
            metric1.Controls.Add(value1);

            detail1.Name = "detail1";
            detail1.Font = new Font("Segoe UI", 10F);
            detail1.Text = "";
            detail1.UseMnemonic = false;
            detail1.TextAlign = ContentAlignment.MiddleCenter;
            detail1.Tag = "muted";
            detail1.Location = new Point(4, 78);
            detail1.Size = new Size(240, 26);
            metric1.Controls.Add(detail1);

            metric2.Name = "metric2";
            metric2.Dock = DockStyle.Fill;
            metric2.Margin = new Padding(6);
            metric2.Tag = "card";
            body.Controls.Add(metric2, 2, 1);

            metricName2.Name = "metricName2";
            metricName2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            metricName2.Text = "Pending requests";
            metricName2.UseMnemonic = false;
            metricName2.TextAlign = ContentAlignment.MiddleCenter;
            metricName2.Location = new Point(4, 8);
            metricName2.Size = new Size(240, 24);
            metric2.Controls.Add(metricName2);

            value2.Name = "value2";
            value2.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            value2.Text = "–";
            value2.UseMnemonic = false;
            value2.TextAlign = ContentAlignment.MiddleCenter;
            value2.Tag = "accent";
            value2.Location = new Point(4, 34);
            value2.Size = new Size(240, 44);
            metric2.Controls.Add(value2);

            detail2.Name = "detail2";
            detail2.Font = new Font("Segoe UI", 10F);
            detail2.Text = "";
            detail2.UseMnemonic = false;
            detail2.TextAlign = ContentAlignment.MiddleCenter;
            detail2.Tag = "muted";
            detail2.Location = new Point(4, 78);
            detail2.Size = new Size(240, 26);
            metric2.Controls.Add(detail2);

            metric3.Name = "metric3";
            metric3.Dock = DockStyle.Fill;
            metric3.Margin = new Padding(6);
            metric3.Tag = "card";
            body.Controls.Add(metric3, 3, 1);

            metricName3.Name = "metricName3";
            metricName3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            metricName3.Text = "Approved donations";
            metricName3.UseMnemonic = false;
            metricName3.TextAlign = ContentAlignment.MiddleCenter;
            metricName3.Location = new Point(4, 8);
            metricName3.Size = new Size(240, 24);
            metric3.Controls.Add(metricName3);

            value3.Name = "value3";
            value3.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            value3.Text = "–";
            value3.UseMnemonic = false;
            value3.TextAlign = ContentAlignment.MiddleCenter;
            value3.Location = new Point(4, 34);
            value3.Size = new Size(240, 44);
            metric3.Controls.Add(value3);

            detail3.Name = "detail3";
            detail3.Font = new Font("Segoe UI", 10F);
            detail3.Text = "";
            detail3.UseMnemonic = false;
            detail3.TextAlign = ContentAlignment.MiddleCenter;
            detail3.Tag = "muted";
            detail3.Location = new Point(4, 78);
            detail3.Size = new Size(240, 26);
            metric3.Controls.Add(detail3);

            section.Name = "section";
            section.Dock = DockStyle.Fill;
            section.Margin = new Padding(6);
            body.Controls.Add(section, 0, 2);
            body.SetColumnSpan(section, 4);

            stockTitle.Name = "stockTitle";
            stockTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            stockTitle.Text = "Blood availability";
            stockTitle.UseMnemonic = false;
            stockTitle.TextAlign = ContentAlignment.MiddleLeft;
            stockTitle.Location = new Point(0, 0);
            stockTitle.Size = new Size(252, 37);
            section.Controls.Add(stockTitle);

            stockNote.Name = "stockNote";
            stockNote.Font = new Font("Segoe UI", 10F);
            stockNote.Text = "";
            stockNote.UseMnemonic = false;
            stockNote.TextAlign = ContentAlignment.MiddleRight;
            stockNote.Tag = "muted";
            stockNote.Location = new Point(260, 0);
            stockNote.Size = new Size(765, 37);
            section.Controls.Add(stockNote);

            stock0.Name = "stock0";
            stock0.Dock = DockStyle.Fill;
            stock0.Margin = new Padding(6);
            stock0.Tag = "card";
            body.Controls.Add(stock0, 0, 3);

            group0.Name = "group0";
            group0.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group0.Text = "A+";
            group0.UseMnemonic = false;
            group0.TextAlign = ContentAlignment.MiddleCenter;
            group0.Tag = "accent";
            group0.Location = new Point(4, 12);
            group0.Size = new Size(92, 60);
            stock0.Controls.Add(group0);

            units0.Name = "units0";
            units0.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units0.Text = "–";
            units0.UseMnemonic = false;
            units0.TextAlign = ContentAlignment.MiddleCenter;
            units0.Location = new Point(98, 16);
            units0.Size = new Size(142, 26);
            stock0.Controls.Add(units0);

            state0.Name = "state0";
            state0.Font = new Font("Segoe UI", 10F);
            state0.Text = "";
            state0.UseMnemonic = false;
            state0.TextAlign = ContentAlignment.MiddleCenter;
            state0.Tag = "muted";
            state0.Location = new Point(98, 42);
            state0.Size = new Size(142, 25);
            stock0.Controls.Add(state0);

            stock1.Name = "stock1";
            stock1.Dock = DockStyle.Fill;
            stock1.Margin = new Padding(6);
            stock1.Tag = "card";
            body.Controls.Add(stock1, 1, 3);

            group1.Name = "group1";
            group1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group1.Text = "A-";
            group1.UseMnemonic = false;
            group1.TextAlign = ContentAlignment.MiddleCenter;
            group1.Tag = "accent";
            group1.Location = new Point(4, 12);
            group1.Size = new Size(92, 60);
            stock1.Controls.Add(group1);

            units1.Name = "units1";
            units1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units1.Text = "–";
            units1.UseMnemonic = false;
            units1.TextAlign = ContentAlignment.MiddleCenter;
            units1.Location = new Point(98, 16);
            units1.Size = new Size(142, 26);
            stock1.Controls.Add(units1);

            state1.Name = "state1";
            state1.Font = new Font("Segoe UI", 10F);
            state1.Text = "";
            state1.UseMnemonic = false;
            state1.TextAlign = ContentAlignment.MiddleCenter;
            state1.Tag = "muted";
            state1.Location = new Point(98, 42);
            state1.Size = new Size(142, 25);
            stock1.Controls.Add(state1);

            stock2.Name = "stock2";
            stock2.Dock = DockStyle.Fill;
            stock2.Margin = new Padding(6);
            stock2.Tag = "card";
            body.Controls.Add(stock2, 2, 3);

            group2.Name = "group2";
            group2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group2.Text = "B+";
            group2.UseMnemonic = false;
            group2.TextAlign = ContentAlignment.MiddleCenter;
            group2.Tag = "accent";
            group2.Location = new Point(4, 12);
            group2.Size = new Size(92, 60);
            stock2.Controls.Add(group2);

            units2.Name = "units2";
            units2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units2.Text = "–";
            units2.UseMnemonic = false;
            units2.TextAlign = ContentAlignment.MiddleCenter;
            units2.Location = new Point(98, 16);
            units2.Size = new Size(142, 26);
            stock2.Controls.Add(units2);

            state2.Name = "state2";
            state2.Font = new Font("Segoe UI", 10F);
            state2.Text = "";
            state2.UseMnemonic = false;
            state2.TextAlign = ContentAlignment.MiddleCenter;
            state2.Tag = "muted";
            state2.Location = new Point(98, 42);
            state2.Size = new Size(142, 25);
            stock2.Controls.Add(state2);

            stock3.Name = "stock3";
            stock3.Dock = DockStyle.Fill;
            stock3.Margin = new Padding(6);
            stock3.Tag = "card";
            body.Controls.Add(stock3, 3, 3);

            group3.Name = "group3";
            group3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group3.Text = "B-";
            group3.UseMnemonic = false;
            group3.TextAlign = ContentAlignment.MiddleCenter;
            group3.Tag = "accent";
            group3.Location = new Point(4, 12);
            group3.Size = new Size(92, 60);
            stock3.Controls.Add(group3);

            units3.Name = "units3";
            units3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units3.Text = "–";
            units3.UseMnemonic = false;
            units3.TextAlign = ContentAlignment.MiddleCenter;
            units3.Location = new Point(98, 16);
            units3.Size = new Size(142, 26);
            stock3.Controls.Add(units3);

            state3.Name = "state3";
            state3.Font = new Font("Segoe UI", 10F);
            state3.Text = "";
            state3.UseMnemonic = false;
            state3.TextAlign = ContentAlignment.MiddleCenter;
            state3.Tag = "muted";
            state3.Location = new Point(98, 42);
            state3.Size = new Size(142, 25);
            stock3.Controls.Add(state3);

            stock4.Name = "stock4";
            stock4.Dock = DockStyle.Fill;
            stock4.Margin = new Padding(6);
            stock4.Tag = "card";
            body.Controls.Add(stock4, 0, 4);

            group4.Name = "group4";
            group4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group4.Text = "AB+";
            group4.UseMnemonic = false;
            group4.TextAlign = ContentAlignment.MiddleCenter;
            group4.Tag = "accent";
            group4.Location = new Point(4, 12);
            group4.Size = new Size(92, 60);
            stock4.Controls.Add(group4);

            units4.Name = "units4";
            units4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units4.Text = "–";
            units4.UseMnemonic = false;
            units4.TextAlign = ContentAlignment.MiddleCenter;
            units4.Location = new Point(98, 16);
            units4.Size = new Size(142, 26);
            stock4.Controls.Add(units4);

            state4.Name = "state4";
            state4.Font = new Font("Segoe UI", 10F);
            state4.Text = "";
            state4.UseMnemonic = false;
            state4.TextAlign = ContentAlignment.MiddleCenter;
            state4.Tag = "muted";
            state4.Location = new Point(98, 42);
            state4.Size = new Size(142, 25);
            stock4.Controls.Add(state4);

            stock5.Name = "stock5";
            stock5.Dock = DockStyle.Fill;
            stock5.Margin = new Padding(6);
            stock5.Tag = "card";
            body.Controls.Add(stock5, 1, 4);

            group5.Name = "group5";
            group5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group5.Text = "AB-";
            group5.UseMnemonic = false;
            group5.TextAlign = ContentAlignment.MiddleCenter;
            group5.Tag = "accent";
            group5.Location = new Point(4, 12);
            group5.Size = new Size(92, 60);
            stock5.Controls.Add(group5);

            units5.Name = "units5";
            units5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units5.Text = "–";
            units5.UseMnemonic = false;
            units5.TextAlign = ContentAlignment.MiddleCenter;
            units5.Location = new Point(98, 16);
            units5.Size = new Size(142, 26);
            stock5.Controls.Add(units5);

            state5.Name = "state5";
            state5.Font = new Font("Segoe UI", 10F);
            state5.Text = "";
            state5.UseMnemonic = false;
            state5.TextAlign = ContentAlignment.MiddleCenter;
            state5.Tag = "muted";
            state5.Location = new Point(98, 42);
            state5.Size = new Size(142, 25);
            stock5.Controls.Add(state5);

            stock6.Name = "stock6";
            stock6.Dock = DockStyle.Fill;
            stock6.Margin = new Padding(6);
            stock6.Tag = "card";
            body.Controls.Add(stock6, 2, 4);

            group6.Name = "group6";
            group6.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group6.Text = "O+";
            group6.UseMnemonic = false;
            group6.TextAlign = ContentAlignment.MiddleCenter;
            group6.Tag = "accent";
            group6.Location = new Point(4, 12);
            group6.Size = new Size(92, 60);
            stock6.Controls.Add(group6);

            units6.Name = "units6";
            units6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units6.Text = "–";
            units6.UseMnemonic = false;
            units6.TextAlign = ContentAlignment.MiddleCenter;
            units6.Location = new Point(98, 16);
            units6.Size = new Size(142, 26);
            stock6.Controls.Add(units6);

            state6.Name = "state6";
            state6.Font = new Font("Segoe UI", 10F);
            state6.Text = "";
            state6.UseMnemonic = false;
            state6.TextAlign = ContentAlignment.MiddleCenter;
            state6.Tag = "muted";
            state6.Location = new Point(98, 42);
            state6.Size = new Size(142, 25);
            stock6.Controls.Add(state6);

            stock7.Name = "stock7";
            stock7.Dock = DockStyle.Fill;
            stock7.Margin = new Padding(6);
            stock7.Tag = "card";
            body.Controls.Add(stock7, 3, 4);

            group7.Name = "group7";
            group7.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            group7.Text = "O-";
            group7.UseMnemonic = false;
            group7.TextAlign = ContentAlignment.MiddleCenter;
            group7.Tag = "accent";
            group7.Location = new Point(4, 12);
            group7.Size = new Size(92, 60);
            stock7.Controls.Add(group7);

            units7.Name = "units7";
            units7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            units7.Text = "–";
            units7.UseMnemonic = false;
            units7.TextAlign = ContentAlignment.MiddleCenter;
            units7.Location = new Point(98, 16);
            units7.Size = new Size(142, 26);
            stock7.Controls.Add(units7);

            state7.Name = "state7";
            state7.Font = new Font("Segoe UI", 10F);
            state7.Text = "";
            state7.UseMnemonic = false;
            state7.TextAlign = ContentAlignment.MiddleCenter;
            state7.Tag = "muted";
            state7.Location = new Point(98, 42);
            state7.Size = new Size(142, 25);
            stock7.Controls.Add(state7);

            footnote.Name = "footnote";
            footnote.Font = new Font("Segoe UI", 10F);
            footnote.Text = "Academic demonstration   /   Group matching does not establish clinical compatibility.";
            footnote.UseMnemonic = false;
            footnote.TextAlign = ContentAlignment.MiddleCenter;
            footnote.Tag = "muted";
            footnote.Dock = DockStyle.Fill;
            body.Controls.Add(footnote, 0, 5);
            body.SetColumnSpan(footnote, 4);
            viewport.Controls.Add(body);
            Controls.Add(viewport);
            Controls.Add(header);
            body.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
