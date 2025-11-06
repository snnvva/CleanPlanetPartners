using System;
using System.Collections.Generic;

namespace CleanPlanetPartners
{
    public static class MaterialCalculator
    {
        // Коэффициенты для типов услуг
        private static readonly Dictionary<string, double> ServiceTypeCoefficients = new Dictionary<string, double>
        {
            {"laundry", 1.2},      // Стирка
            {"dry_cleaning", 1.5}, // Химчистка  
            {"repair", 0.8}        // Ремонт
        };

        // Процент перерасхода для типов материалов
        private static readonly Dictionary<string, double> MaterialWastePercentages = new Dictionary<string, double>
        {
            {"detergent", 0.10},   // Моющее средство - 10%
            {"solvent", 0.15},     // Растворитель - 15%
            {"bleach", 0.20},      // Отбеливатель - 20%
            {"packaging", 0.05},   // Упаковка - 5%
            {"tags", 0.02}         // Ярлыки - 2%
        };

        /// <summary>
        /// Расчет количества материала для услуг
        /// </summary>
        /// <param name="serviceTypeId">Идентификатор типа услуги (1-стирка, 2-химчистка, 3-ремонт)</param>
        /// <param name="materialTypeId">Идентификатор типа материала (1-5)</param>
        /// <param name="serviceCount">Количество выполняемых услуг - целые числа</param>
        /// <param name="serviceParameters">Параметры услуги (вес изделия, площадь загрязнения) - вещественные, положительные числа</param>
        /// <returns>Целое число - количество необходимого материала с учетом возможного перерасхода или -1 при ошибке</returns>
        public static int CalculateMaterialRequired(int serviceTypeId, int materialTypeId,
            int serviceCount, double[] serviceParameters)
        {
            try
            {
                // Проверка входных параметров
                if (serviceTypeId <= 0 || materialTypeId <= 0 || serviceCount <= 0)
                    return -1;

                if (serviceParameters == null || serviceParameters.Length == 0)
                    return -1;

                // Проверка что все параметры положительные
                foreach (var param in serviceParameters)
                {
                    if (param <= 0)
                        return -1;
                }

                // Преобразование ID в строковые ключи
                string serviceTypeKey = ConvertServiceTypeIdToKey(serviceTypeId);
                string materialTypeKey = ConvertMaterialTypeIdToKey(materialTypeId);

                // Проверка существования коэффициентов
                if (!ServiceTypeCoefficients.ContainsKey(serviceTypeKey) ||
                    !MaterialWastePercentages.ContainsKey(materialTypeKey))
                    return -1;

                // Расчет базового количества материала на одну услугу
                double baseMaterialPerService = 1.0;
                foreach (var param in serviceParameters)
                {
                    baseMaterialPerService *= param;
                }

                // Умножение на коэффициент типа услуги
                double serviceTypeCoefficient = ServiceTypeCoefficients[serviceTypeKey];
                baseMaterialPerService *= serviceTypeCoefficient;

                // Расчет общего количества без перерасхода
                double totalMaterialWithoutWaste = baseMaterialPerService * serviceCount;

                // Учет перерасхода материала
                double wastePercentage = MaterialWastePercentages[materialTypeKey];
                double totalMaterialWithWaste = totalMaterialWithoutWaste * (1 + wastePercentage);

                // Округление до целого в большую сторону
                int result = (int)Math.Ceiling(totalMaterialWithWaste);

                return result;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        // Вспомогательные методы преобразования
        private static string ConvertServiceTypeIdToKey(int serviceTypeId)
        {
            switch (serviceTypeId)
            {
                case 1: return "laundry";
                case 2: return "dry_cleaning";
                case 3: return "repair";
                default: return "unknown";
            }
        }

        private static string ConvertMaterialTypeIdToKey(int materialTypeId)
        {
            switch (materialTypeId)
            {
                case 1: return "detergent";
                case 2: return "solvent";
                case 3: return "bleach";
                case 4: return "packaging";
                case 5: return "tags";
                default: return "unknown";
            }
        }

        // Перегруженный метод для удобства
        public static int CalculateMaterialRequired(int serviceTypeId, int materialTypeId,
            int serviceCount, double weight, double area)
        {
            return CalculateMaterialRequired(serviceTypeId, materialTypeId, serviceCount,
                new double[] { weight, area });
        }

        // Метод для тестирования расчета
        public static string TestCalculation()
        {
            // Тестовый расчет
            int result1 = CalculateMaterialRequired(1, 1, 10, new double[] { 2.5, 0.5 });
            int result2 = CalculateMaterialRequired(2, 2, 5, new double[] { 1.0, 0.3 });

            return $"Тест расчета: Стирка 10 услуг - {result1} ед., Химчистка 5 услуг - {result2} ед.";
        }
    }
}