using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class AddServiceToOrderForm : Form
    {
        private DatabaseHelper dbHelper;
        private int orderId;

        public AddServiceToOrderForm(int orderId)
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
            this.orderId = orderId;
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
            string query = "SELECT service_id, name, min_partner_price FROM services ORDER BY name";
            DataTable services = dbHelper.ExecuteQuery(query);

            cmbService.DataSource = services;
            cmbService.DisplayMember = "name";
            cmbService.ValueMember = "service_id";

            // Устанавливаем минимальную цену по умолчанию
            if (services.Rows.Count > 0)
            {
                numUnitPrice.Value = Convert.ToDecimal(services.Rows[0]["min_partner_price"]);
            }
        }

        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)cmbService.SelectedItem;
                decimal minPrice = Convert.ToDecimal(selectedRow["min_partner_price"]);
                numUnitPrice.Value = minPrice;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int serviceId = Convert.ToInt32(cmbService.SelectedValue);
                int quantity = (int)numQuantity.Value;
                decimal unitPrice = numUnitPrice.Value;

                // Используем исправленный метод
                bool success = dbHelper.AddServiceToOrder2(orderId, serviceId, quantity, unitPrice);

                if (success)
                {
                    MessageBox.Show("Услуга добавлена в заказ и историю", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении услуги", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении услуги: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderTotalAmount()
        {
            string query = $@"
                UPDATE orders 
                SET total_amount = (
                    SELECT SUM(quantity * unit_price) 
                    FROM order_services 
                    WHERE order_id = {orderId}
                )
                WHERE order_id = {orderId}";

            dbHelper.ExecuteNonQuery(query);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}