using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class OrdersForm : Form
    {
        private DatabaseHelper dbHelper;

        public OrdersForm()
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
            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadOrders();
            LoadPartners();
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

        private void LoadOrders()
        {
            string query = @"
                SELECT 
                    o.order_id as 'ID',
                    p.name as 'Партнер',
                    o.order_date as 'Дата заказа',
                    o.total_amount as 'Сумма',
                    o.status as 'Статус',
                    o.completed_date as 'Дата выполнения'
                FROM orders o
                JOIN partners p ON o.partner_id = p.partner_id
                ORDER BY o.order_date DESC";

            DataTable orders = dbHelper.ExecuteQuery(query);
            dataGridViewOrders.DataSource = orders;
        }

        private void LoadPartners()
        {
            string query = "SELECT partner_id, name FROM partners ORDER BY name";
            DataTable partners = dbHelper.ExecuteQuery(query);

            cmbPartner.DataSource = partners;
            cmbPartner.DisplayMember = "name";
            cmbPartner.ValueMember = "partner_id";
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            if (cmbPartner.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int partnerId = Convert.ToInt32(cmbPartner.SelectedValue);
                decimal totalAmount = numTotalAmount.Value;
                string status = cmbStatus.SelectedItem?.ToString() ?? "created";

                string query = $@"
                    INSERT INTO orders (partner_id, total_amount, status)
                    VALUES ({partnerId}, {totalAmount.ToString().Replace(',', '.')}, '{status}')";

                int result = dbHelper.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Заказ успешно создан", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            numTotalAmount.Value = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void dataGridViewOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int orderId = Convert.ToInt32(dataGridViewOrders.Rows[e.RowIndex].Cells["ID"].Value);
                OrderDetailsForm detailsForm = new OrderDetailsForm(orderId);
                detailsForm.ShowDialog();
                LoadOrders();
            }
        }
    }
}