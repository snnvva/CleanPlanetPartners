using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class RatingHistoryForm : Form
    {
        private DatabaseHelper dbHelper;
        private int partnerId;
        private string partnerName;

        public RatingHistoryForm(int partnerId, string partnerName)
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

            this.partnerId = partnerId;
            this.partnerName = partnerName;
            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadEmployees();
            LoadRatingHistory();
        }

        private void ApplyStyle()
        {
            this.BackColor = Color.White;
            this.Text = $"История рейтинга - {partnerName}";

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
            if (dataGridViewRatingHistory != null)
            {
                dataGridViewRatingHistory.EnableHeadersVisualStyles = false;
                dataGridViewRatingHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 206, 209);
                dataGridViewRatingHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridViewRatingHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
                dataGridViewRatingHistory.RowHeadersVisible = false;
                dataGridViewRatingHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 255);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                string query = "SELECT employee_id, full_name FROM employees ORDER BY full_name";
                DataTable employees = dbHelper.ExecuteQuery(query);

                cmbEmployee.DataSource = employees;
                cmbEmployee.DisplayMember = "full_name";
                cmbEmployee.ValueMember = "employee_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRatingHistory()
        {
            lblPartnerName.Text = $"Партнер: {partnerName}";

            DataTable history = dbHelper.GetPartnerRatingHistory(partnerId);
            dataGridViewRatingHistory.DataSource = history;

            // Получаем текущий рейтинг
            string currentRatingQuery = $"SELECT current_rating FROM partners WHERE partner_id = {partnerId}";
            object currentRating = dbHelper.ExecuteScalar(currentRatingQuery);

            if (currentRating != null)
            {
                decimal rating = Convert.ToDecimal(currentRating);
                numNewRating.Value = Math.Min(Math.Max(rating, 1), 5);
                lblCurrentRating.Text = $"Текущий рейтинг: {rating:0.00}";

                // Визуальное отображение рейтинга
                UpdateRatingDisplay(rating);
            }
        }

        private void UpdateRatingDisplay(decimal rating)
        {
            // Очищаем предыдущие звезды
            panelRatingDisplay.Controls.Clear();

            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5m;

            for (int i = 0; i < 5; i++)
            {
                PictureBox star = new PictureBox();
                star.Size = new Size(20, 20);
                star.Location = new Point(i * 25, 0);
                star.SizeMode = PictureBoxSizeMode.Zoom;

                if (i < fullStars)
                {
                    // Полная звезда
                    star.Image = CreateStarIcon(Color.Gold, true);
                }
                else if (i == fullStars && hasHalfStar)
                {
                    // Половина звезды
                    star.Image = CreateStarIcon(Color.Gold, false);
                }
                else
                {
                    // Пустая звезда
                    star.Image = CreateStarIcon(Color.LightGray, false);
                }

                panelRatingDisplay.Controls.Add(star);
            }
        }

        private Bitmap CreateStarIcon(Color color, bool filled)
        {
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                PointF[] starPoints = new PointF[]
                {
                    new PointF(10, 0),
                    new PointF(12, 7),
                    new PointF(19, 7),
                    new PointF(13, 11),
                    new PointF(15, 18),
                    new PointF(10, 14),
                    new PointF(5, 18),
                    new PointF(7, 11),
                    new PointF(1, 7),
                    new PointF(8, 7)
                };

                if (filled)
                {
                    using (Brush brush = new SolidBrush(color))
                    {
                        g.FillPolygon(brush, starPoints);
                    }
                }
                else
                {
                    using (Pen pen = new Pen(color, 2))
                    {
                        g.DrawPolygon(pen, starPoints);
                    }
                }
            }
            return bmp;
        }

        private void btnUpdateRating_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Введите причину изменения рейтинга", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                decimal newRating = numNewRating.Value;
                string reason = txtReason.Text.Trim();
                int changedBy = Convert.ToInt32(cmbEmployee.SelectedValue);

                bool success = dbHelper.UpdatePartnerRating(partnerId, newRating, changedBy, reason);
                if (success)
                {
                    MessageBox.Show("Рейтинг успешно обновлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRatingHistory();
                    txtReason.Clear();
                }
                else
                {
                    MessageBox.Show("Ошибка при обновлении рейтинга", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении рейтинга: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRatingHistory();
        }

        private void numNewRating_ValueChanged(object sender, EventArgs e)
        {
            UpdateRatingDisplay(numNewRating.Value);
        }

        private void dataGridViewRatingHistory_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Форматирование столбцов после привязки данных
            if (dataGridViewRatingHistory.Columns.Contains("Старый рейтинг"))
            {
                dataGridViewRatingHistory.Columns["Старый рейтинг"].DefaultCellStyle.Format = "0.00";
                dataGridViewRatingHistory.Columns["Старый рейтинг"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dataGridViewRatingHistory.Columns.Contains("Новый рейтинг"))
            {
                dataGridViewRatingHistory.Columns["Новый рейтинг"].DefaultCellStyle.Format = "0.00";
                dataGridViewRatingHistory.Columns["Новый рейтинг"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dataGridViewRatingHistory.Columns.Contains("Дата изменения"))
            {
                dataGridViewRatingHistory.Columns["Дата изменения"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Автоподбор ширины столбцов
            dataGridViewRatingHistory.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
    }
}