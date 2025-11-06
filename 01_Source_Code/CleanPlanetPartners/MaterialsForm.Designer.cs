namespace CleanPlanetPartners
{
    partial class MaterialsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.dataGridViewMaterials = new System.Windows.Forms.DataGridView();
            this.groupBoxAdd = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtMaterialName = new System.Windows.Forms.TextBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.numCurrentStock = new System.Windows.Forms.NumericUpDown();
            this.lblMin = new System.Windows.Forms.Label();
            this.numMinStock = new System.Windows.Forms.NumericUpDown();
            this.btnAddMaterial = new System.Windows.Forms.Button();
            this.btnDeleteMaterial = new System.Windows.Forms.Button();
            this.btnCheckStock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterials)).BeginInit();
            this.groupBoxAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurrentStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.pictureBoxLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(884, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Franklin Gothic Medium", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(113, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Материалы";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 10);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(50, 50);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // dataGridViewMaterials
            // 
            this.dataGridViewMaterials.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewMaterials.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMaterials.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewMaterials.Location = new System.Drawing.Point(12, 250);
            this.dataGridViewMaterials.Name = "dataGridViewMaterials";
            this.dataGridViewMaterials.ReadOnly = true;
            this.dataGridViewMaterials.RowHeadersVisible = false;
            this.dataGridViewMaterials.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMaterials.Size = new System.Drawing.Size(860, 300);
            this.dataGridViewMaterials.TabIndex = 2;
            this.dataGridViewMaterials.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewMaterials_CellDoubleClick);
            // 
            // groupBoxAdd
            // 
            this.groupBoxAdd.BackColor = System.Drawing.Color.LightCyan;
            this.groupBoxAdd.Controls.Add(this.lblType);
            this.groupBoxAdd.Controls.Add(this.cmbMaterialType);
            this.groupBoxAdd.Controls.Add(this.lblName);
            this.groupBoxAdd.Controls.Add(this.txtMaterialName);
            this.groupBoxAdd.Controls.Add(this.lblSupplier);
            this.groupBoxAdd.Controls.Add(this.cmbSupplier);
            this.groupBoxAdd.Controls.Add(this.lblCost);
            this.groupBoxAdd.Controls.Add(this.numCost);
            this.groupBoxAdd.Controls.Add(this.lblCurrent);
            this.groupBoxAdd.Controls.Add(this.numCurrentStock);
            this.groupBoxAdd.Controls.Add(this.lblMin);
            this.groupBoxAdd.Controls.Add(this.numMinStock);
            this.groupBoxAdd.Controls.Add(this.btnAddMaterial);
            this.groupBoxAdd.Controls.Add(this.btnDeleteMaterial);
            this.groupBoxAdd.Controls.Add(this.btnCheckStock);
            this.groupBoxAdd.Controls.Add(this.btnRefresh);
            this.groupBoxAdd.Controls.Add(this.btnClose);
            this.groupBoxAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.groupBoxAdd.Location = new System.Drawing.Point(12, 80);
            this.groupBoxAdd.Name = "groupBoxAdd";
            this.groupBoxAdd.Size = new System.Drawing.Size(860, 160);
            this.groupBoxAdd.TabIndex = 1;
            this.groupBoxAdd.TabStop = false;
            this.groupBoxAdd.Text = "Добавить материал";
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(15, 30);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(68, 23);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Тип:";
            // 
            // cmbMaterialType
            // 
            this.cmbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterialType.Items.AddRange(new object[] {
            "Расходный",
            "Основной",
            "Прочее"});
            this.cmbMaterialType.Location = new System.Drawing.Point(100, 28);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(150, 24);
            this.cmbMaterialType.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(270, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(115, 23);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Наименование:";
            // 
            // txtMaterialName
            // 
            this.txtMaterialName.Location = new System.Drawing.Point(390, 28);
            this.txtMaterialName.Name = "txtMaterialName";
            this.txtMaterialName.Size = new System.Drawing.Size(190, 23);
            this.txtMaterialName.TabIndex = 3;
            // 
            // lblSupplier
            // 
            this.lblSupplier.Location = new System.Drawing.Point(584, 31);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(100, 23);
            this.lblSupplier.TabIndex = 4;
            this.lblSupplier.Text = "Поставщик:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.Location = new System.Drawing.Point(690, 28);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(150, 24);
            this.cmbSupplier.TabIndex = 5;
            // 
            // lblCost
            // 
            this.lblCost.Location = new System.Drawing.Point(15, 70);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(79, 23);
            this.lblCost.TabIndex = 6;
            this.lblCost.Text = "Стоимость:";
            // 
            // numCost
            // 
            this.numCost.DecimalPlaces = 2;
            this.numCost.Location = new System.Drawing.Point(100, 68);
            this.numCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(120, 23);
            this.numCost.TabIndex = 7;
            // 
            // lblCurrent
            // 
            this.lblCurrent.Location = new System.Drawing.Point(226, 70);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(116, 23);
            this.lblCurrent.TabIndex = 8;
            this.lblCurrent.Text = "Текущий запас:";
            // 
            // numCurrentStock
            // 
            this.numCurrentStock.Location = new System.Drawing.Point(348, 68);
            this.numCurrentStock.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCurrentStock.Name = "numCurrentStock";
            this.numCurrentStock.Size = new System.Drawing.Size(112, 23);
            this.numCurrentStock.TabIndex = 9;
            // 
            // lblMin
            // 
            this.lblMin.Location = new System.Drawing.Point(470, 70);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(100, 23);
            this.lblMin.TabIndex = 10;
            this.lblMin.Text = "Мин. запас:";
            // 
            // numMinStock
            // 
            this.numMinStock.Location = new System.Drawing.Point(570, 68);
            this.numMinStock.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numMinStock.Name = "numMinStock";
            this.numMinStock.Size = new System.Drawing.Size(120, 23);
            this.numMinStock.TabIndex = 11;
            this.numMinStock.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnAddMaterial
            // 
            this.btnAddMaterial.BackColor = System.Drawing.Color.White;
            this.btnAddMaterial.Location = new System.Drawing.Point(15, 110);
            this.btnAddMaterial.Name = "btnAddMaterial";
            this.btnAddMaterial.Size = new System.Drawing.Size(100, 35);
            this.btnAddMaterial.TabIndex = 12;
            this.btnAddMaterial.Text = "Добавить";
            this.btnAddMaterial.UseVisualStyleBackColor = false;
            this.btnAddMaterial.Click += new System.EventHandler(this.btnAddMaterial_Click);
            // 
            // btnDeleteMaterial
            // 
            this.btnDeleteMaterial.BackColor = System.Drawing.Color.White;
            this.btnDeleteMaterial.Location = new System.Drawing.Point(125, 110);
            this.btnDeleteMaterial.Name = "btnDeleteMaterial";
            this.btnDeleteMaterial.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteMaterial.TabIndex = 13;
            this.btnDeleteMaterial.Text = "Удалить";
            this.btnDeleteMaterial.UseVisualStyleBackColor = false;
            this.btnDeleteMaterial.Click += new System.EventHandler(this.btnDeleteMaterial_Click);
            // 
            // btnCheckStock
            // 
            this.btnCheckStock.BackColor = System.Drawing.Color.White;
            this.btnCheckStock.Location = new System.Drawing.Point(235, 110);
            this.btnCheckStock.Name = "btnCheckStock";
            this.btnCheckStock.Size = new System.Drawing.Size(150, 35);
            this.btnCheckStock.TabIndex = 14;
            this.btnCheckStock.Text = "Проверить запас";
            this.btnCheckStock.UseVisualStyleBackColor = false;
            this.btnCheckStock.Click += new System.EventHandler(this.btnCheckStock_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(400, 110);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 35);
            this.btnRefresh.TabIndex = 15;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(540, 110);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // MaterialsForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.groupBoxAdd);
            this.Controls.Add(this.dataGridViewMaterials);
            this.Name = "MaterialsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Материалы";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterials)).EndInit();
            this.groupBoxAdd.ResumeLayout(false);
            this.groupBoxAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCurrentStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.DataGridView dataGridViewMaterials;
        private System.Windows.Forms.GroupBox groupBoxAdd;
        private System.Windows.Forms.Label lblType, lblName, lblSupplier, lblCost, lblCurrent, lblMin;
        private System.Windows.Forms.ComboBox cmbMaterialType, cmbSupplier;
        private System.Windows.Forms.TextBox txtMaterialName;
        private System.Windows.Forms.NumericUpDown numCost, numCurrentStock, numMinStock;
        private System.Windows.Forms.Button btnAddMaterial, btnDeleteMaterial, btnCheckStock, btnRefresh, btnClose;
    }
}
