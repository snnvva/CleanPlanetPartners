using MySqlX.XDevAPI.Relational;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CleanPlanetPartners
{
    public partial class MaterialCalculationForm : Form
    {
        public MaterialCalculationForm()
        {
            InitializeComponent();
            try
            {
                if (System.IO.File.Exists("clean_planet.ico"))
                {
                    this.Icon = new System.Drawing.Icon("clean_planet.ico");
                }
            }
            catch (Exception ex)
            {
                // Игнорируем ошибку загрузки иконки
                Console.WriteLine("Не удалось загрузить иконку: " + ex.Message);
            }
            ApplyStyle();
            InitializeComboBoxes();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;

            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = Color.FromArgb(0, 206, 209);
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                }
                else if (control is Panel panel)
                {
                    panel.BackColor = Color.FromArgb(224, 255, 255);
                }
                else if (control is GroupBox groupBox)
                {
                    groupBox.BackColor = Color.Transparent;
                }
            }
        }

        private void InitializeComboBoxes()
        {
            // Типы услуг
            cmbServiceType.Items.Add("1 - Стирка");
            cmbServiceType.Items.Add("2 - Химчистка");
            cmbServiceType.Items.Add("3 - Ремонт");

            // Типы материалов
            cmbMaterialType.Items.Add("1 - Моющее средство");
            cmbMaterialType.Items.Add("2 - Растворитель");
            cmbMaterialType.Items.Add("3 - Отбеливатель");
            cmbMaterialType.Items.Add("4 - Упаковка");
            cmbMaterialType.Items.Add("5 - Ярлыки");

            cmbServiceType.SelectedIndex = 0;
            cmbMaterialType.SelectedIndex = 0;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbServiceType.SelectedItem == null || cmbMaterialType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип услуги и материала", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Получаем ID из выбранного текста
                int serviceTypeId = cmbServiceType.SelectedIndex + 1;
                int materialTypeId = cmbMaterialType.SelectedIndex + 1;
                int serviceCount = (int)numServiceCount.Value;
                double weight = (double)numWeight.Value;
                double area = (double)numArea.Value;

                // Выполняем расчет
                int materialRequired = MaterialCalculator.CalculateMaterialRequired(
                    serviceTypeId, materialTypeId, serviceCount, weight, area);

                if (materialRequired == -1)
                {
                    lblResult.Text = "Ошибка в расчетах. Проверьте входные данные.";
                    lblResult.ForeColor = Color.Red;
                    txtCalculationDetails.Text = "Неверные параметры расчета. Убедитесь, что все значения корректны.";
                }
                else
                {
                    lblResult.Text = $"Требуется материала: {materialRequired} единиц";
                    lblResult.ForeColor = Color.Green;

                    // Детали расчета
                    string details = GenerateCalculationDetails(serviceTypeId, materialTypeId, serviceCount, weight, area, materialRequired);
                    txtCalculationDetails.Text = details;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateCalculationDetails(int serviceTypeId, int materialTypeId, int serviceCount, double weight, double area, int result)
        {
            string serviceType = GetServiceTypeName(serviceTypeId);
            string materialType = GetMaterialTypeName(materialTypeId);

            return $@"ДЕТАЛИ РАСЧЕТА:
Тип услуги: {serviceType} (ID: {serviceTypeId})
Тип материала: {materialType} (ID: {materialTypeId})
Количество услуг: {serviceCount}
Вес изделия: {weight} кг
Площадь загрязнения: {area} м²

РАСЧЕТ:
Базовое количество на услугу: {weight} * {area} = {weight * area}
Коэффициент типа услуги: {GetServiceCoefficient(serviceTypeId)}
Количество без перерасхода: {weight * area} * {GetServiceCoefficient(serviceTypeId)} * {serviceCount} = {(weight * area * GetServiceCoefficient(serviceTypeId) * serviceCount):F2}
Процент перерасхода: {GetWastePercentage(materialTypeId) * 100}%
Итоговое количество: {result} единиц";
        }

        private string GetServiceTypeName(int serviceTypeId)
        {
            switch (serviceTypeId)
            {
                case 1: return "Стирка";
                case 2: return "Химчистка";
                case 3: return "Ремонт";
                default: return "Неизвестно";
            }
        }

        private string GetMaterialTypeName(int materialTypeId)
        {
            switch (materialTypeId)
            {
                case 1: return "Моющее средство";
                case 2: return "Растворитель";
                case 3: return "Отбеливатель";
                case 4: return "Упаковка";
                case 5: return "Ярлыки";
                default: return "Неизвестно";
            }
        }

        private double GetServiceCoefficient(int serviceTypeId)
        {
            switch (serviceTypeId)
            {
                case 1: return 1.2; // Стирка
                case 2: return 1.5; // Химчистка
                case 3: return 0.8; // Ремонт
                default: return 1.0;
            }
        }

        private double GetWastePercentage(int materialTypeId)
        {
            switch (materialTypeId)
            {
                case 1: return 0.10; // Моющее средство
                case 2: return 0.15; // Растворитель
                case 3: return 0.20; // Отбеливатель
                case 4: return 0.05; // Упаковка
                case 5: return 0.02; // Ярлыки
                default: return 0.0;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            numServiceCount.Value = 1;
            numWeight.Value = 1.0m;
            numArea.Value = 1.0m;
            lblResult.Text = "Результат расчета";
            lblResult.ForeColor = Color.Black;
            txtCalculationDetails.Clear();
        }
    }
}