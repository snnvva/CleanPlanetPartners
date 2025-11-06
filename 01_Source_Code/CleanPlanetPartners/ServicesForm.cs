using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class ServicesForm : Form
    {
        private DatabaseHelper dbHelper;

        public ServicesForm()
        {
            InitializeComponent();
            try
            {
                if (System.IO.File.Exists("clean_planet.ico"))
                    this.Icon = new System.Drawing.Icon("clean_planet.ico");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось загрузить иконку: " + ex.Message);
            }

            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadServices();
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
        }

        private void LoadServices()
        {
            DataTable services = dbHelper.GetServicesWithCost();
            dataGridViewServices.DataSource = services;
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtServiceName.Text.Trim();
                string description = txtServiceDescription.Text.Trim();
                decimal minPrice = numMinPrice.Value;

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите наименование услуги.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = $@"
                    INSERT INTO services (name, description, min_partner_price)
                    VALUES ('{name}', '{description}', {minPrice.ToString().Replace(',', '.')})";

                int result = dbHelper.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Услуга успешно добавлена.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtServiceName.Clear();
                    txtServiceDescription.Clear();
                    numMinPrice.Value = 0;
                    LoadServices();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении услуги: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteService_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу для удаления.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewServices.SelectedRows[0].Cells["ID"].Value);
            if (MessageBox.Show("Удалить выбранную услугу?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = $"DELETE FROM services WHERE service_id = {id}";
                dbHelper.ExecuteNonQuery(query);
                LoadServices();
            }
        }

        private void btnCalculateCost_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow != null)
            {
                int serviceId = Convert.ToInt32(dataGridViewServices.CurrentRow.Cells["ID"].Value);
                string serviceName = dataGridViewServices.CurrentRow.Cells["Наименование"].Value.ToString();

                decimal cost = dbHelper.CalculateServiceCost(serviceId);
                dbHelper.UpdateServiceCalculatedCost(serviceId, cost);

                MessageBox.Show($"Себестоимость услуги '{serviceName}' рассчитана: {cost:C}", "Расчет себестоимости",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadServices();
            }
            else
            {
                MessageBox.Show("Выберите услугу для расчета себестоимости", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCalculateAll_Click(object sender, EventArgs e)
        {
            try
            {
                int calculatedCount = 0;
                decimal totalCost = 0;

                foreach (DataGridViewRow row in dataGridViewServices.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        int serviceId = Convert.ToInt32(row.Cells["ID"].Value);
                        decimal cost = dbHelper.CalculateServiceCost(serviceId);
                        dbHelper.UpdateServiceCalculatedCost(serviceId, cost);
                        calculatedCount++;
                        totalCost += cost;
                    }
                }

                MessageBox.Show($"Рассчитана себестоимость для {calculatedCount} услуг.\nОбщая стоимость: {totalCost:C}",
                    "Расчет завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewServices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int serviceId = Convert.ToInt32(dataGridViewServices.Rows[e.RowIndex].Cells["ID"].Value);
                MessageBox.Show($"Редактирование услуги ID: {serviceId} будет реализовано позже",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
