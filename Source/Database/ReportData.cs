using System.Data;

namespace BloodBankSystem
{
   // Report titles select a fixed query. User text is never appended as SQL.
   internal static class ReportData
   {
      public static DataTable Read(Db db, string report)
      {
         // Only these prewritten queries can be selected by the report menu.
         switch (report)
         {
            case "Dashboard":
               return db.Query("SELECT * FROM v_dashboard");
            case "Blood availability":
            case "Low stock":
               string filter = report == "Low stock" ? " WHERE available<low_limit" : "";
               return db.Query(@"SELECT blood_group AS ABO,available AS Units,stock_status AS Status,low_limit AS Minimum
                 FROM v_availability" + filter + " ORDER BY display_order");
            case "Donor registration":
               return db.Query(@"SELECT donor_id AS ID,full_name AS Donor,blood_group AS ABO,registered_at AS Registered,
                 IF(active,'Active','Inactive') AS Status FROM donors ORDER BY donor_id DESC");
            case "Donation history":
               return Inventory.Collections(db,0);
            case "Emergency requests":
               return RequestData.Search(db,"",true);
            case "Completed requests":
               return db.Query(@"SELECT request_id AS ID,priority AS Priority,patient AS Patient,hospital AS Hospital,
                 blood_group AS ABO,quantity AS Units,requested_at AS Requested,status AS Status
                 FROM v_requests WHERE status='Fulfilled' ORDER BY requested_at DESC");

            case "Staff records":
               return Accounts.List(db,"");
            case "Unit register":
            case "Expired units":
            case "Near expiry":
               string where = "";
               if (report == "Expired units") where = " WHERE unit_status='Expired'";
               if (report == "Near expiry") where = " WHERE unit_status='Available' AND expires_on<=CURDATE()+INTERVAL 7 DAY";
               return db.Query(@"SELECT unit_id AS ID,collection_ref AS Reference,blood_group AS ABO,unit_status AS Status,
                 screening AS Screening,collected_on AS Collected,expires_on AS Expiry,request_id AS Request
                 FROM v_units" + where + " ORDER BY expires_on,unit_id");
            case "Monthly donations":
               return db.Query(@"SELECT DATE_FORMAT(collected_on,'%Y-%m') AS Period,COUNT(*) AS Collections,
                 SUM(quantity) AS Units FROM donations WHERE screening='Approved'
                 GROUP BY Period ORDER BY Period DESC");
            case "Movement history":
               return db.Query(@"SELECT m.movement_id AS ID,m.unit_id AS Unit,u.blood_group AS ABO,
                 m.movement AS Movement,IF(m.movement='Issued',u.request_id,NULL) AS Request,
                 s.full_name AS Operator,m.moved_at AS Recorded FROM stock_movements m
                 JOIN v_units u USING(unit_id) JOIN staff s ON m.actor_id=s.user_id
                 ORDER BY m.moved_at DESC,m.movement_id DESC");
            default: throw new InputError("Choose a report.");
         }
      }
   }
}
