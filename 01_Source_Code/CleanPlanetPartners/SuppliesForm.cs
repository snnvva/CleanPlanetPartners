using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class SuppliesForm : Form
    {
        private DatabaseHelper dbHelper;

        public SuppliesForm()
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
                Console.WriteLine("Не удалось загрузить иконку: " + ex.Message);
            }

            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadSupplies();
            InitializeFilters();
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
            }

            // Стилизация DataGridView
            if (dataGridViewSupplies != null)
            {
                dataGridViewSupplies.EnableHeadersVisualStyles = false;
                dataGridViewSupplies.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 206, 209);
                dataGridViewSupplies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridViewSupplies.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
                dataGridViewSupplies.RowHeadersVisible = false;
                dataGridViewSupplies.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 255);
            }
        }

        private void InitializeFilters()
        {
            // Устанавливаем даты по умолчанию (последние 30 дней)
            dtpStartDate.Value = DateTime.Now.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;

            
        }

        private void LoadSupplies()
        {
            try
            {
                string query = @"
                SELECT 
                    sd.delivery_id as 'ID',
                    s.name as 'Поставщик',
                    m.name as 'Материал',
                    e.full_name as 'Ответственный',
                    sd.delivery_date as 'Дата поставки',
                    sd.quantity as 'Количество',
                    sd.unit_price as 'Цена за единицу',
                    sd.total_amount as 'Общая сумма',
                    sd.status as 'Статус',
                    sd.invoice_number as 'Номер счета',
                    sd.notes as 'Примечания',
                    sd.created_at as 'Создано'
                FROM supply_deliveries sd
                JOIN suppliers s ON sd.supplier_id = s.supplier_id
                JOIN materials m ON sd.material_id = m.material_id
                JOIN employees e ON sd.employee_id = e.employee_id
                ORDER BY sd.delivery_date DESC, sd.delivery_id DESC";

                DataTable supplies = dbHelper.ExecuteQuery(query);
                dataGridViewSupplies.DataSource = supplies;

                // Форматирование столбцов
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliesWithFilter()
        {
            try
            {
                string baseQuery = @"
                SELECT 
                    sd.delivery_id as 'ID',
                    s.name as 'Поставщик',
                    m.name as 'Материал',
                    e.full_name as 'Ответственный',
                    sd.delivery_date as 'Дата поставки',
                    sd.quantity as 'Количество',
                    sd.unit_price as 'Цена за единицу',
                    sd.total_amount as 'Общая сумма',
                    sd.status as 'Статус',
                    sd.invoice_number as 'Номер счета',
                    sd.notes as 'Примечания',
                    sd.created_at as 'Создано'
                FROM supply_deliveries sd
                JOIN suppliers s ON sd.supplier_id = s.supplier_id
                JOIN materials m ON sd.material_id = m.material_id
                JOIN employees e ON sd.employee_id = e.employee_id";

                string whereClause = "";
                var parameters = new System.Collections.Generic.List<string>();

                // Фильтр по дате
                if (dtpStartDate.Value != DateTime.MinValue && dtpEndDate.Value != DateTime.MinValue)
                {
                    string startDate = dtpStartDate.Value.ToString("yyyy-MM-dd");
                    string endDate = dtpEndDate.Value.ToString("yyyy-MM-dd");
                    parameters.Add($"sd.delivery_date BETWEEN '{startDate}' AND '{endDate}'");
                }

                

                if (parameters.Count > 0)
                {
                    whereClause = " WHERE " + string.Join(" AND ", parameters);
                }

                string orderBy = " ORDER BY sd.delivery_date DESC, sd.delivery_id DESC";
                string fullQuery = baseQuery + whereClause + orderBy;

                DataTable supplies = dbHelper.ExecuteQuery(fullQuery);
                dataGridViewSupplies.DataSource = supplies;

                // Форматирование столбцов
                FormatDataGridView();

                // Показать количество найденных записей
                MessageBox.Show($"Найдено поставок: {supplies.Rows.Count}", "Результаты фильтрации",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dataGridViewSupplies.Columns.Count > 0)
            {
                // Скрываем технические колонки
                if (dataGridViewSupplies.Columns.Contains("ID"))
                    dataGridViewSupplies.Columns["ID"].Visible = false;

                if (dataGridViewSupplies.Columns.Contains("Создано"))
                    dataGridViewSupplies.Columns["Создано"].Visible = false;

                // Форматирование числовых колонок
                string[] numericColumns = { "Количество", "Цена за единицу", "Общая сумма" };
                foreach (string colName in numericColumns)
                {
                    if (dataGridViewSupplies.Columns.Contains(colName))
                    {
                        dataGridViewSupplies.Columns[colName].DefaultCellStyle.Format = "N2";
                        dataGridViewSupplies.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }

                // Форматирование даты
                if (dataGridViewSupplies.Columns.Contains("Дата поставки"))
                {
                    dataGridViewSupplies.Columns["Дата поставки"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    dataGridViewSupplies.Columns["Дата поставки"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Автоподбор ширины столбцов
                dataGridViewSupplies.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSupplies();
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadSuppliesWithFilter();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            // Сброс фильтров к значениям по умолчанию
            InitializeFilters();
            LoadSupplies();
        }

        private void dataGridViewSupplies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int deliveryId = Convert.ToInt32(dataGridViewSupplies.Rows[e.RowIndex].Cells["ID"].Value);
                string supplierName = dataGridViewSupplies.Rows[e.RowIndex].Cells["Поставщик"].Value.ToString();
                string materialName = dataGridViewSupplies.Rows[e.RowIndex].Cells["Материал"].Value.ToString();

                string message = $"Поставка ID: {deliveryId}\nПоставщик: {supplierName}\nМатериал: {materialName}";

                MessageBox.Show(message, "Информация о поставке",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridViewSupplies_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Подсветка строк по статусу
            foreach (DataGridViewRow row in dataGridViewSupplies.Rows)
            {
                if (!row.IsNewRow && row.Cells["Статус"].Value != null)
                {
                    string status = row.Cells["Статус"].Value.ToString().ToLower();

                    switch (status)
                    {
                        case "доставлено":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "отменено":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case "ожидается":
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case "частично доставлено":
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                    }
                }
            }
        }
    }
}