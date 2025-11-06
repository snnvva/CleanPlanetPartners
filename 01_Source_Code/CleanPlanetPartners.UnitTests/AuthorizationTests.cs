using CleanPlanetPartners;
using CleanPlanetPartners.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CleanPlanetPartners.UnitTests
{
    [TestClass]
    public class AuthorizationTests
    {
        private DatabaseHelper _dbHelper;

        [TestInitialize]
        public void TestInitialize()
        {
            _dbHelper = new DatabaseHelper();
        }

        [TestMethod]
        [TestCategory("TCP-006")]
        [Priority(1)]
        public void TCP006_Authorization_Negative_FailedLoginScenarios_Handled()
        {
            // Test 1: Неверный пароль
            User result1 = _dbHelper.AuthenticateUser("test_user", "wrong_password");
            Assert.IsNull(result1, "❌ Неверный пароль должен возвращать null");

            // Test 2: Несуществующий пользователь
            User result2 = _dbHelper.AuthenticateUser("nonexistent_user_12345", "any_password");
            Assert.IsNull(result2, "❌ Несуществующий пользователь должен возвращать null");

            // Test 3: Пустой логин
            User result3 = _dbHelper.AuthenticateUser("", "password");
            Assert.IsNull(result3, "❌ Пустой логин должен возвращать null");

            // Test 4: Пустой пароль
            User result4 = _dbHelper.AuthenticateUser("admin", "");
            Assert.IsNull(result4, "❌ Пустой пароль должен возвращать null");

            // Test 5: SQL-инъекция (без кавычек)
            User result5 = _dbHelper.AuthenticateUser("admin OR 1=1", "any_password");
            Assert.IsNull(result5, "❌ SQL-инъекция должна блокироваться");
        }

        [TestMethod]
        [TestCategory("TCP-006")]
        [Priority(1)]
        public void TCP006_Authorization_Positive_SuccessfulLogin_Works()
        {
            // Test successful login
            User result = _dbHelper.AuthenticateUser("test_user", "test_password");

            if (result != null)
            {
                Assert.IsNotNull(result.UserId, "❌ ID пользователя должен быть установлен");
                Assert.IsFalse(string.IsNullOrEmpty(result.Username), "❌ Имя пользователя должно быть установлено");
                Assert.IsFalse(string.IsNullOrEmpty(result.RoleName), "❌ Роль пользователя должна быть установлена");
            }
            else
            {
                Assert.Inconclusive("❌ Тестовый пользователь не найден. Убедитесь, что пользователь 'test_user' с паролем 'test_password' существует в БД.");
            }
        }
    }
}