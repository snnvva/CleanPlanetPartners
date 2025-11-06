using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class EditPartnerForm : Form
    {
        private DatabaseHelper dbHelper;
        private int partnerId;

        public EditPartnerForm(int partnerId)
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
            this.partnerId = partnerId;
            dbHelper = new DatabaseHelper();
            ApplyStyle();
            LoadPartnerData();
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

                txtName.Text = row["name"].ToString();
                cmbPartnerType.Text = row["partner_type"].ToString();
                txtLegalAddress.Text = row["legal_address"].ToString();
                txtINN.Text = row["inn"].ToString();
                txtDirectorName.Text = row["director_name"].ToString();
                txtPhone.Text = row["phone"].ToString();
                txtEmail.Text = row["email"].ToString();
                numRating.Value = Convert.ToDecimal(row["current_rating"]);

                lblTitle.Text = $"Редактирование партнера: {row["name"]}";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    string partnerType = cmbPartnerType.SelectedItem?.ToString() ?? "";
                    string name = txtName.Text.Trim();
                    string legalAddress = txtLegalAddress.Text.Trim();
                    string inn = txtINN.Text.Trim();
                    string directorName = txtDirectorName.Text.Trim();
                    string phone = txtPhone.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    decimal rating = numRating.Value;

                    string query = $@"
                        UPDATE partners 
                        SET partner_type = '{partnerType}',
                            name = '{name}',
                            legal_address = '{legalAddress}',
                            inn = '{inn}',
                            director_name = '{directorName}',
                            phone = '{phone}',
                            email = '{email}',
                            current_rating = {rating.ToString().Replace(',', '.')},
                            updated_at = CURRENT_TIMESTAMP
                        WHERE partner_id = {partnerId}";

                    int result = dbHelper.ExecuteNonQuery(query);

                    if (result > 0)
                    {
                        MessageBox.Show("Данные партнера успешно обновлены", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении данных", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (cmbPartnerType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLegalAddress.Text))
            {
                MessageBox.Show("Введите юридический адрес", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDirectorName.Text))
            {
                MessageBox.Show("Введите ФИО руководителя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить этого партнера?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = $"DELETE FROM partners WHERE partner_id = {partnerId}";
                int rowsAffected = dbHelper.ExecuteNonQuery(query);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Партнер успешно удален", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении партнера", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}