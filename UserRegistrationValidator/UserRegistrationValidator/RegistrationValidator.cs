using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UserRegistrationValidator
{
    public static class RegistrationValidator
    {
        // Запрещённые логины
        private static readonly HashSet<string> ForbiddenLogins = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            "admin", "root", "moderator", "support", "administrator",
            "user", "test", "guest", "anonymous", "system"
        };

        // Допустимые спецсимволы для пароля
        private const string SpecialChars = "!@#$%^&*()_+-=[]{};':\"\\|,.<>/?";

        private static string EscapeForCharClass(string chars)
        {

            return chars
                .Replace(@"\", @"\\")
                .Replace("]", @"\]")
                .Replace("^", @"\^")
                .Replace("-", @"\-");
        }


        public static (bool Success, string Message) Validate(
            string login, string password, string confirmPassword)
        {
            if (string.IsNullOrEmpty(login))
                return (false, "Логин не может быть пустым.");

            // Определяем тип логина и проверяем формат
            if (IsPhoneFormat(login))
            {
                if (!Regex.IsMatch(login, @"^\+\d-\d{3}-\d{3}-\d{4}$"))
                    return (false, "Неверный формат телефона. Ожидается +X-XXX-XXX-XXXX.");
            }
            else if (IsEmailFormat(login))
            {

                if (!Regex.IsMatch(login,
                        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                    return (false, "Неверный формат электронной почты.");
            }
            else // строковый логин
            {
                if (ForbiddenLogins.Contains(login))
                    return (false, "Данный логин запрещён к использованию.");
                if (login.Length < 5)
                    return (false, "Логин должен содержать минимум 5 символов.");
                if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
                    return (false,
                        "Строковый логин может содержать только латинские буквы, цифры и знак подчёркивания.");
            }

            

            // Проверка пароля
            // Допустимые символы: кириллица, цифры, спецсимволы
            if (string.IsNullOrEmpty(password))
                return (false, "Пароль не может быть пустым.");

            if (password.Length < 7)
                return (false, "Пароль должен содержать минимум 7 символов.");


            string specialCharsEscaped = EscapeForCharClass(SpecialChars);

            string allowedPwdPattern = $"^[А-ЯЁа-яё\\d{specialCharsEscaped}]+$";
            if (!Regex.IsMatch(password, allowedPwdPattern))
                return (false,
                    $"Пароль может содержать только кириллические буквы, цифры и спецсимволы ({SpecialChars}).");

            if (!Regex.IsMatch(password, "[А-ЯЁ]"))
                return (false, "Пароль должен содержать хотя бы одну заглавную кириллическую букву.");

            if (!Regex.IsMatch(password, "[а-яё]"))
                return (false, "Пароль должен содержать хотя бы одну строчную кириллическую букву.");

            if (!Regex.IsMatch(password, @"\d"))
                return (false, "Пароль должен содержать хотя бы одну цифру.");

            string escapedSpecials = Regex.Escape(SpecialChars);
            if (!Regex.IsMatch(password, $"[{specialCharsEscaped}]"))
                return (false, "Пароль должен содержать хотя бы один спецсимвол.");

            if (password != confirmPassword)
                return (false, "Пароль и подтверждение не совпадают.");

            return (true, "");
        }

        private static bool IsPhoneFormat(string s)
        {

            return s.StartsWith("+") && s.Contains("-");
        }

        private static bool IsEmailFormat(string s)
        {

            return s.Contains("@") && s.LastIndexOf('.') > s.IndexOf('@');
        }
    }
}
