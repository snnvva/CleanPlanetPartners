namespace CleanPlanetPartners
{
    partial class ServicesForm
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
            this.dataGridViewServices = new System.Windows.Forms.DataGridView();
            this.groupBoxService = new System.Windows.Forms.GroupBox();
            this.lblServiceName = new System.Windows.Forms.Label();
            this.txtServiceName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtServiceDescription = new System.Windows.Forms.TextBox();
            this.lblMinPrice = new System.Windows.Forms.Label();
            this.numMinPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddService = new System.Windows.Forms.Button();
            this.btnDeleteService = new System.Windows.Forms.Button();
            this.btnCalculateCost = new System.Windows.Forms.Button();
            this.btnCalculateAll = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServices)).BeginInit();
            this.groupBoxService.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinPrice)).BeginInit();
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
            this.panelHeader.Size = new System.Drawing.Size(964, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Franklin Gothic Medium", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(68, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Услуги";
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
            // dataGridViewServices
            // 
            this.dataGridViewServices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewServices.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewServices.Location = new System.Drawing.Point(12, 240);
            this.dataGridViewServices.Name = "dataGridViewServices";
            this.dataGridViewServices.ReadOnly = true;
            this.dataGridViewServices.RowHeadersVisible = false;
            this.dataGridViewServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewServices.Size = new System.Drawing.Size(860, 320);
            this.dataGridViewServices.TabIndex = 2;
            this.dataGridViewServices.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewServices_CellDoubleClick);
            // 
            // groupBoxService
            // 
            this.groupBoxService.BackColor = System.Drawing.Color.LightCyan;
            this.groupBoxService.Controls.Add(this.lblServiceName);
            this.groupBoxService.Controls.Add(this.txtServiceName);
            this.groupBoxService.Controls.Add(this.lblDescription);
            this.groupBoxService.Controls.Add(this.txtServiceDescription);
            this.groupBoxService.Controls.Add(this.lblMinPrice);
            this.groupBoxService.Controls.Add(this.numMinPrice);
            this.groupBoxService.Controls.Add(this.btnAddService);
            this.groupBoxService.Controls.Add(this.btnDeleteService);
            this.groupBoxService.Controls.Add(this.btnCalculateCost);
            this.groupBoxService.Controls.Add(this.btnCalculateAll);
            this.groupBoxService.Controls.Add(this.btnClose);
            this.groupBoxService.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.groupBoxService.Location = new System.Drawing.Point(12, 80);
            this.groupBoxService.Name = "groupBoxService";
            this.groupBoxService.Size = new System.Drawing.Size(860, 150);
            this.groupBoxService.TabIndex = 1;
            this.groupBoxService.TabStop = false;
            this.groupBoxService.Text = "Добавление и управление услугами";
            // 
            // lblServiceName
            // 
            this.lblServiceName.Location = new System.Drawing.Point(20, 30);
            this.lblServiceName.Name = "lblServiceName";
            this.lblServiceName.Size = new System.Drawing.Size(116, 23);
            this.lblServiceName.TabIndex = 0;
            this.lblServiceName.Text = "Наименование:";
            // 
            // txtServiceName
            // 
            this.txtServiceName.Location = new System.Drawing.Point(140, 28);
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Size = new System.Drawing.Size(200, 23);
            this.txtServiceName.TabIndex = 1;
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(346, 30);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(83, 23);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Описание:";
            // 
            // txtServiceDescription
            // 
            this.txtServiceDescription.Location = new System.Drawing.Point(435, 27);
            this.txtServiceDescription.Name = "txtServiceDescription";
            this.txtServiceDescription.Size = new System.Drawing.Size(197, 23);
            this.txtServiceDescription.TabIndex = 3;
            // 
            // lblMinPrice
            // 
            this.lblMinPrice.Location = new System.Drawing.Point(648, 30);
            this.lblMinPrice.Name = "lblMinPrice";
            this.lblMinPrice.Size = new System.Drawing.Size(79, 23);
            this.lblMinPrice.TabIndex = 4;
            this.lblMinPrice.Text = "Мин. цена:";
            // 
            // numMinPrice
            // 
            this.numMinPrice.DecimalPlaces = 2;
            this.numMinPrice.Location = new System.Drawing.Point(733, 27);
            this.numMinPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numMinPrice.Name = "numMinPrice";
            this.numMinPrice.Size = new System.Drawing.Size(100, 23);
            this.numMinPrice.TabIndex = 5;
            // 
            // btnAddService
            // 
            this.btnAddService.BackColor = System.Drawing.Color.White;
            this.btnAddService.Location = new System.Drawing.Point(20, 80);
            this.btnAddService.Name = "btnAddService";
            this.btnAddService.Size = new System.Drawing.Size(100, 35);
            this.btnAddService.TabIndex = 6;
            this.btnAddService.Text = "Добавить";
            this.btnAddService.UseVisualStyleBackColor = false;
            this.btnAddService.Click += new System.EventHandler(this.btnAddService_Click);
            // 
            // btnDeleteService
            // 
            this.btnDeleteService.BackColor = System.Drawing.Color.White;
            this.btnDeleteService.Location = new System.Drawing.Point(130, 80);
            this.btnDeleteService.Name = "btnDeleteService";
            this.btnDeleteService.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteService.TabIndex = 7;
            this.btnDeleteService.Text = "Удалить";
            this.btnDeleteService.UseVisualStyleBackColor = false;
            this.btnDeleteService.Click += new System.EventHandler(this.btnDeleteService_Click);
            // 
            // btnCalculateCost
            // 
            this.btnCalculateCost.BackColor = System.Drawing.Color.White;
            this.btnCalculateCost.Location = new System.Drawing.Point(250, 80);
            this.btnCalculateCost.Name = "btnCalculateCost";
            this.btnCalculateCost.Size = new System.Drawing.Size(200, 35);
            this.btnCalculateCost.TabIndex = 8;
            this.btnCalculateCost.Text = "Рассчитать себестоимость";
            this.btnCalculateCost.UseVisualStyleBackColor = false;
            this.btnCalculateCost.Click += new System.EventHandler(this.btnCalculateCost_Click);
            // 
            // btnCalculateAll
            // 
            this.btnCalculateAll.BackColor = System.Drawing.Color.White;
            this.btnCalculateAll.Location = new System.Drawing.Point(470, 80);
            this.btnCalculateAll.Name = "btnCalculateAll";
            this.btnCalculateAll.Size = new System.Drawing.Size(150, 35);
            this.btnCalculateAll.TabIndex = 9;
            this.btnCalculateAll.Text = "Рассчитать все";
            this.btnCalculateAll.UseVisualStyleBackColor = false;
            this.btnCalculateAll.Click += new System.EventHandler(this.btnCalculateAll_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(640, 80);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ServicesForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(964, 581);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.groupBoxService);
            this.Controls.Add(this.dataGridViewServices);
            this.Name = "ServicesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Услуги";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServices)).EndInit();
            this.groupBoxService.ResumeLayout(false);
            this.groupBoxService.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinPrice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.DataGridView dataGridViewServices;
        private System.Windows.Forms.GroupBox groupBoxService;
        private System.Windows.Forms.Label lblServiceName, lblDescription, lblMinPrice;
        private System.Windows.Forms.TextBox txtServiceName, txtServiceDescription;
        private System.Windows.Forms.NumericUpDown numMinPrice;
        private System.Windows.Forms.Button btnAddService, btnDeleteService, btnCalculateCost, btnCalculateAll, btnClose;
    }
}
