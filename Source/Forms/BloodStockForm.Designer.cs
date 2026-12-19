using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class BloodStockForm
    {
        private Label title;
        private Label subtitle;
        private Button create;
        private Panel card;
        private Panel viewFrame;
        private ComboBox view;
        private Panel groupFrame;
        private ComboBox group;
        private Button refresh;
        private Label result;
        private DataGridView records;
        private Button action0;
        private Label minimumLabel;
        private TextBox minimum;
        private Button setMinimum;
        private Label notice;

        private void InitializeComponent()
        {
            this.title = new Label();
            this.subtitle = new Label();
            this.create = new Button();
            this.card = new Panel();
            this.viewFrame = new Panel();
            this.view = new ComboBox();
            this.groupFrame = new Panel();
            this.group = new ComboBox();
            this.refresh = new Button();
            this.result = new Label();
            this.records = new DataGridView();
            this.action0 = new Button();
            this.minimumLabel = new Label();
            this.minimum = new TextBox();
            this.setMinimum = new Button();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 688);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "BloodStockForm";
            this.Text = "Inventory   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;

            // title
            title.Name = "title";
            title.Location = new Point(18, 8);
            title.Size = new Size(585, 48);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Inventory";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // subtitle
            subtitle.Name = "subtitle";
            subtitle.Location = new Point(20, 56);
            subtitle.Size = new Size(985, 26);
            subtitle.TabIndex = 1;
            subtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            subtitle.Text = "Select a unit to review it. Record donations to add stock. Expiry uses the MySQL server date.";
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

            // viewFrame
            viewFrame.Name = "viewFrame";
            viewFrame.Location = new Point(18, 19);
            viewFrame.Size = new Size(280, 43);
            viewFrame.TabIndex = 0;
            viewFrame.Tag = "field";

            // view
            view.Name = "view";
            view.Location = new Point(11, 8);
            view.Size = new Size(258, 26);
            view.TabIndex = 0;
            view.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            view.DropDownStyle = ComboBoxStyle.DropDownList;
            view.FlatStyle = FlatStyle.Flat;

            // groupFrame
            groupFrame.Name = "groupFrame";
            groupFrame.Location = new Point(310, 19);
            groupFrame.Size = new Size(178, 43);
            groupFrame.TabIndex = 1;
            groupFrame.Tag = "field";

            // group
            group.Name = "group";
            group.Location = new Point(11, 8);
            group.Size = new Size(156, 26);
            group.TabIndex = 0;
            group.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            group.DropDownStyle = ComboBoxStyle.DropDownList;
            group.FlatStyle = FlatStyle.Flat;

            // refresh
            refresh.Name = "refresh";
            refresh.Location = new Point(499, 19);
            refresh.Size = new Size(119, 42);
            refresh.TabIndex = 2;
            refresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            refresh.Text = "Refresh";
            refresh.Tag = "secondary";
            refresh.FlatStyle = FlatStyle.Flat;
            refresh.UseVisualStyleBackColor = false;

            // result
            result.Name = "result";
            result.Location = new Point(624, 19);
            result.Size = new Size(358, 45);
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
            action0.Size = new Size(210, 42);
            action0.TabIndex = 5;
            action0.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action0.Text = "Discard unit";
            action0.Tag = "danger";
            action0.FlatStyle = FlatStyle.Flat;
            action0.UseVisualStyleBackColor = false;

            minimumLabel.Name = "minimumLabel";
            minimumLabel.Text = "Minimum units";
            minimumLabel.Tag = "muted";
            minimumLabel.Location = new Point(18, 458);
            minimumLabel.Size = new Size(168, 42);
            minimumLabel.TabIndex = 14;
            minimumLabel.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(minimumLabel);

            minimum.Name = "minimum";
            minimum.Text = "";
            minimum.Tag = "";
            minimum.Location = new Point(195, 465);
            minimum.Size = new Size(80, 42);
            minimum.TabIndex = 15;
            card.Controls.Add(minimum);

            setMinimum.Name = "setMinimum";
            setMinimum.Text = "Save minimum";
            setMinimum.Tag = "primary";
            setMinimum.Location = new Point(290, 458);
            setMinimum.Size = new Size(170, 42);
            setMinimum.TabIndex = 16;
            card.Controls.Add(setMinimum);

            // notice
            notice.Name = "notice";
            notice.Location = new Point(18, 512);
            notice.Size = new Size(967, 46);
            notice.TabIndex = 6;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;

            groupFrame.Controls.Add(group);

            viewFrame.Controls.Add(view);

            card.Controls.Add(viewFrame);
            card.Controls.Add(groupFrame);
            card.Controls.Add(refresh);
            card.Controls.Add(result);
            card.Controls.Add(records);
            card.Controls.Add(action0);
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
