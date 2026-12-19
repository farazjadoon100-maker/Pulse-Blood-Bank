using System.Data;

namespace BloodBankSystem
{
   // Keep account and staff profile writes together using the transaction supplied by Bank.
   internal static class Accounts
   {
      public static DataTable Find(Db db, string name)
      {
         return db.Query(@"SELECT u.user_id,s.full_name,u.role,u.status,u.salt,u.password_hash
            FROM users u JOIN staff s USING(user_id) WHERE u.username=@p0", name);
      }
      public static bool HasAccess(Db db, User user, bool write)
      {
         string sql = "SELECT user_id FROM users WHERE user_id=@p0 AND status='Active' AND role=@p1";
         if (write) sql += " FOR SHARE";
         return db.Number(sql, user.Id, user.Role) == user.Id;
      }
      public static int Create(Db db, Staff person, byte[] salt, byte[] hash)
      {
         int id = db.Insert("INSERT INTO users(username,salt,password_hash) VALUES(@p0,@p1,@p2)",
            person.Username, salt, hash);
         db.Run("INSERT INTO staff(user_id,full_name,email,phone) VALUES(@p0,@p1,@p2,@p3)",
            id, person.Name, person.Email, person.Phone);
         return id;
      }

      public static DataTable List(Db db, string term)
      {
         return db.Query(@"SELECT user_id AS ID,full_name AS Name,username AS Username,role AS Role,
            status AS Status,email AS Email,phone AS Phone FROM users JOIN staff USING(user_id)
            WHERE LOCATE(@p0,CONCAT_WS(' ',full_name,username,email,status))>0
            ORDER BY status='Pending' DESC,user_id DESC", term);
      }
      public static void Update(Db db, Staff s)
      {
         db.One("SELECT user_id FROM users WHERE user_id=@p0 FOR UPDATE", s.Id);
         db.Run("UPDATE users SET username=@p0,role=@p1,status=@p2 WHERE user_id=@p3",
            s.Username, s.Role, s.Status, s.Id);
         db.Run("UPDATE staff SET full_name=@p0,email=@p1,phone=@p2 WHERE user_id=@p3",
            s.Name, s.Email, s.Phone, s.Id);
      }
      public static void ChangePassword(Db db, int id, string old, string next)
      {
         DataRow row = db.One("SELECT salt,password_hash FROM users WHERE user_id=@p0 FOR UPDATE", id);
         Rules.Require(PasswordHelper.Matches(old, (byte[])row["salt"], (byte[])row["password_hash"]),
            "Current password is incorrect.");
         byte[] salt = PasswordHelper.NewSalt();
         db.Run("UPDATE users SET salt=@p0,password_hash=@p1 WHERE user_id=@p2", salt, PasswordHelper.Hash(next, salt), id);
      }
   }
}
