using System.Drawing;
using System.Drawing.Drawing2D;
namespace BloodBankSystem
{
   // Small outline icons match the sidebar and remain independent of symbol fonts.
   internal static class Icons
   {
      public static Bitmap Draw(string name, Color color)
      {
         Bitmap image = new Bitmap(32,24);
         using (var g = Graphics.FromImage(image))
         using (var p = new Pen(color,1.7f))
         {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            p.StartCap = p.EndCap = LineCap.Round;
            p.LineJoin = LineJoin.Round;
            switch (name)
            {
               case "navOverview":
                 for (int x=3;x<=13;x+=10)
                    for (int y=3;y<=13;y+=10) g.DrawRectangle(p,x,y,7,7);
                 break;
               case "navDonors":
                 g.DrawEllipse(p,8,3,8,8);
                 g.DrawArc(p,3,14,18,14,180,180);
                 break;
               case "navDonations":
                 g.DrawBezier(p,12,2,-12,29,36,29,12,2);
                 g.DrawLine(p,9,14,15,14);g.DrawLine(p,12,11,12,17);
                 break;

               case "navInventory":

g.DrawRectangle(p,3,4,18,5);g.DrawRectangle(p,5,9,14,11);g.DrawLine(p,10,13,14,13);
                 break;
               case "navRequests":
                 g.DrawRectangle(p,5,4,14,17);g.DrawLine(p,9,2,15,2);
                 for (int y=9;y<=15;y+=3) g.DrawLine(p,9,y,15,y);
                 break;
               case "navStaff":
                 g.DrawEllipse(p,5,4,7,7);g.DrawArc(p,2,14,13,12,180,180);
                 g.DrawArc(p,12,5,7,7,-90,180);g.DrawArc(p,11,14,11,12,270,90);
                 break;
               case "navReports":
                 g.DrawLine(p,3,20,21,20);g.DrawLine(p,6,16,6,11);
                 g.DrawLine(p,12,16,12,4);g.DrawLine(p,18,16,18,8);
                 break;
               case "navPassword": g.DrawEllipse(p,3,4,10,10);g.DrawLine(p,12,13,20,21);g.DrawLine(p,17,18,20,15);
                 break;
               default:
                 g.DrawRectangle(p,3,4,9,16);g.DrawLine(p,8,12,22,12);
                 g.DrawLine(p,18,8,22,12);g.DrawLine(p,18,16,22,12);
                 break;
            }
         }
         return image;
      }
   }
}
