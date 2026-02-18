using System;
using System.Text;

namespace PasswordManager
{
    public static class CryptoService
    {
        private static readonly byte key = 0xAA;

        public static string Encrypt(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            byte[] data = Encoding.UTF8.GetBytes(input);
            for (int i = 0; i < data.Length; i++)
                data[i] ^= key;
            return Convert.ToBase64String(data);
        }

        public static string Decrypt(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            byte[] data = Convert.FromBase64String(input);
            for (int i = 0; i < data.Length; i++)
                data[i] ^= key;
            return Encoding.UTF8.GetString(data);
        }
    }
}
