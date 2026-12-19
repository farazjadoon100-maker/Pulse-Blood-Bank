using System;
using System.Data;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using BloodBankSystem;
// Run only against the separate disposable database described in Checks/README.md.
class Checks
{
   static int passed;
   static void Check(bool ok, string action)
   {
      if (!ok) throw new Exception("FAILED " + action);
      Console.WriteLine("PASS " + action);
      passed++;
   }
   static void Block(Action action, string match)
   {
      try { action(); }
      catch (InputError ex)
      {
         Check(ex.Message.Contains(match,StringComparison.OrdinalIgnoreCase), "Blocked • " + ex.Message);
         return;
      }
      throw new Exception("Expected rejection for " + match);
   }
   // Test credentials exist only for this run.
   static string NewName() => "T" + Guid.NewGuid().ToString("N").Substring(0, 12);
   static string NewPassword() => "P7" + Guid.NewGuid().ToString("N");

   static void AddUser(Db db, int id, string name, string password, string role, string status)
   {
      byte[] salt = PasswordHelper.NewSalt();
      db.Run("INSERT INTO users(user_id,username,password_hash,salt,role,status) " +
             "VALUES(@p0,@p1,@p2,@p3,@p4,@p5)", id, name, PasswordHelper.Hash(password,salt), salt, role, status);
   }

   static void Main()
   {
      string connection = Environment.GetEnvironmentVariable("BLOODBANK_CONNECTION");
      if (new MySqlConnectionStringBuilder(connection ?? "").Database != "pulse_course_checks")
         throw new Exception("Set BLOODBANK_CONNECTION for a fresh pulse_course_checks database only.");
      var bank = new Bank();
      string user = NewName(), demo = NewPassword();
      string operatorName = NewName(), operatorPassword = NewPassword();
      string applicantName = NewName(), applicantPassword = NewPassword();

      // Connect only after the database-name check above. Never reuse a populated schema.
      using (var db = new Db())
      {
         if (db.One("SELECT DATABASE() AS dbname")["dbname"].ToString() != "pulse_course_checks" ||
             db.Number("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema=DATABASE()") != 0)
            throw new Exception("Checks require a fresh empty pulse_course_checks database.");
         db.Run(System.IO.File.ReadAllText(System.IO.Path.Combine("SQL", "Blood_Bank_Database.sql")));
      }
      using (var db = new Db(true))
      {
         AddUser(db, 1, user, demo, "Administrator", "Active");
         AddUser(db, 2, operatorName, operatorPassword, "Staff", "Active");
         AddUser(db, 3, applicantName, applicantPassword, "Staff", "Pending");
         db.Run(System.IO.File.ReadAllText(System.IO.Path.Combine("Checks", "Fixtures.sql")));
         db.Save();
      }
      Block(() => bank.SignIn(user,NewPassword()),"Incorrect");
      Block(() => bank.SignIn(NewName(),demo),"Incorrect");
      bank.SignIn(user,demo);
      Check(bank.Current.IsAdmin,"Active administrator login");
      var first = bank.Report("Dashboard").Rows[0];
      Check(Convert.ToInt32(first["units"])==22 && Convert.ToInt32(first["expired"])==5 &&
         Convert.ToInt32(first["near_expiry"])==3 && Convert.ToInt32(first["unavailable"])==1 &&
         Convert.ToInt32(first["low_stock"])==3 && Convert.ToInt32(first["emergencies"])==2 &&
         Convert.ToInt32(first["pending"])==2 && Convert.ToInt32(first["completed"])==10 &&
         Convert.ToInt32(first["active_staff"])==2 && Convert.ToInt32(first["donors"])==12 &&
         Convert.ToInt32(first["staff"])==3,"All eleven initial totals");

      foreach (string report in new []{"Blood availability","Low stock","Donor registration","Donation history",
         "Emergency requests","Completed requests","Staff records","Unit register","Expired units","Near expiry",
         "Monthly donations","Movement history"})
         Check(bank.Report(report).Rows.Count>0,report);
      var staff = new Bank();
      staff.SignIn(operatorName,operatorPassword);
      Check(!staff.Current.IsAdmin, "Seeded staff login");
      Block(()=>staff.SignIn(applicantName,applicantPassword),"approval");
      staff.SignIn(operatorName,operatorPassword);
      Block(()=>staff.DeleteDonor(1),"Administrator");
      Block(()=>staff.SetMinimum("A+",8),"Administrator");
      Block(()=>bank.DeleteDonor(1),"collections");
      Block(()=>bank.SetMinimum("A+",0),"minimum");
      bank.SetMinimum("A+",8);
      Check(bank.Report("Low stock").Select("ABO='A+'").Length==1, "Minimum changes status");
      bank.SetMinimum("A+",3);
      var unused = new Donor {Name="Profile test", Phone="00001234000", Group="B+", Age=26,
         Gender="Unspecified", Address="Test"};
      int unusedId = bank.SaveDonor(unused);
      bank.DeleteDonor(unusedId);
      Check(bank.Donors("Profile test").Rows.Count==0, "Unused profile deleted");
      Check(bank.Donors("O'Neil").Rows.Count==0, "Apostrophe treated as search data");
      Staff s = new Staff { Username=NewName(),Name="Test Operator",Email="operator@example.invalid",Phone="00005551234",
         Role="Administrator",Status="Active" };
      string pw = NewPassword();
      Block(()=>staff.Register(s,pw,"x"),"match");
      Block(()=>staff.Register(s,"123","123"),"letter");
      Block(()=>Rules.Phone("123"),"digits");
      s.Id = staff.Register(s,pw,pw);
      Block(()=>staff.Register(s,pw,pw),"Duplicate");
      Block(()=>staff.SignIn(s.Username,pw),"approval");
      string firstUsername = s.Username;
      s.Username=NewName();
      Block(()=>staff.Register(s,pw,pw),"Duplicate");
      Check(bank.StaffList(s.Username).Rows.Count==0,"Duplicate profile rolls back username insert");
      s.Username=firstUsername;
      Check(bank.StaffList(s.Username).Rows[0]["Role"].ToString()=="Staff","Registration cannot set an administrator role");
      s.Role="Staff";
      s.Status="Rejected";
      bank.EditStaff(s);
      Block(()=>staff.SignIn(s.Username,pw),"rejected");
      s.Status="Active";
      bank.EditStaff(s);
      staff.SignIn(s.Username,pw);
      Check(!staff.Current.IsAdmin,"Approved staff sign-in");
      Block(()=>staff.Report("Staff records"),"Administrator");
      Block(()=>staff.Screen(9,true),"Administrator");

      Block(()=>staff.Decide(1,"Approved"),"Administrator");
      string changedPassword = NewPassword();
      staff.ChangePassword(pw,changedPassword,changedPassword);
      Block(()=>staff.SignIn(s.Username,pw),"Incorrect");
      staff.SignIn(s.Username,changedPassword);
      s.Status="Inactive";
      bank.EditStaff(s);
      Block(()=>staff.Donors(),"access changed");
      Check(staff.Current==null,"Revoked session cleared");
      var donor = new Donor {Name="Demo Code",Phone="00004561234",Age=27,Address="Demo area",Gender="Unspecified",
         Eligible=true,Available=true,Group="O-"};
      donor.Id = bank.SaveDonor(donor);
      donor.Name="Demo Edited";
      bank.SaveDonor(donor);
      Check(bank.Donors("Edited","O-",true).Rows.Count==1 && bank.Donors(donor.Id.ToString()).Rows.Count==1,"Donor update and search");
      bank.SetActive(donor.Id,false);
      Check(bank.Donors("Edited","O-",true).Rows.Count==0,"Inactive donor excluded");
      bank.SetActive(donor.Id,true);
      var n = new Donation
{ DonorId=donor.Id,Collected=DateTime.Today,Expires=DateTime.Today.AddDays(3),Units=2,Reference ="TEST-102"};
      n.Units=0;
      Block(()=>bank.Collect(n),"1 to 50");
      n.Units=2;
      int donation = bank.Collect(n);
      Check(bank.Available("O-")==0 && bank.Donations(donor.Id).Rows.Count==1,"Held, rejected and expired units unavailable");
      Block(()=>bank.Collect(n),"duplicate");
      donor.Group="B+";
      Block(()=>bank.SaveDonor(donor),"locked");
      bank.Screen(donation,true);
      Block(()=>bank.Screen(donation,true),"pending");
      Check(bank.Available("O-")==2,"Approved donation releases units");
      var req = new BloodRequest { Patient="Test case",Hospital="Demo",Phone="000000000",Group="O-",Units=3,Priority="Critical" };
      int emergency = bank.Request(req);
      Check(bank.Requests("Test case",true).Rows.Count==1,"Emergency request and search");
      Block(()=>bank.Decide(emergency,"Fulfilled",true),"status");
      bank.Decide(emergency,"Approved");
      Block(()=>bank.Decide(emergency,"Fulfilled",true),"Insufficient");
      Check(bank.Available("O-")==2 && bank.History(emergency).Rows.Count==2,"Shortage keeps stock and status intact");
      bank.Decide(emergency,"Cancelled");
      req.Units=1;
      req.Priority="Standard";
      int ordinary = bank.Request(req);
      bank.Decide(ordinary,"Approved");
      Block(()=>bank.Decide(ordinary,"Fulfilled"),"clearance");
      bank.Screen(9,true);
      bank.Decide(ordinary,"Fulfilled",true);
      Block(()=>bank.Decide(ordinary,"Fulfilled",true),"status");
      Check(bank.Available("O-")==2 && bank.History(ordinary).Rows.Count==3,"Single issue and history");
      DataRow issued = bank.Report("Unit register").Select("Request="+ordinary)[0];

      Check(issued["Reference"].ToString()=="TEST-102","Earliest expiry first");
      Block(()=>bank.Discard((int)issued["ID"]),"released");
      int discard = (int)bank.Report("Unit register").Select("Reference='TEST-102' AND Status='Available'")[0]["ID"];
      bank.Discard(discard);
      Check(bank.Available("O-")==1,"Discard reduces available count");
      int a = bank.Request(req), b = bank.Request(req);
      bank.Decide(a,"Approved");
      bank.Decide(b,"Approved");
      var second = new Bank();
      second.SignIn(user,demo);
      int issuedCount=0;
      void Attempt(Bank session,int id)
      {
         try { session.Decide(id,"Fulfilled",true); System.Threading.Interlocked.Increment(ref issuedCount); }
         catch(InputError ex) when(ex.Message.Contains("Insufficient")) { }
      }
      Parallel.Invoke(()=>Attempt(bank,a),()=>Attempt(second,b));
      Check(issuedCount==1 && bank.Available("O-")==0,"Concurrent requests cannot double-issue the last unit");
      var reject = new Donation
{DonorId=donor.Id,Collected=DateTime.Today.AddDays(-1),Expires=DateTime.Today.AddDays(7),
         Reference="TEST-REJECT",Units=1};
      int rejected=bank.Collect(reject);
      bank.Screen(rejected,false);
      Check(bank.Available("O-")==0 && bank.Report("Unit register").Select("Reference='TEST-REJECT' AND Status='Discarded'").Length==1,"Screening rejection discards the held unit");
      reject.Collected=DateTime.Today.AddDays(-4);
      reject.Expires=DateTime.Today;
      reject.Reference="TEST-EXPIRED";
      Block(()=>bank.Screen(bank.Collect(reject),true),"expired");
      int refused=bank.Request(req);
      bank.Decide(refused,"Rejected");
      Block(()=>bank.Decide(refused,"Approved"),"status");
      bank.Logout();
      Block(()=>bank.Report("Dashboard"),"sign in");
      var bad = new MySqlConnectionStringBuilder(connection) { Port=1,ConnectionTimeout=1 };
      Environment.SetEnvironmentVariable("BLOODBANK_CONNECTION",bad.ConnectionString);
      Block(()=>bank.SignIn(user,demo),"connect");
      Console.WriteLine(passed + " checks passed.");
   }
}
