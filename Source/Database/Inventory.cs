using System;
using System.Data;
namespace BloodBankSystem
{
   // The unit register tracks individual units, so issuing one leaves the rest of its batch
// intact.
   internal static class Inventory
   {
      public static DataTable Collections(Db db, int donor)
      {
         return db.Query(@"SELECT n.donation_id AS ID,n.collection_ref AS Reference,d.full_name AS Donor,
            d.blood_group AS ABO,n.quantity AS Units,n.collected_on AS Collected,n.expires_on AS Expiry,
            n.screening AS Screening FROM donations n JOIN donors d USING(donor_id)
            WHERE @p0=0 OR donor_id=@p0 ORDER BY n.donation_id DESC",donor);
      }
      // Changing the warning threshold never changes the number of available units.
      public static void SetMinimum(Db db, string group, int minimum)
      {
         db.Run("UPDATE blood_groups SET low_limit=@p0 WHERE blood_group=@p1", minimum,
group);
      }
      public static int Available(Db db, string group)
      {
         return db.Number("SELECT available FROM v_availability WHERE blood_group=@p0",group);
      }
      private static void Log(Db db, int unit, string movement, int actor)
      {
         db.Run("INSERT INTO stock_movements(unit_id,movement,actor_id) VALUES(@p0,@p1,@p2)",unit,movement,actor);
      }
      public static int Collect(Db db, Donation n, int actor)
      {
         DataRow donor = db.One(@"SELECT active,eligible,CURDATE() AS today
            FROM donors WHERE donor_id=@p0 FOR UPDATE",n.DonorId);
         Rules.Require(Convert.ToBoolean(donor["active"]) &&
Convert.ToBoolean(donor["eligible"]),
            "Select an active donor with recorded eligibility.");
         Rules.Require(n.Collected.Date <= (DateTime)donor["today"], "Collection cannot be in the future.");
         int id = db.Insert(@"INSERT INTO donations(donor_id,collection_ref,collected_on,expires_on,quantity,recorded_by) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",n.DonorId,n.Reference,n.Collected.Date,n.Expires.Date,n.Units,
actor);
         for (int i = 1; i <= n.Units; i++)
         {
            int unit = db.Insert("INSERT INTO blood_stock(donation_id,unit_no) VALUES(@p0,@p1)",id,i);
            Log(db, unit, "Held", actor);
         }

         return id;
      }
      public static void Review(Db db, int id, bool approved, int actor)
      {
         DataRow row = db.One(@"SELECT screening,expires_on>CURDATE() AS fresh,quantity
            FROM donations WHERE donation_id=@p0 FOR UPDATE",id);
         Rules.Require(row["screening"].ToString()=="Pending", "Only pending collections can be reviewed.");
         Rules.Require(!approved || Convert.ToBoolean(row["fresh"]), "An expired collection cannot be released.");
         db.Run("UPDATE donations SET screening=@p0,reviewed_by=@p1,reviewed_at=NOW() WHERE donation_id=@p2",
            approved ? "Approved" : "Rejected",actor,id);
         int changed = db.Run("UPDATE blood_stock SET state=@p0 WHERE donation_id=@p1 AND state='Held'",
            approved ? "Ready" : "Discarded",id);
         Rules.Require(changed == Convert.ToInt32(row["quantity"]), "Unit count mismatch. Review cancelled.");
         db.Run(@"INSERT INTO stock_movements(unit_id,movement,actor_id)
            SELECT unit_id,@p0,@p1 FROM blood_stock WHERE donation_id=@p2",
            approved ? "Released" : "Discarded",actor,id);
      }
      public static void Discard(Db db, int unit, int actor)
      {
         int changed = db.Run("UPDATE blood_stock SET state='Discarded' WHERE unit_id=@p0 AND state='Ready'",unit);
         Rules.Require(changed == 1,"Only released, unissued stock can be discarded. Review held donations first.");
         Log(db,unit,"Discarded",actor);
      }
      public static void Issue(Db db, int request, string group, int count, int actor)
      {
         // Lock exact-group, approved units. Earliest expiry comes first, then unit ID.
         DataTable units = db.Query(@"SELECT b.unit_id FROM blood_stock b
            JOIN donations n ON n.donation_id=b.donation_id JOIN donors d ON d.donor_id=n.donor_id
            WHERE d.blood_group=@p0 AND n.screening='Approved' AND n.expires_on>CURDATE()
            AND b.state='Ready' ORDER BY n.expires_on,b.unit_id LIMIT @p1 FOR UPDATE",group,count);
         Rules.Require(units.Rows.Count == count, "Insufficient approved stock. Nothing was issued.");
         foreach (DataRow unit in units.Rows)
         {
            int id = (int)unit["unit_id"];
            int changed = db.Run(@"UPDATE blood_stock SET state='Issued',request_id=@p0
               WHERE unit_id=@p1 AND state='Ready'",request,id);
            Rules.Require(changed == 1,"Stock changed. Refresh before trying again.");
            Log(db,id,"Issued",actor);
         }
      }
   }
}
