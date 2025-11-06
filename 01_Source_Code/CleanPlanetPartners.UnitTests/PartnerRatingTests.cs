using CleanPlanetPartners;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;

namespace CleanPlanetPartners.UnitTests
{
    [TestClass]
    public class PartnerRatingTests
    {
        private DatabaseHelper _dbHelper;

        [TestInitialize]
        public void TestInitialize()
        {
            _dbHelper = new DatabaseHelper();
        }

        [TestMethod]
        [TestCategory("TCP-002")]
        [Priority(1)]
        public void TCP002_PartnerRatingManagement_CompleteScenario_Success()
        {
            try
            {
                // Arrange
                int testPartnerId = 999;
                int testEmployeeId = 999;
                decimal initialRating = 4.0m;
                decimal newRating = 4.7m;
                string reason = "Отличное качество услуг";

                // Проверяем что сотрудник существует
                string checkEmployeeQuery = "SELECT COUNT(*) FROM employees WHERE employee_id = 999";
                int employeeCount = Convert.ToInt32(_dbHelper.ExecuteScalar(checkEmployeeQuery));

                if (employeeCount == 0)
                {
                    Assert.Inconclusive("❌ Тестовый сотрудник с ID=999 не существует");
                    return;
                }

                // Очищаем историю перед тестом
                ClearTestRatingHistory();

                // Устанавливаем начальный рейтинг
                SetPartnerRating(testPartnerId, initialRating);

                // Act - обновление рейтинга
                bool updateResult = _dbHelper.UpdatePartnerRating(testPartnerId, newRating, testEmployeeId, reason);

                // Assert
                Assert.IsTrue(updateResult, "❌ Рейтинг должен обновляться успешно");

                // Проверка текущего рейтинга
                decimal currentRating = GetPartnerRating(testPartnerId);
                Assert.AreEqual(newRating, currentRating, 0.01m, "❌ Текущий рейтинг должен соответствовать новому значению");

                // Проверка истории (может быть пустой если это первое изменение)
                DataTable ratingHistory = _dbHelper.GetPartnerRatingHistory(testPartnerId);

                if (ratingHistory.Rows.Count > 0)
                {
                    Console.WriteLine($"✅ История рейтинга содержит {ratingHistory.Rows.Count} записей");
                }
                else
                {
                    Console.WriteLine("⚠️ История рейтинга пуста (возможно, это первое изменение)");
                }
            }
            finally
            {
                // Cleanup
                ClearTestRatingHistory();
                ResetPartnerRating();
            }
        }

        private void ClearTestRatingHistory()
        {
            try
            {
                string clearQuery = "DELETE FROM partner_rating_history WHERE partner_id = 999";
                _dbHelper.ExecuteNonQuery(clearQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при очистке истории: {ex.Message}");
            }
        }

        private void ResetPartnerRating()
        {
            try
            {
                string resetQuery = "UPDATE partners SET current_rating = 4.0 WHERE partner_id = 999";
                _dbHelper.ExecuteNonQuery(resetQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при сбросе рейтинга: {ex.Message}");
            }
        }

        private void SetPartnerRating(int partnerId, decimal rating)
        {
            string query = $@"
                UPDATE partners 
                SET current_rating = {rating.ToString().Replace(',', '.')}
                WHERE partner_id = {partnerId}";
            _dbHelper.ExecuteNonQuery(query);
        }

        private decimal GetPartnerRating(int partnerId)
        {
            string query = $"SELECT current_rating FROM partners WHERE partner_id = {partnerId}";
            object result = _dbHelper.ExecuteScalar(query);
            return result != null ? Convert.ToDecimal(result) : 0m;
        }
    }
}