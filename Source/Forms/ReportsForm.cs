using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace BloodBankSystem
{
   // The chart and grid use the same monthly query when monthly donations are selected.
   public partial class ReportsForm : Form
   {
      private DataTable summary;
      public ReportsForm()
      {
         InitializeComponent();
         Style.Apply(this);
         Style.ListLayout(this,card,records,result,notice);
         report.AccessibleName = "Report";
         chart.Paint += DrawChart;
         Load += (s,e) =>
         {
            report.Items.AddRange(new [] {"Blood availability","Donor registration","Donation history",
               "Emergency requests","Completed requests","Low stock","Expired units","Near expiry",
               "Monthly donations","Movement history"});
            if (Program.Session.Current.IsAdmin) report.Items.Add("Staff records");
            report.SelectedIndex = 0;
         };
         report.SelectedIndexChanged += (s,e) => Reload();
         refresh.Click += (s,e) => Reload();
      }
      private void Reload()
      {
         Style.ReadList(this,records,refresh,result,notice,() =>
         {
            DataTable data = Program.Session.Report(report.Text);

            bool monthly = report.Text=="Monthly donations";

            summary = monthly ? data : Program.Session.Report("Blood availability");
            Style.Bind(records,data);
            result.Text = monthly ? "Approved units by month" : "Available units by blood group";
            chart.Invalidate();
            notice.ForeColor = Style.Muted;
            notice.Text = Style.Count(data.Rows.Count,"rows",false)+" / "+report.Text+
               (report.Text=="Low stock" ? " includes unavailable groups." : " / Updated "+DateTime.Now.ToString("HH:mm"));
         });
         if (!records.Enabled) { summary = null; chart.Invalidate(); }
      }
      private void DrawChart(object sender, PaintEventArgs e)
      {
         if (summary == null || summary.Rows.Count==0) return;
         int count = Math.Min(8,summary.Rows.Count);
         int peak = 1;
         for (int i=0; i<count; i++) peak = Math.Max(peak,Convert.ToInt32(summary.Rows[i]["Units"]));
         using (var font = Style.Font(10,true))
         using (var text = new SolidBrush(Style.Ink))
         using (var bars = new SolidBrush(Style.Red))
         using (var align = new StringFormat { Alignment=StringAlignment.Center })
         {
            for (int i=0; i<count; i++)
            {
               DataRow row = summary.Rows[i];
               int units = Convert.ToInt32(row["Units"]);
               int x = (2*i+1)*chart.Width/(2*count);
               int height = 64*units/peak;
               e.Graphics.DrawString(units.ToString(),font,text,x,68-height,align);
               if (height>0) e.Graphics.FillRectangle(bars,x-21,92-height,42,height);
               e.Graphics.DrawString(row[0].ToString(),font,text,x,97,align);
            }
         }
      }
   }
}
