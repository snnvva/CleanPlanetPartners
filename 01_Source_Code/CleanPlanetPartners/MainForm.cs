using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace CleanPlanetPartners
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private int selectedPartnerId = -1;

        public MainForm()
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
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
            ApplyStyle();
            ApplyRoleBasedAccess();
            LoadPartnersAsCards();
        }

        private void ApplyRoleBasedAccess()
        {
            if (CurrentUser.User == null) return;

            // Применяем общие настройки доступа
            CurrentUser.ApplyRoleBasedAccess(this);

            // Дополнительные настройки для MainForm
            lblTitle.Text = $"Управление партнерской сетью 'Чистая Планета' - {CurrentUser.User.RoleName}";

            if (CurrentUser.IsPartner)
            {
                // Переименовываем кнопки для партнера
                btnViewServiceHistory.Text = "Мои услуги";
                btnRatingHistory.Text = "Мой рейтинг";

                // Автоматически выбираем партнера
                if (CurrentUser.User.PartnerId.HasValue)
                {
                    selectedPartnerId = CurrentUser.User.PartnerId.Value;
                    SelectPartnerCard(CurrentUser.User.PartnerId.Value);
                }
            }
        }

        private void SelectPartnerCard(int partnerId)
        {
            foreach (Control control in flowLayoutPanelPartners.Controls)
            {
                if (control is Panel panel && (int)panel.Tag == partnerId)
                {
                    DataTable partners = dbHelper.GetAllPartners();
                    foreach (DataRow row in partners.Rows)
                    {
                        int currentPartnerId = GetSafeIntValue(row, "partner_id");
                        if (currentPartnerId == partnerId)
                        {
                            string partnerName = GetSafeStringValue(row, "name", "Название", "Неизвестный партнер");
                            decimal rating = GetSafeDecimalValue(row, "current_rating", "Реалист", "Рейтинг", 0m);
                            OnPartnerCardClick(panel, partnerId, partnerName, rating);
                            break;
                        }
                    }
                    break;
                }
            }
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

        private void LoadPartnersAsCards()
        {
            try
            {
                flowLayoutPanelPartners.Controls.Clear();
                DataTable partners = dbHelper.GetAllPartners();

                foreach (DataRow row in partners.Rows)
                {
                    Panel card = CreatePartnerCard(row);
                    flowLayoutPanelPartners.Controls.Add(card);
                }

                toolStripStatusLabel.Text = $"Загружено партнеров: {partners.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreatePartnerCard(DataRow partner)
        {
            Panel panel = new Panel();
            panel.Width = flowLayoutPanelPartners.Width - 40; // Ширина контейнера минус отступы
            panel.Height = 80; // Фиксированная высота карточки
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(5);
            panel.Cursor = Cursors.Hand;

            // Безопасное получение данных
            int partnerId = GetSafeIntValue(partner, "partner_id");
            string name = GetSafeStringValue(partner, "name", "Название", "Наименование партнера");
            string type = GetSafeStringValue(partner, "partner_type", "Тип", "corporate");
            string director = GetSafeStringValue(partner, "director_name", "Руководитель", "Директор");
            string phone = GetSafeStringValue(partner, "phone", "Телефон", "");
            decimal rating = GetSafeDecimalValue(partner, "current_rating", "Реалист", "Рейтинг", 0m);

            // Название партнера
            Label lblName = new Label();
            lblName.Text = name;
            lblName.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            lblName.Location = new Point(10, 10);
            lblName.Size = new Size(panel.Width - 150, 20);
            lblName.Tag = partnerId;
            panel.Controls.Add(lblName);

            // Тип партнера
            Label lblType = new Label();
            lblType.Text = "Тип: " + GetPartnerTypeDisplayName(type);
            lblType.Font = new Font("Microsoft Sans Serif", 8);
            lblType.Location = new Point(10, 30);
            lblType.Size = new Size(panel.Width - 150, 15);
            lblType.Tag = partnerId;
            panel.Controls.Add(lblType);

            // Директор
            Label lblDirector = new Label();
            lblDirector.Text = "Директор: " + director;
            lblDirector.Font = new Font("Microsoft Sans Serif", 8);
            lblDirector.Location = new Point(10, 45);
            lblDirector.Size = new Size(panel.Width - 150, 15);
            lblDirector.Tag = partnerId;
            panel.Controls.Add(lblDirector);

            // Телефон
            Label lblPhone = new Label();
            lblPhone.Text = "Тел: " + FormatPhoneNumber(phone);
            lblPhone.Font = new Font("Microsoft Sans Serif", 9);
            lblPhone.Location = new Point(panel.Width - 140, 10);
            lblPhone.Size = new Size(120, 20);
            lblPhone.Tag = partnerId;
            lblPhone.TextAlign = ContentAlignment.TopRight;
            panel.Controls.Add(lblPhone);

            // Рейтинг
            Label lblRating = new Label();
            lblRating.Text = $"Рейтинг: {rating:0.00}";
            lblRating.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            lblRating.ForeColor = Color.FromArgb(0, 100, 0);
            lblRating.Location = new Point(panel.Width - 140, 35);
            lblRating.Size = new Size(120, 20);
            lblRating.Tag = partnerId;
            lblRating.TextAlign = ContentAlignment.TopRight;
            panel.Controls.Add(lblRating);

            // Обработчик клика
            panel.Click += (s, e) => OnPartnerCardClick(panel, partnerId, name, rating);
            panel.Tag = partnerId;

            // Чтобы все элементы внутри панели тоже реагировали на клик
            foreach (Control control in panel.Controls)
            {
                control.Click += (s, e) => OnPartnerCardClick(panel, partnerId, name, rating);
                control.Cursor = Cursors.Hand;
            }

            return panel;
        }

        private void OnPartnerCardClick(Panel selectedCard, int partnerId, string partnerName, decimal rating)
        {
            // Для партнеров ограничиваем выбор только своим профилем
            if (CurrentUser.IsPartner && CurrentUser.User.PartnerId.HasValue)
            {
                if (partnerId != CurrentUser.User.PartnerId.Value)
                {
                    MessageBox.Show("Вы можете просматривать только свой профиль", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            // Снимаем выделение со всех карточек
            foreach (Control control in flowLayoutPanelPartners.Controls)
            {
                if (control is Panel panel)
                {
                    panel.BackColor = Color.White;
                    panel.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // Выделяем выбранную карточку
            selectedCard.BackColor = Color.LightBlue;
            selectedCard.BorderStyle = BorderStyle.Fixed3D;
            selectedPartnerId = partnerId;
            toolStripStatusLabel.Text = $"Выбран: {partnerName} (Рейтинг: {rating:0.00})";
        }

        // Безопасные методы для получения значений из DataRow
        private string GetSafeStringValue(DataRow row, string primaryColumn, string fallbackColumn, string defaultValue = "")
        {
            if (row.Table.Columns.Contains(primaryColumn) && row[primaryColumn] != DBNull.Value)
                return row[primaryColumn].ToString();

            if (row.Table.Columns.Contains(fallbackColumn) && row[fallbackColumn] != DBNull.Value)
                return row[fallbackColumn].ToString();

            return defaultValue;
        }

        private int GetSafeIntValue(DataRow row, string primaryColumn, string fallbackColumn = null)
        {
            if (row.Table.Columns.Contains(primaryColumn) && row[primaryColumn] != DBNull.Value)
                return Convert.ToInt32(row[primaryColumn]);

            if (!string.IsNullOrEmpty(fallbackColumn) && row.Table.Columns.Contains(fallbackColumn) && row[fallbackColumn] != DBNull.Value)
                return Convert.ToInt32(row[fallbackColumn]);

            return -1;
        }

        private decimal GetSafeDecimalValue(DataRow row, string primaryColumn, string fallbackColumn1, string fallbackColumn2, decimal defaultValue = 0m)
        {
            if (row.Table.Columns.Contains(primaryColumn) && row[primaryColumn] != DBNull.Value)
                return Convert.ToDecimal(row[primaryColumn]);

            if (row.Table.Columns.Contains(fallbackColumn1) && row[fallbackColumn1] != DBNull.Value)
                return Convert.ToDecimal(row[fallbackColumn1]);

            if (row.Table.Columns.Contains(fallbackColumn2) && row[fallbackColumn2] != DBNull.Value)
                return Convert.ToDecimal(row[fallbackColumn2]);

            return defaultValue;
        }

        private string GetPartnerTypeDisplayName(string type)
        {
            if (string.IsNullOrEmpty(type))
                return "Не указан";

            switch (type.ToLower())
            {
                case "corporate":
                    return "Юридическое лицо";
                case "retail":
                case "individual":
                    return "Физическое лицо";
                default:
                    return type;
            }
        }

        private string FormatPhoneNumber(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return "Не указан";

            // Убираем возможный минус в начале и пробелы
            phone = phone.Trim().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (phone.StartsWith("-"))
                phone = phone.Substring(1);

            // Если номер в формате 11 цифр
            if (phone.Length == 11 && long.TryParse(phone, out _))
            {
                return $"+7 ({phone.Substring(1, 3)}) {phone.Substring(4, 3)}-{phone.Substring(7, 2)}-{phone.Substring(9, 2)}";
            }

            // Если номер в формате 10 цифр (без +7)
            if (phone.Length == 10 && long.TryParse(phone, out _))
            {
                return $"+7 ({phone.Substring(0, 3)}) {phone.Substring(3, 3)}-{phone.Substring(6, 2)}-{phone.Substring(8, 2)}";
            }

            // Возвращаем как есть, если формат не распознан
            return phone;
        }

        // Обработчики событий
        private void btnAddPartner_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditPartners)
            {
                ShowAccessDeniedMessage();
                return;
            }

            AddPartnerForm addForm = new AddPartnerForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartnersAsCards();
            }
        }

        private void btnEditPartner_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditPartners)
            {
                ShowAccessDeniedMessage();
                return;
            }

            if (selectedPartnerId != -1)
            {
                EditPartnerForm editForm = new EditPartnerForm(selectedPartnerId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadPartnersAsCards();
                    selectedPartnerId = -1;
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnViewServiceHistory_Click(object sender, EventArgs e)
        {
            if (selectedPartnerId != -1)
            {
                DataTable partners = dbHelper.GetAllPartners();
                string partnerName = "Неизвестный партнер";

                foreach (DataRow row in partners.Rows)
                {
                    if (GetSafeIntValue(row, "partner_id") == selectedPartnerId)
                    {
                        partnerName = GetSafeStringValue(row, "name", "Название", "Неизвестный партнер");
                        break;
                    }
                }

                ServiceHistoryForm historyForm = new ServiceHistoryForm(selectedPartnerId, partnerName);
                historyForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории услуг", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCalculateMaterial_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditMaterials)
            {
                ShowAccessDeniedMessage();
                return;
            }

            MaterialCalculationForm calcForm = new MaterialCalculationForm();
            calcForm.ShowDialog();
        }

        private void btnRatingHistory_Click(object sender, EventArgs e)
        {
            if (selectedPartnerId != -1)
            {
                DataTable partners = dbHelper.GetAllPartners();
                string partnerName = "Неизвестный партнер";

                foreach (DataRow row in partners.Rows)
                {
                    if (GetSafeIntValue(row, "partner_id") == selectedPartnerId)
                    {
                        partnerName = GetSafeStringValue(row, "name", "Название", "Неизвестный партнер");
                        break;
                    }
                }

                RatingHistoryForm ratingForm = new RatingHistoryForm(selectedPartnerId, partnerName);
                ratingForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории рейтинга", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditServices)
            {
                ShowAccessDeniedMessage();
                return;
            }

            ServicesForm servicesForm = new ServicesForm();
            servicesForm.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditOrders)
            {
                ShowAccessDeniedMessage();
                return;
            }

            OrdersForm ordersForm = new OrdersForm();
            ordersForm.ShowDialog();
        }

        private void btnMaterials_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditMaterials)
            {
                ShowAccessDeniedMessage();
                return;
            }

            MaterialsForm materialsForm = new MaterialsForm();
            materialsForm.ShowDialog();
        }

        private void btnSupplies_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditSupplies)
            {
                ShowAccessDeniedMessage();
                return;
            }

            SuppliesForm suppliesForm = new SuppliesForm();
            suppliesForm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel.Text = "Готово к работе. Выберите действие.";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPartnersAsCards();
            selectedPartnerId = -1;
            toolStripStatusLabel.Text = "Список партнеров обновлен";
        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {
            // Обработчик клика по логотипу
        }

        private void ShowAccessDeniedMessage()
        {
            MessageBox.Show("Недостаточно прав для выполнения этого действия", "Ограничение доступа",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}