using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
namespace BloodBankSystem
{
   internal static class Style
   {
      public static readonly Color Ink = Color.FromArgb(24,33,51);
      public static readonly Color Muted = Color.FromArgb(82,96,117);
      public static readonly Color Red = Color.FromArgb(193,38,70);
      public static readonly Color Pale = Color.FromArgb(255,240,243);
      public static readonly Color Canvas = Color.FromArgb(246,247,251);
      public static readonly Color Green = Color.FromArgb(8,109,78);
      public static readonly Color Amber = Color.FromArgb(147,78,5);
      public static readonly Color Line = Color.FromArgb(225,229,238);
      private static readonly string root = AppDomain.CurrentDomain.BaseDirectory;
      private static Image logo;
      private static Icon appIcon;
      public static Font Font(float size, bool bold = false)
      {
         return new Font("Segoe UI",size,bold ? FontStyle.Bold : FontStyle.Regular);
      }
      public static GraphicsPath Rounded(Rectangle box, int radius)
      {
         var path = new GraphicsPath();
         int size = radius * 2;
         path.AddArc(box.X,box.Y,size,size,180,90);
         path.AddArc(box.Right-size,box.Y,size,size,270,90);
         path.AddArc(box.Right-size,box.Bottom-size,size,size,0,90);
         path.AddArc(box.X,box.Bottom-size,size,size,90,90);
         path.CloseFigure();
         return path;
      }
      // Native controls stay in the Designer. Tags choose the shared colours at runtime.
      public static void Apply(Form page)
      {
         if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
         page.BackColor = Canvas;
         if (appIcon == null) appIcon = new Icon(Path.Combine(root,"Resources","Icons","Pulse.ico"));
         page.Icon = appIcon;

         if (logo == null) logo = Image.FromFile(Path.Combine(root,"Resources","Logos","Pulse.png"));
         ApplyChildren(page);
         if (page.FormBorderStyle != FormBorderStyle.None && !(page is DashboardForm))
         {
            page.AutoScroll = true;
            var area = Screen.FromControl(page).WorkingArea;
            if (page is LoginForm && area.Width < page.Width)
            {
               page.Controls["brand"].Visible = false;
               page.Controls["card"].Left = 16;
               page.Width = 544;
            }
            page.Size = new Size(Math.Min(page.Width,area.Width), Math.Min(page.Height,area.Height));
            if (page.Controls["card"]?.Controls["cancel"] is Button cancel)
               page.CancelButton = cancel;
         }
      }
      private static void ApplyChildren(Control parent)
      {
         foreach (Control c in parent.Controls)
         {
            string tag = Convert.ToString(c.Tag);
            if (c is Panel panel)
            {
               if (tag=="card" || tag=="hero" || tag=="field" || tag=="brand")
               {
                 panel.BackColor = tag=="field" && Convert.ToString(parent.Tag)=="card" ?
                    Color.White : parent.BackColor;
                 panel.Paint += PaintCard;
               }
               else if (tag=="nav") panel.BackColor = Color.White;
               else if (tag=="white") panel.BackColor = Color.White;
               else if (tag=="divider") panel.BackColor = Line;
               ApplyChildren(c);
            }
            if (c is PictureBox picture) picture.Image = logo;
            if (c is Button button)
            {
               ButtonStyle(button,tag);
               if (tag=="primary" || tag=="danger" || tag=="secondary")
                  button.EnabledChanged += (s,e) => ButtonStyle(button,tag);
               button.Disposed += (s,e) => button.Image?.Dispose();
               button.Paint += (s,e) =>
               {
                  if (!button.Focused || button.Width < 10) return;
                  var rect = Rectangle.Inflate(button.ClientRectangle,-4,-4);
                  ControlPaint.DrawFocusRectangle(e.Graphics,rect,button.ForeColor,button.BackColor);
               };
            }
            if (c is Label || c is CheckBox)
            {
               c.BackColor = Color.Transparent;
               c.ForeColor = Ink;
               if (tag=="muted") c.ForeColor = Muted;
               if (tag=="accent" || tag=="arabic") c.ForeColor = Red;
               if (tag=="light") c.ForeColor = Ink;
               if (tag=="dim") c.ForeColor = Muted;
               if (tag=="positive") c.ForeColor = Green;
            }
            if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker)
            {
               if (parent.Parent?.Controls[c.Name+"Label"] is Label label)
                  c.AccessibleName = label.Text;
               c.BackColor = Color.White;
               c.ForeColor = Ink;
               c.Enter += (s,e) => parent.Invalidate();
               c.Leave += (s,e) => parent.Invalidate();
            }
            if (c is DataGridView grid) PrepareGrid(grid);
         }
      }
      private static void PaintCard(object sender, PaintEventArgs e)
      {
         var c = (Panel)sender;
         string tag = Convert.ToString(c.Tag);

         bool field = tag=="field";
         Graphics g = e.Graphics;
         g.SmoothingMode = SmoothingMode.AntiAlias;
         if (c.Width < 20 || c.Height < 20) return;
         var rect = new Rectangle(1,1,c.Width-3,c.Height-3);
         using (var path = Rounded(rect,field ? 6 : 9))
         using (var pen = new Pen(field && c.ContainsFocus ? Red : Line,field && c.ContainsFocus ? 2 : 1))
         {
            g.FillPath(Brushes.White,path);
            g.DrawPath(pen,path);
         }
      }

      public static void ButtonStyle(Button button, string tag)
      {
         bool primary = tag == "primary";
         bool nav = tag == "nav" || tag == "active";
         bool accent = tag == "active" || tag == "danger";
         button.FlatStyle = FlatStyle.Flat;
         button.FlatAppearance.BorderSize = primary || nav || accent ? 0 : 1;
         button.FlatAppearance.BorderColor = Line;
         button.UseVisualStyleBackColor = false;
         button.Cursor = Cursors.Hand;
         button.BackColor = primary ? Red : accent ? Pale : Color.White;
         button.ForeColor = primary ? Color.White : accent ? Red : Ink;
         button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(166,29,57)
            : accent ? Color.FromArgb(255,224,230) : Canvas;
         button.FlatAppearance.MouseDownBackColor = primary ? Color.FromArgb(136,24,46) : Line;
         if (!button.Enabled)
         {
            button.BackColor = Canvas;
            button.ForeColor = Muted;
         }
         if (nav)
         {
            button.ImageAlign = button.TextAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Padding = new Padding(10,0,0,0);
            var old = button.Image;
            button.Image = Icons.Draw(button.Name,button.ForeColor);
            old?.Dispose();
         }
      }
      public static Color Status(string text)
      {
         switch (text)
         {
            case "Approved": case "Active": case "Available": case "Fulfilled": return Green;
            case "Pending": case "Low stock": case "Urgent": return Amber;
            case "Critical": case "Unavailable": case "Rejected": return Red;
            default: return Muted;
         }
      }
      private static void PrepareGrid(DataGridView table)
      {
         table.ReadOnly = true;
         table.AccessibleName = "Records";
         table.RowHeadersVisible = false;
         table.AllowUserToAddRows = false;
         table.AllowUserToDeleteRows = false;
         table.AllowUserToResizeRows = false;
         table.MultiSelect = false;
         table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
         table.BackgroundColor = Color.White;
         table.BorderStyle = BorderStyle.None;
         table.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
         table.GridColor = Line;
         table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
         table.EnableHeadersVisualStyles = false;
         table.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
         table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
         table.ColumnHeadersHeight = 40;
         table.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
            BackColor = Canvas, ForeColor = Muted, Font = Font(10,true), Padding = new Padding(4,0,0,0),
            SelectionBackColor = Canvas, SelectionForeColor = Muted, WrapMode = DataGridViewTriState.False };
         table.RowTemplate.Height = 39;

         table.DefaultCellStyle = new DataGridViewCellStyle {
            BackColor = Color.White,ForeColor = Ink,Font = Font(10),Padding = new Padding(4,0,0,0),
            SelectionBackColor = Color.FromArgb(252,229,234),SelectionForeColor = Ink };
         table.CellFormatting += (s,e) =>
         {
            if (e.ColumnIndex<0 || e.RowIndex<0) return;
            string column = table.Columns[e.ColumnIndex].Name;
            if (column=="Status" || column=="Screening" || column=="Priority")
            {
               e.CellStyle.ForeColor = Status(Convert.ToString(e.Value));
               e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
         };
      }
      public static void Bind(DataGridView table, DataTable rows)
      {
         // Remove the old grid columns before binding a different report.
         table.DataSource = null;
         table.DataSource = rows;
         foreach (DataGridViewColumn col in table.Columns)
         {
            if (col.Name=="Gender" || col.Name=="Address" || col.Name=="Age")
            {
               col.Visible = false;
               continue;
            }
            int width = 103;
            switch (col.Name)
            {
               case "ID": case "Age": case "Unit": width = 52; break;
               case "ABO": width = 78; col.HeaderText = "Group"; break;
               case "Units": width = 70; break;
               case "Phone": width = 116; break;
               case "Registered": case "Recorded": case "Requested": width = 154; break;
               case "Hospital": width = 141; break;
               case "Patient": width = 125; break;
               case "Address": case "Donor": case "Name": case "Username": width = 148; break;
               case "LastDonation": col.HeaderText = "Last donation"; width = 145; break;
               case "Email": width = 194; break;
               case "Role": width = 145; break;
               case "Reference": case "Collections": case "Screening": case "Movement": width = 125; break;
            }
            col.MinimumWidth = width;
            col.FillWeight = width;

            if (col.ValueType == typeof(DateTime))
               col.DefaultCellStyle.Format = width==154 ? "dd MMM yyyy HH:mm" : "dd MMM yy";
         }
      }
      public static DataRow Selected(DataGridView grid)
      {
         var view = grid.CurrentRow?.DataBoundItem as DataRowView;
         Rules.Require(view!=null,"Select a row first.");
         return view.Row;
      }
      public static int Id(DataGridView grid) { return Convert.ToInt32(Selected(grid)["ID"]);
}
      public static bool Confirm(Form owner, string text)
      {
         return MessageBox.Show(owner,text,"Confirm action",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2)==DialogResult.Yes;
      }
      // Keep the current values and return the cursor to the field that failed validation.
      public static void Check(Control field, Action validate)
      {
         try { validate(); }
         catch (InputError) { field.Focus(); throw; }
      }

      public static void Submit(Form form, Button button, Label notice, Action save)
      {
         if (!button.Enabled) return;
         button.Enabled = false;
         try { Try(form,save,notice); }
         finally
         {
            if (!form.IsDisposed && form.DialogResult != DialogResult.OK)
               button.Enabled = true;
         }
      }

      public static void CheckStaff(TextBox name, TextBox username, TextBox email, TextBox phone)
      {
         Check(name, () => Rules.Text(name.Text,"Full name",100));
         Check(username, () => Rules.Require(Rules.Text(username.Text,"Username",50).Length >= 3,
            "Use at least three characters for the username."));
         Check(email, () => Rules.Email(email.Text));
         Check(phone, () => Rules.Phone(phone.Text));
      }

      public static void CheckPassword(TextBox password, TextBox confirmation)
      {
         Check(password, () => Rules.NewPassword(password.Text,password.Text));
         Check(confirmation, () => Rules.NewPassword(password.Text,confirmation.Text));
      }

      // All list pages have a header, a filter row, the grid and a fixed action row.
      public static void ListLayout(Form page, Panel card, DataGridView grid, Label result, Label notice)
      {
         void Arrange()
         {
            bool small = page.ClientSize.Height < 560;
            int pad = small ? 10 : 20;
            int top = small ? 62 : 88;
            int w = page.ClientSize.Width - 2*pad;
            int h = page.ClientSize.Height - top - pad;
            page.Controls["title"].SetBounds(pad,10,w-215,42);
            page.Controls["subtitle"].Visible = !small;
            page.Controls["subtitle"].SetBounds(pad,54,w,27);
            page.Controls["create"]?.SetBounds(pad+w-205,10,205,42);
            card.SetBounds(pad,top,w,h);
            int end = 12;
            void Place(string name, int width)
            {
               var control = card.Controls[name];
               if (control==null) return;
               control.SetBounds(end,12,width,42);
               if (control is Panel panel && panel.Controls.Count>0)
                  panel.Controls[0].Width = width-22;
               end += width+10;
            }
            Place("searchFrame",Math.Clamp(w-432,195,415));
            Place("find",96);
            Place("reset",82);
            Place("viewFrame",Math.Clamp(w-506,171,252));
            Place("groupFrame",130);
            Place("reportFrame",Math.Clamp(w-394,210,310));
            Place("refresh",102);
            result.SetBounds(end,12,w-end-12,42);
            int y = 66;
            bool reports = card.Controls["chart"] != null;
            if (reports)
            {
               var chart = card.Controls["chart"];
               chart.Visible = h>=450;
               chart.SetBounds(12,64,w-24,124);
               if (h>=450) y=200;
            }
            int bottom = h-92;
            grid.SetBounds(12,y,w-24,Math.Max(60,(reports ? h-54 : bottom-10)-y));
            notice.SetBounds(12,h-49,w-24,45);
            int x = 12;
            foreach (string key in new[] {"action0","action1","action2","remove"})
            {
               var button = card.Controls[key];
               if (button==null) continue;
               if (page is DonorForm)
                  button.Width = key=="action0" ? 115 : key=="action1" ? 177 : 144;
               button.Location = new Point(x,bottom);
               x += button.Width + 9;
            }
            if (card.Controls["minimum"] is TextBox minimum)
            {
               card.Controls["minimumLabel"].Location = new Point(12,bottom);
               minimum.Location = new Point(184,bottom+8);
               card.Controls["setMinimum"].Location = new Point(276,bottom);
            }
         }
         page.Resize += (s,e) => Arrange();
         Arrange();
      }

      // A saved operation is never replayed if its following query fails.
      public static void ReadList(Form owner, DataGridView grid, Button retry, Label result,
                                  Label notice, Action read, string saved = "")
      {
         bool ok = Try(owner,read,notice,saved);
         if (owner.IsDisposed) return;
         retry.Text = !ok ? "Retry" : retry.Name=="find" ? "Search" : "Refresh";
         grid.Enabled = ok;
         foreach (Control item in grid.Parent.Controls)
            if (item is Button && (item.Name.StartsWith("action") || item.Name=="remove"))
               item.Enabled = ok && grid.RowCount>0;
         if (ok) return;
         grid.DataSource = null;
         result.Text = "Read failed";
         notice.Text = (saved+" List unavailable. Retry reloads the list only.").Trim();
      }

      public static string Count(int count, string noun, bool filtered)
      {
         if (count > 0) return count+" "+(count == 1 ? noun.TrimEnd('s') : noun);
         return filtered ? "No matches" : "No "+noun+" yet";
      }
      public static bool Try(Form owner, Action action, Label message = null, string success = "")
      {
         try
         {
            action();
            if (message!=null && !message.IsDisposed && success!="")
            {
               message.ForeColor = Green;
               message.Text = success;
            }
            return true;
         }
         catch (Exception error)
         {
            string problem = error is InputError ? error.Message :
               "Could not complete the operation. Check the connection and refresh.";
            if (message==null) MessageBox.Show(owner,problem,"Please check",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            else { message.ForeColor = Red; message.Text = problem; }
            if (Program.Session.Current == null && owner.TopLevelControl is DashboardForm main) main.Close();
            return false;
         }
      }
   }
}
