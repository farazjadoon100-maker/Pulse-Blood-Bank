using System.Security.Cryptography;

namespace BloodBankSystem
{
   // Generate a fresh random salt for each application and every password change.
   internal static class PasswordHelper
   {
      public static byte[] NewSalt()
      {
         return RandomNumberGenerator.GetBytes(16);
      }
      // The SQL seed uses the same SHA-256 settings and a different salt per account.
      public static byte[] Hash(string password, byte[] salt)
      {
         return Rfc2898DeriveBytes.Pbkdf2(password, salt, 600000, HashAlgorithmName.SHA256,
32);
      }
      public static bool Matches(string password, byte[] salt, byte[] stored)
      {
         return CryptographicOperations.FixedTimeEquals(Hash(password, salt), stored);
      }
   }
}
