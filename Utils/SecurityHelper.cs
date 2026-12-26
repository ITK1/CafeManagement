using System;
using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Utils
{
    
    public static class SecurityHelper
    {
        public static string HashPassword(string plainPassword)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
            var sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        public static bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            string hashOfInput = HashPassword(plainPassword);
            return string.Equals(hashOfInput, hashedPassword, StringComparison.OrdinalIgnoreCase);
        }
    }
}
