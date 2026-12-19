using System;

namespace BloodBankSystem
{
   // Screen fields are copied into these objects before validation.
   public abstract class Person
   {
      public string Name { get; set; }
      public string Phone { get; set; }
      public virtual void Validate()
      {
         Name = Rules.Text(Name, "Full name", 100);
         Phone = Rules.Phone(Phone);
      }
   }
   public class Staff : Person
   {
      public int Id { get; set; }
      public string Username { get; set; }
      public string Email { get; set; }
      public string Role { get; set; } = "Staff";
      public string Status { get; set; } = "Pending";
      public override void Validate()
      {
         base.Validate();
         Username = Rules.Text(Username, "Username", 50);
         Rules.Require(Username.Length >= 3, "Use at least three characters for the username.");
         Email = Rules.Email(Email);
         Rules.Choice(Role, "Administrator", "Staff");
      }
   }
   public class Donor : Person
   {
      public int Id { get; set; }
      public string Group { get; set; }
      public int Age { get; set; }
      public string Gender { get; set; }
      public string Address { get; set; }
      public bool Eligible { get; set; }
      public bool Available { get; set; }

      public override void Validate()
      {
         base.Validate();
         Rules.Choice(Group, Rules.Groups);
         Rules.Require(Age >= 1 && Age <= 120, "Enter a valid recorded age.");
         Gender = Rules.Text(Gender, "Gender", 24);
         Address = Rules.Text(Address, "Address", 200);
      }
   }
   public class Donation
   {
      public int DonorId { get; set; }
      public string Reference { get; set; }
      public int Units { get; set; }
      public DateTime Collected { get; set; }
      public DateTime Expires { get; set; }
   }
   public class BloodRequest
   {
      public string Patient { get; set; }
      public string Hospital { get; set; }
      public string Group { get; set; }
      public string Phone { get; set; }
      public int Units { get; set; }
      public string Priority { get; set; } = "Standard";
   }
   // The session never contains the password or its hash.
   public sealed class User
   {
      public int Id { get; }
      public string Name { get; }
      public string Role { get; }
      public bool IsAdmin { get { return Role == "Administrator"; } }
      public User(int id, string name, string role)
      {
         Id = id;
         Name = name;
         Role = role;
      }
   }
}
