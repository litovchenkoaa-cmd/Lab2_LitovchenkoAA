using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace UserRegistrationValidator
{
    // Маскирование
    public static class PasswordMasker
    {
        public static string Mask(string password)
        {
            if (password == null) return "****NULL****";
            using (var sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                // Берём первые 4 байта, преобразуем в 8 шестнадцатеричных символов
                string hex = BitConverter.ToString(hash, 0, 4).Replace("-", "");
                return "****" + hex + "****";
            }
        }
    }
}
