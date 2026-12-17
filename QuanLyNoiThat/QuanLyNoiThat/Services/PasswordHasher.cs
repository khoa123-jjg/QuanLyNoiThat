using System;
using System.Security.Cryptography;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Tiện ích băm và kiểm tra mật khẩu bằng PBKDF2 (tương thích ngược với dữ liệu mẫu).
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "HASH_V1:";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Mật khẩu không được để trống.");

            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                return Prefix + Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string inputPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(storedPassword))
                return false;

            // Tương thích ngược với tài khoản mẫu lưu văn bản thuần trong script khởi tạo
            if (!storedPassword.StartsWith(Prefix, StringComparison.Ordinal))
            {
                return string.Equals(inputPassword, storedPassword, StringComparison.Ordinal);
            }

            string payload = storedPassword.Substring(Prefix.Length);
            string[] parts = payload.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(inputPassword, salt, Iterations))
            {
                byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                return SlowEquals(actualHash, expectedHash);
            }
        }

        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
