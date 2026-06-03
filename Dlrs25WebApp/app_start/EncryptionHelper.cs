using System;

namespace Dlrs25WebApp.app_start
{
    public static class EncryptionHelper
    {
        public static string Encode(string plainText)
        {
            var plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainBytes);
        }

        public static string Decode(string base64Encoded)
        {
            var base64Bytes = Convert.FromBase64String(base64Encoded);
            return System.Text.Encoding.UTF8.GetString(base64Bytes);
        }
    }

}
