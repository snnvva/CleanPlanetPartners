using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class PartnerDashboardForm : Form
    {
        private DatabaseHelper dbHelper;
        private int partnerId;

        public PartnerDashboardForm(int partnerId)
        {
            InitializeComponent();
            this.partnerId = partnerId;
            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadPartnerData();
            LoadStatistics();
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

        private void LoadPartnerData()
        {
            DataTable partnerData = dbHelper.GetPartnerById(partnerId);
            if (partnerData.Rows.Count > 0)
            {
                DataRow row = partnerData.Rows[0];

                // Обновляем заголовок
                this.Text = $"Личный кабинет - {row["name"]}";

                // Ищем элементы управления и обновляем их
                var partnerNameLabel = this.Controls.Find("lblPartnerName", true);
                if (partnerNameLabel.Length > 0)
                {
                    partnerNameLabel[0].Text = row["name"].ToString();
                }

                var ratingLabel = this.Controls.Find("lblRating", true);
                if (ratingLabel.Length > 0)
                {
                    ratingLabel[0].Text = $"Текущий рейтинг: {Convert.ToDecimal(row["current_rating"]):0.00}";
                }

                var contactLabel = this.Controls.Find("lblContactInfo", true);
                if (contactLabel.Length > 0)
                {
                    contactLabel[0].Text = $"Телефон: {row["phone"]} | Email: {row["email"]}";
                }
            }
        }

        private void LoadStatistics()
        {
            // Загрузка статистики услуг
            DataTable serviceHistory = dbHelper.GetPartnerServiceHistory(partnerId);

            // Ищем и обновляем элементы статистики
            var totalServicesLabel = this.Controls.Find("lblTotalServices", true);
            if (totalServicesLabel.Length > 0)
            {
                totalServicesLabel[0].Text = $"Всего услуг: {serviceHistory.Rows.Count}";
            }

            // Расчет общей суммы
            decimal totalAmount = 0;
            foreach (DataRow row in serviceHistory.Rows)
            {
                if (row["Общая сумма"] != DBNull.Value)
                    totalAmount += Convert.ToDecimal(row["Общая сумма"]);
            }

            var totalRevenueLabel = this.Controls.Find("lblTotalRevenue", true);
            if (totalRevenueLabel.Length > 0)
            {
                totalRevenueLabel[0].Text = $"Общий доход: {totalAmount:C}";
            }

            // Количество заказов
            int orderCount = dbHelper.GetPartnerOrderCount(partnerId);

            var totalOrdersLabel = this.Controls.Find("lblTotalOrders", true);
            if (totalOrdersLabel.Length > 0)
            {
                totalOrdersLabel[0].Text = $"Всего заказов: {orderCount}";
            }
        }

        private void btnServiceHistory_Click(object sender, EventArgs e)
        {
            DataTable partners = dbHelper.GetAllPartners();
            string partnerName = "Партнер";

            foreach (DataRow row in partners.Rows)
            {
                if (Convert.ToInt32(row["partner_id"]) == partnerId)
                {
                    partnerName = row["name"].ToString();
                    break;
                }
            }

            ServiceHistoryForm historyForm = new ServiceHistoryForm(partnerId, partnerName);
            historyForm.ShowDialog();
        }

        private void btnRatingHistory_Click(object sender, EventArgs e)
        {
            DataTable partners = dbHelper.GetAllPartners();
            string partnerName = "Партнер";

            foreach (DataRow row in partners.Rows)
            {
                if (Convert.ToInt32(row["partner_id"]) == partnerId)
                {
                    partnerName = row["name"].ToString();
                    break;
                }
            }

            RatingHistoryForm ratingForm = new RatingHistoryForm(partnerId, partnerName);
            ratingForm.ShowDialog();
            LoadPartnerData(); // Обновляем данные после просмотра истории рейтинга
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}