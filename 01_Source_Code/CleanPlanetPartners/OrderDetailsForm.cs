using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class OrderDetailsForm : Form
    {
        private DatabaseHelper dbHelper;
        private int orderId;

        public OrderDetailsForm(int orderId)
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
            LoadOrderDetails();
            LoadOrderServices();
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

        private void LoadOrderDetails()
        {
            string query = $@"
                SELECT 
                    o.order_id,
                    p.name as partner_name,
                    o.order_date,
                    o.total_amount,
                    o.status,
                    o.completed_date,
                    o.cancellation_reason
                FROM orders o
                JOIN partners p ON o.partner_id = p.partner_id
                WHERE o.order_id = {orderId}";

            DataTable orderData = dbHelper.ExecuteQuery(query);

            if (orderData.Rows.Count > 0)
            {
                DataRow row = orderData.Rows[0];

                lblOrderInfo.Text = $"Заказ №{row["order_id"]} - {row["partner_name"]}";
                lblOrderDate.Text = $"Дата заказа: {row["order_date"]}";
                lblTotalAmount.Text = $"Сумма: {Convert.ToDecimal(row["total_amount"]):C}";
                lblStatus.Text = $"Статус: {row["status"]}";

                if (row["completed_date"] != DBNull.Value)
                {
                    lblCompletedDate.Text = $"Дата выполнения: {row["completed_date"]}";
                }

                if (row["cancellation_reason"] != DBNull.Value)
                {
                    txtCancellationReason.Text = row["cancellation_reason"].ToString();
                }
            }
        }

        private void LoadOrderServices()
        {
            string query = $@"
                SELECT 
                    s.name as 'Услуга',
                    os.quantity as 'Количество',
                    os.unit_price as 'Цена за единицу',
                    (os.quantity * os.unit_price) as 'Общая стоимость',
                    os.completion_date as 'Дата выполнения'
                FROM order_services os
                JOIN services s ON os.service_id = s.service_id
                WHERE os.order_id = {orderId}";

            DataTable services = dbHelper.ExecuteQuery(query);
            dataGridViewServices.DataSource = services;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                string newStatus = cmbNewStatus.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(newStatus))
                {
                    MessageBox.Show("Выберите новый статус", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = $@"
            UPDATE orders
            SET status = '{newStatus}'";

                if (newStatus == "completed")
                {
                    query += $", completed_date = CURDATE()";

                    // Обновляем статусы в истории услуг
                    dbHelper.UpdateServiceHistoryOnOrderComplete(orderId);
                }

                query += $" WHERE order_id = {orderId}";

                int result = dbHelper.ExecuteNonQuery(query);
                if (result > 0)
                {
                    MessageBox.Show("Статус заказа обновлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrderDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderServicesStatus(int orderId, string status)
        {
            try
            {
                // Получаем все услуги заказа
                string getServicesQuery = $@"
        SELECT os.service_id, o.partner_id 
        FROM order_services os 
        JOIN orders o ON os.order_id = o.order_id 
        WHERE os.order_id = {orderId}";

                DataTable services = dbHelper.ExecuteQuery(getServicesQuery);

                foreach (DataRow row in services.Rows)
                {
                    int serviceId = Convert.ToInt32(row["service_id"]);
                    int partnerId = Convert.ToInt32(row["partner_id"]);

                    // Обновляем статус в истории
                    dbHelper.UpdateServiceHistoryStatus(orderId, serviceId, status);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статусов услуг: {ex.Message}");
            }
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            AddServiceToOrderForm addForm = new AddServiceToOrderForm(orderId);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrderServices();
                LoadOrderDetails();
            }
        }
    }
}