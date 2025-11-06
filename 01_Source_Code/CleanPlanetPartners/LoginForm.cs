using System;
using System.Drawing;
using System.Windows.Forms;
using CleanPlanetPartners.Models;

namespace CleanPlanetPartners
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ApplyStyle();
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
                    button.Font = new Font("Franklin Gothic Medium", 9F);
                }
                else if (control is Panel panel)
                {
                    panel.BackColor = Color.FromArgb(224, 255, 255);
                }
                else if (control is GroupBox groupBox)
                {
                    groupBox.BackColor = Color.Transparent;
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var db = new DatabaseHelper();
                var user = db.AuthenticateUser(username, password);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Сохраняем текущего пользователя
                CurrentUser.User = user;

                MessageBox.Show($"Добро пожаловать, {user.FullName} ({user.RoleName})",
                    "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем главную форму в зависимости от роли
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}