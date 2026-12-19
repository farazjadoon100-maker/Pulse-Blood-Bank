using System.Drawing;
using System.Windows.Forms;

namespace BloodBankSystem
{
    partial class DonorForm
    {
        private Label title;
        private Label subtitle;
        private Button create;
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
        private Button remove;
        private Label notice;

        private void InitializeComponent()
        {
            this.title = new Label();
            this.subtitle = new Label();
            this.create = new Button();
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
            this.remove = new Button();
            this.notice = new Label();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 688);
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "DonorForm";
            this.Text = "Donor registry   |   Pulse Blood Bank";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;

            // title
            title.Name = "title";
            title.Location = new Point(18, 8);
            title.Size = new Size(585, 48);
            title.TabIndex = 0;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Text = "Donor registry";
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.UseMnemonic = false;

            // subtitle
            subtitle.Name = "subtitle";
            subtitle.Location = new Point(20, 56);
            subtitle.Size = new Size(985, 26);
            subtitle.TabIndex = 1;
            subtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            subtitle.Text = "Search by name, donor ID or blood group. Select a row to edit a profile or see donation history.";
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
            create.Text = "+  Add donor";
            create.Tag = "primary";
            create.FlatStyle = FlatStyle.Flat;
            create.UseVisualStyleBackColor = false;

            // card
            card.Name = "card";
            card.Location = new Point(17, 95);
            card.Size = new Size(1005, 575);
            card.TabIndex = 3;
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
            action0.Size = new Size(145, 42);
            action0.TabIndex = 5;
            action0.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action0.Text = "Edit profile";
            action0.Tag = "primary";
            action0.FlatStyle = FlatStyle.Flat;
            action0.UseVisualStyleBackColor = false;

            // action1
            action1.Name = "action1";
            action1.Location = new Point(174, 458);
            action1.Size = new Size(192, 42);
            action1.TabIndex = 6;
            action1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action1.Text = "Donation history";
            action1.Tag = "secondary";
            action1.FlatStyle = FlatStyle.Flat;
            action1.UseVisualStyleBackColor = false;

            // action2
            action2.Name = "action2";
            action2.Location = new Point(377, 458);
            action2.Size = new Size(175, 42);
            action2.TabIndex = 7;
            action2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            action2.Text = "Change status";
            action2.Tag = "danger";
            action2.FlatStyle = FlatStyle.Flat;
            action2.UseVisualStyleBackColor = false;

            remove.Name = "remove";
            remove.Text = "Delete unused";
            remove.Tag = "danger";
            remove.Location = new Point(565, 458);
            remove.Size = new Size(152, 42);
            remove.TabIndex = 14;
            card.Controls.Add(remove);

            // notice
            notice.Name = "notice";
            notice.Location = new Point(18, 512);
            notice.Size = new Size(967, 46);
            notice.TabIndex = 8;
            notice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            notice.Tag = "muted";
            notice.AutoEllipsis = false;
            notice.TextAlign = ContentAlignment.MiddleLeft;
            notice.UseMnemonic = false;
            this.AcceptButton = find;

            searchFrame.Controls.Add(search);

            card.Controls.Add(searchFrame);
            card.Controls.Add(find);
            card.Controls.Add(reset);
            card.Controls.Add(result);
            card.Controls.Add(records);
            card.Controls.Add(action0);
            card.Controls.Add(action1);
            card.Controls.Add(action2);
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
