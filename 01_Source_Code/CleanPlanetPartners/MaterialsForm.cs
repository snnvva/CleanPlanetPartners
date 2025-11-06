using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace CleanPlanetPartners
{
    public partial class MaterialsForm : Form
    {
        private DatabaseHelper dbHelper;

        public MaterialsForm()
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
            LoadMaterials();
            LoadSuppliers();
            LoadMaterialTypes();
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

        private void LoadMaterials()
        {
            string query = @"
                SELECT 
                    m.material_id as 'ID',
                    m.material_type as 'Тип',
                    m.name as 'Наименование',
                    s.name as 'Поставщик',
                    m.cost as 'Стоимость',
                    m.current_stock as 'Текущий запас',
                    m.min_stock as 'Мин. запас'
                FROM materials m
                JOIN suppliers s ON m.supplier_id = s.supplier_id
                ORDER BY m.material_type, m.name";

            DataTable materials = dbHelper.ExecuteQuery(query);
            dataGridViewMaterials.DataSource = materials;
        }

        private void LoadMaterialTypes()
        {
            DataTable materialTypes = dbHelper.GetMaterialTypes();

            cmbMaterialType.Items.Clear();

            foreach (DataRow row in materialTypes.Rows)
            {
                cmbMaterialType.Items.Add(row["material_type"].ToString());
            }
        }

        private void LoadSuppliers()
        {
            string query = "SELECT supplier_id, name FROM suppliers ORDER BY name";
            DataTable suppliers = dbHelper.ExecuteQuery(query);

            cmbSupplier.DataSource = suppliers;
            cmbSupplier.DisplayMember = "name";
            cmbSupplier.ValueMember = "supplier_id";
        }



        private void btnAddMaterial_Click(object sender, EventArgs e)
        {
            if (ValidateMaterialForm())
            {
                try
                {
                    string materialType = cmbMaterialType.SelectedItem?.ToString() ?? "";
                    string name = txtMaterialName.Text.Trim();
                    int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
                    decimal cost = numCost.Value;
                    decimal currentStock = numCurrentStock.Value;
                    decimal minStock = numMinStock.Value;

                    string query = $@"
                        INSERT INTO materials 
                        (material_type, name, supplier_id, cost, current_stock, min_stock)
                        VALUES 
                        ('{materialType}', '{name}', {supplierId}, 
                         {cost.ToString().Replace(',', '.')}, 
                         {currentStock.ToString().Replace(',', '.')}, 
                         {minStock.ToString().Replace(',', '.')})";

                    int result = dbHelper.ExecuteNonQuery(query);

                    if (result > 0)
                    {
                        MessageBox.Show("Материал успешно добавлен", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterials();
                        ClearMaterialForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении материала: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeleteMaterial_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите материал для удаления.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewMaterials.SelectedRows[0].Cells["ID"].Value);
            var confirm = MessageBox.Show("Удалить выбранный материал?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string query = $"DELETE FROM materials WHERE material_id = {id}";
                int res = dbHelper.ExecuteNonQuery(query);

                if (res > 0)
                {
                    MessageBox.Show("Материал удалён успешно.", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMaterials();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении материала.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateMaterialForm()
        {
            if (cmbMaterialType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип материала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMaterialName.Text))
            {
                MessageBox.Show("Введите наименование материала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void ClearMaterialForm()
        {
            txtMaterialName.Clear();
            numCost.Value = 0;
            numCurrentStock.Value = 0;
            numMinStock.Value = 10;
            cmbMaterialType.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void btnRefresh_Click(object sender, EventArgs e) => LoadMaterials();

        private void dataGridViewMaterials_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int materialId = Convert.ToInt32(dataGridViewMaterials.Rows[e.RowIndex].Cells["ID"].Value);
                MessageBox.Show($"Редактирование материала ID: {materialId}", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCheckStock_Click(object sender, EventArgs e)
        {
            CheckStockLevels();
        }

        private void CheckStockLevels()
        {
            string query = @"
                SELECT 
                    name as 'Материал',
                    current_stock as 'Текущий запас',
                    min_stock as 'Мин. запас'
                FROM materials 
                WHERE current_stock <= min_stock
                ORDER BY current_stock ASC";

            DataTable lowStock = dbHelper.ExecuteQuery(query);

            if (lowStock.Rows.Count > 0)
            {
                string message = "Следующие материалы требуют пополнения:\n\n";
                foreach (DataRow row in lowStock.Rows)
                {
                    message += $"{row["Материал"]} - {row["Текущий запас"]} (мин: {row["Мин. запас"]})\n";
                }

                MessageBox.Show(message, "Низкий запас материалов",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Все материалы в норме", "Проверка запасов",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        
    }
}
