using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SimOverlay.Core
{
    public static class Integrity
    {
        public static string ComputeSha256Hex(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("filePath is required.", nameof(filePath));
            }

            using (var stream = File.OpenRead(filePath))
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(stream);
                return ToHex(hash);
            }
        }

        public static string ComputeSha256Hex(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            using (var sha = SHA256.Create())
            {
                return ToHex(sha.ComputeHash(data));
            }
        }

        public static bool VerifySha256(string filePath, string expectedHex)
        {
            if (string.IsNullOrWhiteSpace(expectedHex))
            {
                return false;
            }

            var actual = ComputeSha256Hex(filePath);
            return string.Equals(NormalizeHex(actual), NormalizeHex(expectedHex), StringComparison.OrdinalIgnoreCase);
        }

        public static string NormalizeHex(string hex)
        {
            if (hex == null)
            {
                return string.Empty;
            }

            return hex.Trim().Replace(" ", string.Empty).ToLowerInvariant();
        }

        private static string ToHex(byte[] hash)
        {
            var sb = new StringBuilder(hash.Length * 2);
            for (var i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }

            return sb.ToString();
        }
    }
}
