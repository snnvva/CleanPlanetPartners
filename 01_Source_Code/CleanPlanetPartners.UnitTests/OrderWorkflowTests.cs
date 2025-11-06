using CleanPlanetPartners;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;

namespace CleanPlanetPartners.UnitTests
{
    [TestClass]
    public class OrderWorkflowTests
    {
        private DatabaseHelper _dbHelper;

        [TestInitialize]
        public void TestInitialize()
        {
            _dbHelper = new DatabaseHelper();
        }

        [TestMethod]
        [TestCategory("TCP-001")]
        [Priority(1)]
        public void TCP001_FullOrderLifecycle_CompleteWorkflow_Success()
        {
            int testPartnerId = 999;
            int orderId = 0;

            try
            {
                // Arrange
                decimal initialTotalAmount = 0;
                string initialStatus = "created";

                // Act 1 - создание заказа
                bool orderCreated = _dbHelper.CreateOrder(testPartnerId, initialTotalAmount, initialStatus);
                Assert.IsTrue(orderCreated, "❌ Заказ должен создаваться успешно");

                // Получаем ID созданного заказа
                string getOrderIdQuery = "SELECT MAX(order_id) FROM orders WHERE partner_id = 999";
                orderId = Convert.ToInt32(_dbHelper.ExecuteScalar(getOrderIdQuery));
                Assert.IsTrue(orderId > 0, "❌ ID заказа должен быть больше 0");

                // Act 2 - добавление услуг
                bool service1Added = _dbHelper.AddServiceToOrder2(orderId, 997, 2, 1500.50m);
                bool service2Added = _dbHelper.AddServiceToOrder2(orderId, 998, 1, 3000.00m);

                Assert.IsTrue(service1Added, "❌ Услуга 1 должна добавляться успешно");
                Assert.IsTrue(service2Added, "❌ Услуга 2 должна добавляться успешно");

                // Act 3 - проверка расчета суммы
                _dbHelper.UpdateOrderTotalAmount(orderId);
                string getTotalQuery = $"SELECT total_amount FROM orders WHERE order_id = {orderId}";
                decimal totalAmount = Convert.ToDecimal(_dbHelper.ExecuteScalar(getTotalQuery));

                Assert.IsTrue(totalAmount > 0, "❌ Общая сумма должна быть больше 0");
                Assert.AreEqual(6001.00m, totalAmount, 0.01m, "❌ Сумма должна рассчитываться корректно");

                // Act 4 - изменение статуса
                bool statusUpdated = _dbHelper.UpdateOrderStatus(orderId, "completed");
                Assert.IsTrue(statusUpdated, "❌ Статус должен изменяться успешно");

                // Проверка истории услуг
                DataTable serviceHistory = _dbHelper.GetPartnerServiceHistory(testPartnerId);
                Assert.IsTrue(serviceHistory.Rows.Count >= 2, "❌ Услуги должны попадать в историю");
            }
            finally
            {
                // Cleanup
                if (orderId > 0)
                {
                    string cleanupQuery = $@"
                        DELETE FROM partner_service_history WHERE order_id = {orderId};
                        DELETE FROM order_services WHERE order_id = {orderId};
                        DELETE FROM orders WHERE order_id = {orderId}";
                    _dbHelper.ExecuteNonQuery(cleanupQuery);
                }
            }
        }
    }
}