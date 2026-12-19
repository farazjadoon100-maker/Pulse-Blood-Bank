using System;
using System.Data;
namespace BloodBankSystem
{
   // Form actions enter here. Validation and permissions run before any updates.
   public partial class Bank
   {
      public DataTable Donors(string search = "", string group = "", bool candidates = false)
      {
         using (var db = Open()) return Registry.Search(db, search.Trim(), group, candidates);
      }
      public int SaveDonor(Donor person)
      {
         person.Validate();
         using (var db = Open(true))
         {
            int id = Registry.Save(db, person);
            db.Save();
            return id;
         }
      }
      public void DeleteDonor(int id)
      {
         using (var db = Open(true, true))
         {
            Registry.Delete(db, id);
            db.Save();
         }
      }
      public void SetMinimum(string group, int minimum)
      {
         Rules.Choice(group, Rules.Groups);
         Rules.Require(minimum >= 1 && minimum <= 999, "Enter a minimum between 1 and 999.");
         using (var db = Open(true, true))
         {
            Inventory.SetMinimum(db, group, minimum);
            db.Save();
         }
      }
      public void SetActive(int id, bool active)
      {
         using (var db = Open(true, true))
         {
            Registry.SetActive(db, id, active);
            db.Save();
         }
      }

      public DataTable Donations(int donor = 0)
      {
         using (var db = Open()) return Inventory.Collections(db, donor);
      }
      public int Collect(Donation donation)
      {
         donation.Reference = Rules.Text(donation.Reference, "Collection reference", 40);
         Rules.Require(donation.Units >= 1 && donation.Units <= 50, "Enter 1 to 50 units.");
         Rules.Require(donation.Expires.Date > donation.Collected.Date, "Expiry must follow collection.");
         using (var db = Open(true))
         {
            int id = Inventory.Collect(db, donation, Current.Id);
            db.Save();
            return id;
         }
      }
      public void Screen(int id, bool approved)
      {
         using (var db = Open(true, true))
         {
            Inventory.Review(db, id, approved, Current.Id);
            db.Save();
         }
      }
      public void Discard(int unit)
      {
         using (var db = Open(true, true))
         {
            Inventory.Discard(db, unit, Current.Id);
            db.Save();
         }
      }
      public DataTable Requests(string search = "", bool emergencies = false)
      {
         using (var db = Open()) return RequestData.Search(db, search.Trim(), emergencies);
      }
      public DataTable History(int request)
      {
         using (var db = Open()) return RequestData.History(db, request);
      }
      public int Available(string group)
      {
         Rules.Choice(group, Rules.Groups);
         using (var db = Open()) return Inventory.Available(db, group);

      }

      public int Request(BloodRequest item)
      {
         item.Patient = Rules.Text(item.Patient, "Patient name", 100);
         item.Hospital = Rules.Text(item.Hospital, "Hospital name", 140);
         item.Phone = Rules.Phone(item.Phone);
         Rules.Choice(item.Group, Rules.Groups);
         Rules.Choice(item.Priority, "Standard", "Urgent", "Critical");
         Rules.Require(item.Units >= 1 && item.Units <= 100, "Enter 1 to 100 units.");
         using (var db = Open(true))
         {
            int id = RequestData.Add(db, item, Current.Id);
            db.Save();
            return id;
         }
      }
      // Approval changes the queue only. Fulfilment also locks and issues the full quantity.
      public void Decide(int id, string action, bool clearanceConfirmed = false)
      {
         Rules.Choice(action, "Approved", "Rejected", "Cancelled", "Fulfilled");
         using (var db = Open(true, true))
         {
            DataRow request = RequestData.Lock(db, id);
            string current = request["status"].ToString();
            bool allowed = current == "Pending" && (action == "Approved" || action == "Rejected" || action == "Cancelled");
            if (current == "Approved") allowed = action == "Fulfilled" || action == "Cancelled";
            Rules.Require(allowed, "That status change is not permitted. Refresh the queue.");
            if (action == "Fulfilled")
            {
               Rules.Require(clearanceConfirmed, "Confirm independent clinical clearance before issue.");
               Inventory.Issue(db, id, request["blood_group"].ToString(), Convert.ToInt32(request["quantity"]), Current.Id);
            }
            RequestData.Update(db, id, action, Current.Id);
            db.Save();
         }
      }
      public DataTable Report(string name)
      {
         using (var db = Open(false, name == "Staff records"))
            return ReportData.Read(db, name);
      }
   }
}
