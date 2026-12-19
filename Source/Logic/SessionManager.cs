using System;
using System.Data;
namespace BloodBankSystem
{
   // Each sign-in owns a separate session. Forms share this same object.
   public partial class Bank
   {
      public User Current { get; private set; }
      public void SignIn(string username, string password)
      {
         Logout();
         username = Rules.Text(username, "Username", 50);
         Rules.Require(!string.IsNullOrEmpty(password), "Enter your password.");
         using (var db = new Db())
         {
            DataTable found = Accounts.Find(db, username);
            const string failure = "Incorrect username or password.";
            Rules.Require(found.Rows.Count == 1, failure);
            DataRow row = found.Rows[0];
            Rules.Require(PasswordHelper.Matches(password, (byte[])row["salt"], (byte[])row["password_hash"]), failure);
            string status = row["status"].ToString();
            Rules.Require(status == "Active", status == "Pending" ?
               "Awaiting administrator approval." : "Account inactive or rejected. Contact your administrator.");
            Current = new User((int)row["user_id"], row["full_name"].ToString(), row["role"].ToString());
         }
      }
      public void Logout() { Current = null; }
      // Re-check status and role in MySQL. During writes the shared lock lasts until commit.
      private Db Open(bool write = false, bool admin = false)
      {
         Rules.Require(Current != null, "Sign in again.");
         var db = new Db(write);
         try
         {
            if (!Accounts.HasAccess(db, Current, write))
            {
               Logout();
               throw new InputError("Your access changed. Sign in again.");
            }
            Rules.Require(!admin || Current.IsAdmin, "Administrator access required.");
            return db;

         }
         catch { db.Dispose(); throw; }
      }
      public int Register(Staff person, string password, string confirmation)
      {
         person.Validate();
         Rules.NewPassword(password, confirmation);
         byte[] salt = PasswordHelper.NewSalt();
         using (var db = new Db(true))
         {
            // Public registration always relies on the Staff and Pending defaults.
            int id = Accounts.Create(db, person, salt, PasswordHelper.Hash(password, salt));
            db.Save();
            return id;
         }
      }
      public void ChangePassword(string old, string password, string confirmation)
      {
         Rules.NewPassword(password, confirmation);
         Rules.Require(old != password, "Choose a different password.");
         using (var db = Open(true))
         {
            Accounts.ChangePassword(db, Current.Id, old, password);
            db.Save();
         }
      }
      public DataTable StaffList(string search = "")
      {
         using (var db = Open(false, true)) return Accounts.List(db, search.Trim());
      }
      public void EditStaff(Staff person)
      {
         person.Validate();
         Rules.Choice(person.Status, "Active", "Rejected", "Inactive");
         using (var db = Open(true, true))
         {
            Rules.Require(Current.Id != person.Id, "You cannot change your own access here.");
            Accounts.Update(db, person);
            db.Save();
         }
      }
   }
}
