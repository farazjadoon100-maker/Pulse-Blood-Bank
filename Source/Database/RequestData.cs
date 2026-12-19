using System.Data;

namespace BloodBankSystem
{
   // Every request starts with a Pending history event, even when it has no priority row.
   internal static class RequestData
   {
      public static DataTable Search(Db db, string term, bool emergencies)
      {
         return db.Query(@"SELECT request_id AS ID,priority AS Priority,patient AS Patient,hospital AS Hospital,
            blood_group AS ABO,quantity AS Units,status AS Status,requested_at AS Requested,phone AS Phone
            FROM v_requests WHERE (@p0=0 OR priority<>'Standard')
            AND LOCATE(@p1,CONCAT_WS(' ',request_id,patient,hospital,blood_group,status,priority))>0
            ORDER BY status IN ('Pending','Approved') DESC,
            FIELD(priority,'Critical','Urgent','Standard'),requested_at",emergencies ? 1 : 0,term);
      }
      public static DataTable History(Db db, int id)
      {
         return db.Query(@"SELECT h.event_id AS ID,h.status AS Status,s.full_name AS Operator,h.changed_at AS Recorded
            FROM request_history h JOIN staff s ON s.user_id=h.changed_by WHERE request_id=@p0 ORDER BY event_id",id);
      }

      public static int Add(Db db, BloodRequest item, int actor)
      {
         int id = db.Insert(@"INSERT INTO blood_requests(patient,hospital,phone,blood_group,quantity,created_by) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",item.Patient,item.Hospital,item.Phone,item.Group,item.Units,actor);
         if (item.Priority != "Standard")
            db.Run("INSERT INTO emergency_requests(request_id,priority) VALUES(@p0,@p1)",id,item.Priority);
         Log(db,id,"Pending",actor);
         return id;
      }
      public static DataRow Lock(Db db, int id)
      {
         return db.One("SELECT status,blood_group,quantity FROM blood_requests WHERE request_id=@p0 FOR UPDATE",id);
      }
      private static void Log(Db db, int id, string status, int actor)
      {
         db.Run("INSERT INTO request_history(request_id,status,changed_by) VALUES(@p0,@p1,@p2)",id,status,actor);
      }
      public static void Update(Db db, int id, string status, int actor)
      {
         db.Run("UPDATE blood_requests SET status=@p0 WHERE request_id=@p1",status,id);
         Log(db,id,status,actor);
      }
   }
}
