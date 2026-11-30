using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace fas_final.Services
{
    public static class SecurityHelper
    {
        private const string HashPrefix = "PBKDF2$";
        private const int Iterations = 10000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        /// <summary>
        /// Hashes a plaintext password using PBKDF2 (HMAC-SHA256) with a random 128-bit salt.
        /// If the input is already hashed, returns it unchanged.
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return password;
            if (password.StartsWith(HashPrefix, StringComparison.Ordinal)) return password;

            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(KeySize);
            }

            return string.Format("{0}{1}${2}${3}",
                HashPrefix,
                Iterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        /// <summary>
        /// Verifies an entered password against a stored password.
        /// Supports both PBKDF2-SHA256 hashes and legacy plaintext seeded passwords seamlessly.
        /// </summary>
        public static bool VerifyPassword(string enteredPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(enteredPassword) || string.IsNullOrEmpty(storedPassword))
                return false;

            if (storedPassword.StartsWith(HashPrefix, StringComparison.Ordinal))
            {
                try
                {
                    string[] parts = storedPassword.Split('$');
                    if (parts.Length != 4) return false;
                    int iterations = int.Parse(parts[1]);
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expectedHash = Convert.FromBase64String(parts[3]);

                    byte[] actualHash;
                    using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, iterations, HashAlgorithmName.SHA256))
                    {
                        actualHash = pbkdf2.GetBytes(expectedHash.Length);
                    }

                    return FixedTimeEquals(actualHash, expectedHash);
                }
                catch
                {
                    return false;
                }
            }

            // Backwards-compatible fallback for existing seeded plaintext passwords (e.g., demo123)
            return string.Equals(enteredPassword, storedPassword, StringComparison.Ordinal);
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true; // Optional field
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true; // Optional field
            string digits = Regex.Replace(phone, @"[^\d]", "");
            return digits.Length >= 7 && digits.Length <= 15;
        }
    }
}
