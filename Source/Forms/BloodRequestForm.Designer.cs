using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class BloodRequestForm
    {
        private Label title;
        private Label subtitle;
        private Button create;
        private Button emergency;
        private Panel card;
        private Panel searchFrame;
        private TextBox search;
        private Button find;
        private Button reset;
        private Label result;
        private DataGridView records;
        private Button action0;
        private Button action1;
        private Button action2;
        private Button action3;
        private Button action4;
        private Button action5;
        private ComboBox groupFilter;
        private TableLayoutPanel board;
        private Label selection;
        private Label notice;

        private void InitializeComponent()
        {
            this.title = new Label();
            this.subtitle = new Label();
            this.create = new Button();
            this.emergency = new Button();
            this.card = new Panel();
            this.searchFrame = new Panel();
            this.search = new TextBox();
            this.find = new Button();
            this.reset = new Button();
            this.result = new Label();
            this.records = new DataGridView();
            this.action0 = new Button();
            this.action1 = new Button();
            this.action2 = new Button();
            this.action3 = new Button();
            this.action4 = new Button();
            this.action5 = new Button();
            this.groupFilter = new ComboBox();
            this.board = new TableLayoutPanel();
            this.selection = new Label();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 688);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "BloodRequestForm";
            this.Text = "Requests   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;

            // title
            title.Name = "title";
            title.Location = new Point(18, 8);
            title.Size = new Size(585, 48);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Requests";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // subtitle
            subtitle.Name = "subtitle";
            subtitle.Location = new Point(20, 56);
            subtitle.Size = new Size(985, 26);
            subtitle.TabIndex = 1;
            subtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            subtitle.Text = "Approval does not reserve units. Select a request to view its available stock.";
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
            create.Text = "+  New request";
            create.Tag = "secondary";
            create.FlatStyle = FlatStyle.Flat;
            create.UseVisualStyleBackColor = false;

            // emergency
            emergency.Name = "emergency";
            emergency.Location = new Point(582, 10);
            emergency.Size = new Size(220, 42);
            emergency.TabIndex = 3;
            emergency.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            emergency.Text = "Emergency request";
            emergency.Tag = "primary";
            emergency.FlatStyle = FlatStyle.Flat;
            emergency.UseVisualStyleBackColor = false;

            // card
            card.Name = "card";
            card.Location = new Point(17, 95);
            card.Size = new Size(1005, 575);
            card.TabIndex = 4;
            card.Tag = "card";

            // searchFrame
            searchFrame.Name = "searchFrame";
            searchFrame.Location = new Point(18, 19);
            searchFrame.Size = new Size(296, 43);
            searchFrame.TabIndex = 0;
            searchFrame.Tag = "field";

            // search
            search.Name = "search";
            search.Location = new Point(11, 10);
            search.Size = new Size(274, 26);
            search.TabIndex = 0;
            search.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            search.BorderStyle = BorderStyle.None;
            search.MaxLength = 100;

            // find
            find.Name = "find";
            find.Location = new Point(325, 19);
            find.Size = new Size(112, 42);
            find.TabIndex = 1;
            find.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            find.Text = "Search";
            find.Tag = "secondary";
            find.FlatStyle = FlatStyle.Flat;
            find.UseVisualStyleBackColor = false;

            // reset
            reset.Name = "reset";
            reset.Location = new Point(447, 19);
            reset.Size = new Size(99, 42);
            reset.TabIndex = 2;
            reset.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            reset.Text = "Clear";
            reset.Tag = "secondary";
            reset.FlatStyle = FlatStyle.Flat;
            reset.UseVisualStyleBackColor = false;

            // result
            result.Name = "result";
            result.Location = new Point(553, 19);
            result.Size = new Size(429, 44);
            result.TabIndex = 3;
            result.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            result.Tag = "muted";
            result.AutoEllipsis = true;
            result.TextAlign = ContentAlignment.MiddleRight;
            result.UseMnemonic = false;

            // records
            records.Name = "records";
            records.Location = new Point(18, 82);
            records.Size = new Size(970, 356);
            records.TabIndex = 4;
            records.AllowUserToAddRows = false;
            records.ReadOnly = true;
            records.RowHeadersVisible = false;
            records.BackgroundColor = Color.White;
            records.BorderStyle = BorderStyle.None;

            // action0
            action0.Name = "action0";
            action0.Location = new Point(18, 458);
            action0.Size = new Size(122, 42);
            action0.TabIndex = 5;
            action0.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action0.Text = "Approve";
            action0.Tag = "primary";
            action0.FlatStyle = FlatStyle.Flat;
            action0.UseVisualStyleBackColor = false;

            // action1
            action1.Name = "action1";
            action1.Location = new Point(151, 458);
            action1.Size = new Size(103, 42);
            action1.TabIndex = 6;
            action1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action1.Text = "Reject";
            action1.Tag = "danger";
            action1.FlatStyle = FlatStyle.Flat;
            action1.UseVisualStyleBackColor = false;

            // action2
            action2.Name = "action2";
            action2.Location = new Point(265, 458);
            action2.Size = new Size(172, 42);
            action2.TabIndex = 7;
            action2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action2.Text = "Cancel request";
            action2.Tag = "secondary";
            action2.FlatStyle = FlatStyle.Flat;
            action2.UseVisualStyleBackColor = false;

            // action3
            action3.Name = "action3";
            action3.Location = new Point(448, 458);
            action3.Size = new Size(98, 42);
            action3.TabIndex = 8;
            action3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action3.Text = "Fulfil";
            action3.Tag = "primary";
            action3.FlatStyle = FlatStyle.Flat;
            action3.UseVisualStyleBackColor = false;

            // action4
            action4.Name = "action4";
            action4.Location = new Point(557, 458);
            action4.Size = new Size(155, 42);
            action4.TabIndex = 9;
            action4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action4.Text = "Find donors";
            action4.Tag = "secondary";
            action4.FlatStyle = FlatStyle.Flat;
            action4.UseVisualStyleBackColor = false;

            // action5
            action5.Name = "action5";
            action5.Location = new Point(723, 458);
            action5.Size = new Size(119, 42);
            action5.TabIndex = 10;
            action5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action5.Text = "History";
            action5.Tag = "secondary";
            action5.FlatStyle = FlatStyle.Flat;
            action5.UseVisualStyleBackColor = false;

            // notice
            notice.Name = "notice";
            notice.Location = new Point(18, 512);
            notice.Size = new Size(967, 46);
            notice.TabIndex = 11;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;
            groupFilter.Name = "groupFilter";
            groupFilter.AccessibleName = "Exact blood group";
            groupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            groupFilter.Location = new Point(328, 27);
            groupFilter.Size = new Size(138, 28);
            groupFilter.TabIndex = 1;
            search.AccessibleName = "Search requests";
            search.PlaceholderText = "ID, patient, hospital, group, priority or status";
            find.Location = new Point(476, 19);
            find.TabIndex = 2;
            reset.Location = new Point(600, 19);
            reset.TabIndex = 3;
            result.Location = new Point(710, 19);
            result.Size = new Size(264, 42);
            board.Name = "board";
            board.Location = new Point(18, 82);
            board.Size = new Size(970, 328);
            board.TabIndex = 4;
            board.ColumnCount = 3;
            board.RowCount = 2;
            board.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            board.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            board.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            board.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            board.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            board.BackColor = Color.White;
            selection.Name = "selection";
            selection.Tag = "muted";
            selection.Location = new Point(18, 415);
            selection.Size = new Size(964, 30);
            selection.TextAlign = ContentAlignment.MiddleLeft;
            selection.UseMnemonic = false;
            records.Visible = false;
            this.AcceptButton = find;
            card.Controls.Add(groupFilter);
            card.Controls.Add(board);
            card.Controls.Add(selection);

            searchFrame.Controls.Add(search);

            card.Controls.Add(searchFrame);
            card.Controls.Add(find);
            card.Controls.Add(reset);
            card.Controls.Add(result);
            card.Controls.Add(records);
            card.Controls.Add(action0);
            card.Controls.Add(action1);
            card.Controls.Add(action2);
            card.Controls.Add(action3);
            card.Controls.Add(action4);
            card.Controls.Add(action5);
            card.Controls.Add(notice);

            this.Controls.Add(title);
            this.Controls.Add(subtitle);
            this.Controls.Add(create);
            this.Controls.Add(emergency);
            this.Controls.Add(card);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
