using Microsoft.VisualStudio.TestTools.UnitTesting;
using CleanPlanetPartners;
using CleanPlanetPartners.Models;

namespace CleanPlanetPartners.UnitTests
{
    [TestClass]
    public class RoleBasedAccessTests
    {
        [TestInitialize]
        public void TestInitialize()
        {
            // Сбрасываем текущего пользователя перед каждым тестом
            CurrentUser.User = null;
        }

        [TestMethod]
        [TestCategory("TCP-004")]
        [Priority(1)]
        public void TCP004_RoleBasedAccess_Negative_PartnerRestrictions_Enforced()
        {
            // Arrange - создаем пользователя-партнера
            var partnerUser = new User
            {
                UserId = 100,
                Username = "test_partner",
                FullName = "Тестовый Партнер",
                RoleName = "Партнер",
                RoleId = 3,
                PartnerId = 999
            };

            CurrentUser.User = partnerUser;

            // Act & Assert - проверяем ограничения
            Assert.IsFalse(CurrentUser.CanEditPartners,
                "❌ Партнер не должен иметь доступ к редактированию партнеров");
            Assert.IsFalse(CurrentUser.CanEditSupplies,
                "❌ Партнер не должен иметь доступ к управлению поставками");
            Assert.IsFalse(CurrentUser.CanEditMaterials,
                "❌ Партнер не должен иметь доступ к материалам");
            Assert.IsTrue(CurrentUser.CanViewOnly,
                "❌ Партнер должен иметь режим 'только просмотр'");
            Assert.IsTrue(CurrentUser.IsPartner,
                "❌ Пользователь должен определяться как партнер");
        }

        [TestMethod]
        [TestCategory("TCP-004")]
        [Priority(1)]
        public void TCP004_RoleBasedAccess_AdminPrivileges_Correct()
        {
            // Arrange - создаем администратора
            var adminUser = new User
            {
                UserId = 1,
                Username = "admin",
                FullName = "Администратор",
                RoleName = "Администратор",
                RoleId = 1,
                PartnerId = null
            };

            CurrentUser.User = adminUser;

            // Assert - проверяем права администратора
            Assert.IsTrue(CurrentUser.CanEditPartners, "❌ Админ должен редактировать партнеров");
            Assert.IsTrue(CurrentUser.CanEditSupplies, "❌ Админ должен управлять поставками");
            Assert.IsTrue(CurrentUser.CanEditMaterials, "❌ Админ должен редактировать материалы");
            Assert.IsTrue(CurrentUser.IsAdmin, "❌ Пользователь должен определяться как админ");
            Assert.IsFalse(CurrentUser.CanViewOnly, "❌ Админ не должен быть в режиме просмотра");
        }
    }
}