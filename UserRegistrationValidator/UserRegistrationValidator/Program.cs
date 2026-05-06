using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace UserRegistrationValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите режим работы:");
            Console.WriteLine("1 - Ручной ввод данных");
            Console.WriteLine("2 - Запуск автоматических тестов");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ManualInput();
            }
            else if (choice == "2")
            {
                RunTests();
            }
            else
            {
                Console.WriteLine("Неверный выбор. Запуск тестов по умолчанию.");
                RunTests();
            }

            Console.WriteLine("\nВсе операции завершены. Лог записан в файл registration.log");
            Console.ReadKey();
        }

        
        static void ManualInput()
        {
            Console.WriteLine("\n=== РЕЖИМ РУЧНОГО ВВОДА ===");
            Console.WriteLine("Введите данные для проверки регистрации");

            Console.Write("Логин: ");
            string login = Console.ReadLine() ?? "";

            Console.Write("Пароль: ");
            string password = Console.ReadLine() ?? "";

            Console.Write("Подтверждение пароля: ");
            string confirm = Console.ReadLine() ?? "";

            // Валидация
            var (success, message) = RegistrationValidator.Validate(login, password, confirm);
            string maskedPwd = PasswordMasker.Mask(password);
            string maskedConfirm = PasswordMasker.Mask(confirm);

            Console.WriteLine($"\n=== Результат проверки ===");
            Console.WriteLine($"Логин: {login}");
            Console.WriteLine($"Пароль: {maskedPwd}");
            Console.WriteLine($"Подтверждение: {maskedConfirm}");

            if (success)
            {
                Console.WriteLine("Результат: True - Регистрация успешна!");
                Logger.LogSuccess(login, maskedPwd, maskedConfirm);
            }
            else
            {
                Console.WriteLine($"Результат: False");
                Console.WriteLine($"Ошибка: {message}");
                Logger.LogFailure(login, maskedPwd, maskedConfirm, message);
            }

            
            Console.Write("\nХотите проверить другие данные? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                ManualInput();
            }
        }

        
        static void RunTests()
        {
            Console.WriteLine("\n=== РЕЖИМ АВТОМАТИЧЕСКИХ ТЕСТОВ ===");

            var testCases = new List<(string login, string password, string confirm)>
        {
            // Успешные случаи
            ("valid_user", "Пароль1!", "Пароль1!"),
            ("user_123", "МойПароль2@", "МойПароль2@"),
            ("+7-999-123-4567", "Тест123$", "Тест123$"),
            ("test@mail.ru", "АБВгдеж3#", "АБВгдеж3#"),
    
            // Ошибки логина
            ("", "pass", "pass"),                       // пустой
            ("abc", "pass", "pass"),                    // короткий строковый
            ("user%name", "pass", "pass"),              // запрещённый символ
            ("+7-12-345-6789", "pass", "pass"),         // плохой телефон
            ("bad@email", "pass", "pass"),              // плохой email
            ("admin", "pass", "pass"),                  // запрещённый логин
    
            // Ошибки пароля
            ("newUser", "", ""),                        // пустой
            ("newUser", "12345", "12345"),              // короткий
            ("newUser", "Password1", "Password1"),      // нет кириллицы
            ("newUser", "пароль", "пароль"),            // нет цифры и спецсимвола
            ("newUser", "Пароль1!", "Пароль2!"),          // не совпадает подтверждение
            ("newUser", "пароль1!", "пароль1!"),        // нет заглавной
            ("newUser", "ПАРОЛЬ1!", "ПАРОЛЬ1!"),        // нет строчной
            ("newUser", "Пароль!@", "Пароль!@"),        // нет цифры
            ("newUser", "Пароль123", "Пароль123"),      // нет спецсимвола
        };

            int passedTests = 0;
            int failedTests = 0;

            foreach (var (login, password, confirm) in testCases)
            {
                Console.WriteLine($"\n=== Проверка: логин='{login}' пароль='{password}' подтверждение='{confirm}' ===");

                var (success, message) = RegistrationValidator.Validate(login, password, confirm);
                string maskedPwd = PasswordMasker.Mask(password);
                string maskedConfirm = PasswordMasker.Mask(confirm);

                if (success)
                {
                    Console.WriteLine("Результат: True");
                    Logger.LogSuccess(login, maskedPwd, maskedConfirm);
                    passedTests++;
                }
                else
                {
                    Console.WriteLine($"Результат: False, ошибка: {message}");
                    Logger.LogFailure(login, maskedPwd, maskedConfirm, message);
                    failedTests++;
                }
            }

            Console.WriteLine($"\n=== ИТОГИ ТЕСТИРОВАНИЯ ===");
            Console.WriteLine($"Всего тестов: {testCases.Count}");
            Console.WriteLine($"Успешных: {passedTests}");
            Console.WriteLine($"Проваленных: {failedTests}");
        }
    }
}