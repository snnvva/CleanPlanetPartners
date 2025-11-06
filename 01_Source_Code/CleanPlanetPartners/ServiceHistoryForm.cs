using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace CleanPlanetPartners
{
    public partial class ServiceHistoryForm : Form
    {
        private DatabaseHelper dbHelper;
        private int partnerId;
        private string partnerName;

        public ServiceHistoryForm(int partnerId, string partnerName)
        {
            this.partnerId = partnerId;
            this.partnerName = partnerName;
            dbHelper = new DatabaseHelper();

            InitializeComponent();

            try
            {
                if (File.Exists("clean_planet.ico"))
                {
                    this.Icon = new Icon("clean_planet.ico");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось загрузить иконку: " + ex.Message);
            }

            ApplyStyle();
            LoadServiceHistory();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;

            // Стилизация кнопок
            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = Color.FromArgb(0, 206, 209);
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.Font = new Font("Microsoft Sans Serif", 9F);
                    button.Cursor = Cursors.Hand;
                }
            }

            // Стилизация DataGridView
            if (this.dataGridViewHistory != null)
            {
                this.dataGridViewHistory.EnableHeadersVisualStyles = false;
                this.dataGridViewHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 206, 209);
                this.dataGridViewHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                this.dataGridViewHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
                this.dataGridViewHistory.RowHeadersVisible = false;
                this.dataGridViewHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 255);
            }
        }


        private void LoadServiceHistory()
        {
            try
            {
                DataTable history = dbHelper.GetPartnerServiceHistory(partnerId);
                dataGridViewHistory.DataSource = history;

                // Настройка столбцов
                if (dataGridViewHistory.Columns.Count > 0)
                {
                    // Скрываем технические колонки
                    string[] hiddenColumns = { "history_id", "partner_id", "service_id" };
                    foreach (string colName in hiddenColumns)
                    {
                        if (dataGridViewHistory.Columns.Contains(colName))
                            dataGridViewHistory.Columns[colName].Visible = false;
                    }

                    // Форматирование числовых колонок
                    if (dataGridViewHistory.Columns.Contains("Цена за единицу"))
                    {
                        dataGridViewHistory.Columns["Цена за единицу"].DefaultCellStyle.Format = "N2";
                        dataGridViewHistory.Columns["Цена за единицу"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dataGridViewHistory.Columns.Contains("Общая сумма"))
                    {
                        dataGridViewHistory.Columns["Общая сумма"].DefaultCellStyle.Format = "N2";
                        dataGridViewHistory.Columns["Общая сумма"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dataGridViewHistory.Columns.Contains("Количество"))
                    {
                        dataGridViewHistory.Columns["Количество"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                // Подсчет статистики
                CalculateStatistics(history);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateStatistics(DataTable history)
        {
            decimal totalAmount = 0;
            int totalServices = 0;
            int totalOrders = 0;

            foreach (DataRow row in history.Rows)
            {
                // Подсчет общей суммы
                if (row["Общая сумма"] != DBNull.Value)
                {
                    totalAmount += Convert.ToDecimal(row["Общая сумма"]);
                }

                // Подсчет количества услуг
                if (row["Количество"] != DBNull.Value)
                {
                    totalServices += Convert.ToInt32(row["Количество"]);
                }
            }

            // Получение количества заказов из базы данных
            try
            {
                totalOrders = dbHelper.GetPartnerOrderCount(partnerId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения количества заказов: {ex.Message}");
                totalOrders = 0;
            }

            // Обновление меток статистики
            lblTotalServices.Text = $"Всего услуг: {totalServices}";
            lblTotalAmount.Text = $"Общая сумма: {totalAmount.ToString("C", new CultureInfo("ru-RU"))}";
            lblTotalOrders.Text = $"Всего заказов: {totalOrders}";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.Title = "Экспорт истории услуг";
                saveFileDialog.FileName = $"История_услуг_{partnerName}_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter file = new StreamWriter(saveFileDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Заголовки
                        file.WriteLine("Услуга;Дата услуги;Количество;Цена за единицу;Общая сумма;Статус;Примечания");

                        // Данные
                        foreach (DataGridViewRow row in dataGridViewHistory.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                string service = SafeGetCellValue(row, "Услуга");
                                string date = SafeGetCellValue(row, "Дата услуги");
                                string quantity = SafeGetCellValue(row, "Количество");
                                string price = SafeGetCellValue(row, "Цена за единицу");
                                string amount = SafeGetCellValue(row, "Общая сумма");
                                string status = SafeGetCellValue(row, "Статус");
                                string notes = SafeGetCellValue(row, "Примечания");

                                file.WriteLine($"{service};{date};{quantity};{price};{amount};{status};{notes}");
                            }
                        }
                    }

                    MessageBox.Show("Данные успешно экспортированы", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SafeGetCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName]?.Value != null)
            {
                return row.Cells[columnName].Value.ToString();
            }
            return string.Empty;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}