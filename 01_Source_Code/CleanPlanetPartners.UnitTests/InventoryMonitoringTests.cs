using CleanPlanetPartners;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;

namespace CleanPlanetPartners.UnitTests
{
    [TestClass]
    public class InventoryMonitoringTests
    {
        private DatabaseHelper _dbHelper;

        [TestInitialize]
        public void TestInitialize()
        {
            _dbHelper = new DatabaseHelper();
        }

        [TestMethod]
        [TestCategory("TCP-005")]
        [Priority(2)]
        public void TCP005_InventoryMonitoring_Negative_LowStockAlerts_Works()
        {
            try
            {
                // Act - получаем материалы с низким запасом
                DataTable lowStockMaterials = _dbHelper.GetLowStockMaterials();

                // Assert - проверяем что метод работает
                Assert.IsNotNull(lowStockMaterials, "❌ Метод не должен возвращать null");
                Assert.IsInstanceOfType(lowStockMaterials, typeof(DataTable), "❌ Должен возвращаться DataTable");

                // Проверяем структуру результата
                if (lowStockMaterials.Rows.Count > 0)
                {
                    foreach (DataRow row in lowStockMaterials.Rows)
                    {
                        Assert.IsTrue(row.Table.Columns.Contains("Материал"), "❌ Должна быть колонка 'Материал'");
                        Assert.IsTrue(row.Table.Columns.Contains("Текущий запас"), "❌ Должна быть колонка 'Текущий запас'");
                        Assert.IsTrue(row.Table.Columns.Contains("Мин. запас"), "❌ Должна быть колонка 'Мин. запас'");
                        break; // Проверили структуру - достаточно
                    }

                    // Ищем наш тестовый материал с ID=999
                    bool testMaterialFound = false;
                    foreach (DataRow row in lowStockMaterials.Rows)
                    {
                        string materialName = row["Материал"]?.ToString() ?? "";
                        if (materialName.Contains("Тестовое моющее средство"))
                        {
                            testMaterialFound = true;
                            int currentStock = Convert.ToInt32(row["Текущий запас"]);
                            int minStock = Convert.ToInt32(row["Мин. запас"]);

                            Assert.IsTrue(currentStock <= minStock,
                                $"❌ Текущий запас ({currentStock}) должен быть ≤ минимального ({minStock})");
                            break;
                        }
                    }

                    if (testMaterialFound)
                    {
                        Console.WriteLine("✅ Тестовый материал найден в списке низкого запаса");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Тестовый материал не найден в списке низкого запаса");
                    }
                }

                Console.WriteLine($"✅ Найдено материалов с низким запасом: {lowStockMaterials.Rows.Count}");
            }
            catch (System.Exception ex)
            {
                Assert.Fail($"❌ Метод GetLowStockMaterials вызвал исключение: {ex.Message}");
            }
        }

        [TestMethod]
        [TestCategory("TCP-005")]
        [Priority(2)]
        public void TCP005_InventoryMonitoring_MethodExists_Works()
        {
            // Простая проверка что метод существует и не падает
            try
            {
                DataTable result = _dbHelper.GetLowStockMaterials();
                Assert.IsNotNull(result, "❌ Метод должен возвращать DataTable (не null)");
                Console.WriteLine($"✅ Метод работает, возвращено строк: {result.Rows.Count}");
            }
            catch (System.Exception ex)
            {
                Assert.Fail($"❌ Метод GetLowStockMaterials не работает: {ex.Message}");
            }
        }
    }
}