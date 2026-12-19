using System.Data;

namespace BloodBankSystem
{
   // A donor profile can change without rewriting a collection or an issue record.
   internal static class Registry
   {
      public static DataTable Search(Db db, string term, string group, bool candidates)
      {
         // Compute the last collection date directly, including collections held for
// review.
         return db.Query(@"SELECT donor_id AS ID,full_name AS Name,blood_group AS ABO,phone AS Phone,
            IF(eligible,'Yes','No') AS Eligible,IF(available,'Yes','No') AS Available,
            IF(active,'Active','Inactive') AS Status,
            (SELECT MAX(collected_on) FROM donations n WHERE n.donor_id=d.donor_id) AS LastDonation,
            age AS Age,gender AS Gender,address AS Address
            FROM donors d WHERE (@p0='' OR LOCATE(@p0,full_name)>0 OR CAST(donor_id AS CHAR)=@p0 OR blood_group=@p0)
            AND (@p1='' OR blood_group=@p1) AND (@p2=0 OR (active AND eligible AND available))
            ORDER BY active DESC,full_name",term,group,candidates ? 1 : 0);
      }
      public static int Save(Db db, Donor person)
      {
         if (person.Id == 0)
            return db.Insert(@"INSERT INTO donors(full_name,phone,blood_group,age,gender,address,eligible,available)
               VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)",
person.Name,person.Phone,person.Group,
               person.Age,person.Gender,person.Address,person.Eligible,person.Available);

         // Historical units refer to this group, so freeze it once a collection exists.
         DataRow donor = db.One("SELECT blood_group FROM donors WHERE donor_id=@p0 FOR UPDATE",person.Id);
         if (person.Group != donor["blood_group"].ToString())
            Rules.Require(db.Number("SELECT COUNT(*) FROM donations WHERE donor_id=@p0",person.Id)==0,
               "This donor has collections. The recorded blood group is locked.");
         db.Run(@"UPDATE donors SET full_name=@p0,phone=@p1,blood_group=@p2,age=@p3,gender=@p4,
            address=@p5,eligible=@p6,available=@p7 WHERE donor_id=@p8",
person.Name,person.Phone,person.Group,
person.Age,person.Gender,person.Address,person.Eligible,person.Available,person.Id);
         return person.Id;
      }
      // Preserve donation history. Only a profile with no collections can be removed.
      public static void Delete(Db db, int id)
      {
         db.One("SELECT donor_id FROM donors WHERE donor_id=@p0 FOR UPDATE", id);
         Rules.Require(db.Number("SELECT COUNT(*) FROM donations WHERE donor_id=@p0", id) ==
0,
            "This donor has collections. Deactivate the profile to retain its history.");
         db.Run("DELETE FROM donors WHERE donor_id=@p0", id);
      }
      public static void SetActive(Db db, int id, bool active)
      {
         db.Run("UPDATE donors SET active=@p0 WHERE donor_id=@p1",active,id);
      }
   }
}
