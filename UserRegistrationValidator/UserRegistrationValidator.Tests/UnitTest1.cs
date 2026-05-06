using UserRegistrationValidator;
using NUnit.Framework;

namespace UserRegistrationValidator.Tests
{
    [TestFixture]
    public class LoginValidationTests
    {
        [Test]
        public void EmptyLogin_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Логин не может быть пустым.", result.Message);
        }

        [Test]
        public void TooShortStringLogin_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("abc", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Логин должен содержать минимум 5 символов.", result.Message);
        }

        [Test]
        public void InvalidCharsInStringLogin_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user$name", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Строковый логин может содержать только латинские буквы, цифры и знак подчёркивания.", result.Message);
        }

        [Test]
        public void InvalidPhoneFormat_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("+7-12-345-6789", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Неверный формат телефона. Ожидается +X-XXX-XXX-XXXX.", result.Message);
        }

        [Test]
        public void InvalidEmailFormat_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("bad@email", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Строковый логин может содержать только латинские буквы, цифры и знак подчёркивания.", result.Message);
        }

        [Test]
        public void ForbiddenLogin_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("admin", "Пароль1!", "Пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Данный логин запрещён к использованию.", result.Message);
        }

        [Test]
        public void ValidStringLogin_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("valid_user", "Пароль1!", "Пароль1!");
            Assert.IsTrue(result.Success);
        }

        [Test]
        public void ValidPhoneLogin_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("+7-999-123-4567", "Пароль1!", "Пароль1!");
            Assert.IsTrue(result.Success);
        }

        [Test]
        public void ValidEmailLogin_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("test@mail.ru", "Пароль1!", "Пароль1!");
            Assert.IsTrue(result.Success);
        }
    }

    [TestFixture]
    public class PasswordValidationTests
    {
        [Test]
        public void EmptyPassword_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "", "something");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль не может быть пустым.", result.Message);
        }

        [Test]
        public void TooShortPassword_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Корот1", "Корот1");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль должен содержать минимум 7 символов.", result.Message);
        }

        [Test]
        public void NoCyrillicUppercase_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "пароль1!", "пароль1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль должен содержать хотя бы одну заглавную кириллическую букву.", result.Message);
        }

        [Test]
        public void NoCyrillicLowercase_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "ПАРОЛЬ1!", "ПАРОЛЬ1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль должен содержать хотя бы одну строчную кириллическую букву.", result.Message);
        }

        [Test]
        public void NoDigit_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль!", "Пароль!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль должен содержать хотя бы одну цифру.", result.Message);
        }

        [Test]
        public void NoSpecialChar_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль123", "Пароль123");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль должен содержать хотя бы один спецсимвол.", result.Message);
        }

        [Test]
        public void ContainsLatinLetter_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль1a!", "Пароль1a!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль может содержать только кириллические буквы, цифры и спецсимволы (!@#$%^&*()_+-=[]{};':\"\\|,.<>/?).", result.Message);
        }

        [Test]
        public void ContainsSpace_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль 1!", "Пароль 1!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль может содержать только кириллические буквы, цифры и спецсимволы (!@#$%^&*()_+-=[]{};':\"\\|,.<>/?).", result.Message);
        }

        [Test]
        public void PasswordConfirmMismatch_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль1!", "Пароль2!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Пароль и подтверждение не совпадают.", result.Message);
        }

        [Test]
        public void ValidPassword_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("user123", "Пароль1!", "Пароль1!");
            Assert.IsTrue(result.Success);
        }
    }

    [TestFixture]
    public class PasswordMaskerTests
    {
        [Test]
        public void Mask_NullInput_ReturnsNullPlaceholder()
        {
            string result = PasswordMasker.Mask(null);
            Assert.AreEqual("****NULL****", result);
        }

        [Test]
        public void Mask_EmptyString_ReturnsMaskedHash()
        {
            string result = PasswordMasker.Mask("");
            // Хэш от пустой строки всегда одинаков: e3b0c442... но берутся первые 4 байта -> "****e3b0****"
            Assert.AreEqual("****E3B0C442****", result);
        }

        [Test]
        public void Mask_DifferentPasswords_ProduceDifferentHashes()
        {
            string mask1 = PasswordMasker.Mask("Пароль1!");
            string mask2 = PasswordMasker.Mask("Пароль2@");
            Assert.AreNotEqual(mask1, mask2);
        }

        [Test]
        public void Mask_SamePassword_ProducesSameMask()
        {
            string mask1 = PasswordMasker.Mask("Тест123#");
            string mask2 = PasswordMasker.Mask("Тест123#");
            Assert.AreEqual(mask1, mask2);
        }

        [Test]
        public void Mask_Length_AlwaysStartsAndEndsWithFourStars()
        {
            string mask = PasswordMasker.Mask("secret");
            Assert.IsTrue(mask.StartsWith("****") && mask.EndsWith("****"));
            Assert.AreEqual(4 + 8 + 4, mask.Length); // **** + 8 hex + ****
        }
    }

    [TestFixture]
    public class IntegrationTests
    {
        [Test]
        public void ValidPhoneLoginAndValidPassword_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("+7-123-456-7890", "Ёлка2024%", "Ёлка2024%");
            Assert.IsTrue(result.Success);
        }

        [Test]
        public void ValidEmailLoginAndValidPassword_ReturnsTrue()
        {
            var result = RegistrationValidator.Validate("user.name@example.com", "Корова55$", "Корова55$");
            Assert.IsTrue(result.Success);
        }

        [Test]
        public void ForbiddenLoginEvenWithStrongPassword_ReturnsFalse()
        {
            var result = RegistrationValidator.Validate("root", "КорректныйПароль7!", "КорректныйПароль7!");
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Данный логин запрещён к использованию.", result.Message);
        }
    }
}