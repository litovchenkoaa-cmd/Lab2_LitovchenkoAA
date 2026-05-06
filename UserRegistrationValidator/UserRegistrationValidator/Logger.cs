using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserRegistrationValidator
{
    // Логирование в консоль и файл
    public static class Logger
    {
        private static readonly string LogFilePath = "registration.log";
        private static readonly object fileLock = new object();

        public static void LogSuccess(string login, string maskedPassword, string maskedConfirm)
        {
            string message = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Успешная регистрация. " +
                             $"Логин: {login}, Пароль: {maskedPassword}, Подтверждение: {maskedConfirm}";
            WriteLog(message);
        }

        public static void LogFailure(string login, string maskedPassword, string maskedConfirm,
            string error, Exception ex = null)
        {
            string stackTrace = ex != null ? $"\nStackTrace: {ex}" : "";
            string message = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Ошибка регистрации. " +
                             $"Логин: {login}, Пароль: {maskedPassword}, Подтверждение: {maskedConfirm}, " +
                             $"Причина: {error}{stackTrace}";
            WriteLog(message);
        }

        private static void WriteLog(string message)
        {

            Console.WriteLine(message);

            lock (fileLock)
            {
                try
                {
                    File.AppendAllText(LogFilePath, message + Environment.NewLine, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка записи в лог-файл: {ex.Message}");
                }
            }
        }
    }
}
