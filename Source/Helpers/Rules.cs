using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
namespace BloodBankSystem
{
   // Only these short, user-facing errors are shown directly in forms.
   public class InputError : Exception
   {
      public InputError(string message) : base(message) { }
   }
   public static class Rules
   {
      public static readonly string[] Groups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
      public static void Require(bool valid, string problem)
      {
         if (!valid) throw new InputError(problem);
      }
      public static string Text(string value, string label, int max)
      {
         value = (value ?? "").Trim();
         Require(value.Length > 0 && value.Length <= max, label + " must contain 1 to " + max + " characters.");
         return value;
      }
      public static string Phone(string value)
      {
         string phone = Regex.Replace(value ?? "", @"[ ()-]", "");

         Require(Regex.IsMatch(phone, @"^\+?[0-9]{7,15}\z"), "Enter a phone number with 7 to 15 digits.");
         return phone;
      }
      public static string Email(string value)
      {
         string email = Text(value, "Email", 120);
         try
         {
            var parsed = new MailAddress(email);
            Require(parsed.Address == email && parsed.Host.Contains("."), "Enter a valid email address.");
            return email;
         }
         catch (FormatException) { throw new InputError("Enter a valid email address."); }
      }
      public static void Choice(string value, params string[] allowed)
      {
         Require(Array.IndexOf(allowed, value) >= 0, "Select a valid option.");
      }
      public static void NewPassword(string password, string confirmation)
      {
         Require(password == confirmation, "The passwords do not match.");
         Require(password != null && password.Length >= 8 && password.Length <= 128 &&
            Regex.IsMatch(password, "[0-9]") && Regex.IsMatch(password, "[A-Za-z]"),
            "Use 8 to 128 characters with a letter and a digit.");
      }
   }
}
