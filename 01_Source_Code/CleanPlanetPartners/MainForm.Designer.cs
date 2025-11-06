namespace CleanPlanetPartners
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnSupplies = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnMaterials = new System.Windows.Forms.Button();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnCalculateMaterial = new System.Windows.Forms.Button();
            this.btnRatingHistory = new System.Windows.Forms.Button();
            this.btnViewServiceHistory = new System.Windows.Forms.Button();
            this.btnEditPartner = new System.Windows.Forms.Button();
            this.btnAddPartner = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.flowLayoutPanelPartners = new System.Windows.Forms.FlowLayoutPanel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.panelControls.SuspendLayout();
            this.statusStrip.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(1264, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Franklin Gothic Medium", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(543, 28);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Управление партнерской сетью \"Чистая Планета\"";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 10);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            this.pictureBoxLogo.Click += new System.EventHandler(this.pictureBoxLogo_Click);
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.White;
            this.panelControls.Controls.Add(this.btnSupplies);
            this.panelControls.Controls.Add(this.btnRefresh);
            this.panelControls.Controls.Add(this.btnMaterials);
            this.panelControls.Controls.Add(this.btnOrders);
            this.panelControls.Controls.Add(this.btnServices);
            this.panelControls.Controls.Add(this.btnCalculateMaterial);
            this.panelControls.Controls.Add(this.btnRatingHistory);
            this.panelControls.Controls.Add(this.btnViewServiceHistory);
            this.panelControls.Controls.Add(this.btnEditPartner);
            this.panelControls.Controls.Add(this.btnAddPartner);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 514);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(1264, 70);
            this.panelControls.TabIndex = 2;
            // 
            // btnSupplies
            // 
            this.btnSupplies.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupplies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnSupplies.FlatAppearance.BorderSize = 0;
            this.btnSupplies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplies.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnSupplies.ForeColor = System.Drawing.Color.White;
            this.btnSupplies.Location = new System.Drawing.Point(726, 15);
            this.btnSupplies.Name = "btnSupplies";
            this.btnSupplies.Size = new System.Drawing.Size(100, 40);
            this.btnSupplies.TabIndex = 9;
            this.btnSupplies.Text = "Поставки";
            this.btnSupplies.UseVisualStyleBackColor = false;
            this.btnSupplies.Click += new System.EventHandler(this.btnSupplies_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1150, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 40);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnMaterials
            // 
            this.btnMaterials.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnMaterials.FlatAppearance.BorderSize = 0;
            this.btnMaterials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaterials.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnMaterials.ForeColor = System.Drawing.Color.White;
            this.btnMaterials.Location = new System.Drawing.Point(1044, 15);
            this.btnMaterials.Name = "btnMaterials";
            this.btnMaterials.Size = new System.Drawing.Size(100, 40);
            this.btnMaterials.TabIndex = 7;
            this.btnMaterials.Text = "Материалы";
            this.btnMaterials.UseVisualStyleBackColor = false;
            this.btnMaterials.Click += new System.EventHandler(this.btnMaterials_Click);
            // 
            // btnOrders
            // 
            this.btnOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnOrders.FlatAppearance.BorderSize = 0;
            this.btnOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrders.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnOrders.ForeColor = System.Drawing.Color.White;
            this.btnOrders.Location = new System.Drawing.Point(938, 15);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(100, 40);
            this.btnOrders.TabIndex = 6;
            this.btnOrders.Text = "Заказы";
            this.btnOrders.UseVisualStyleBackColor = false;
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);
            // 
            // btnServices
            // 
            this.btnServices.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnServices.FlatAppearance.BorderSize = 0;
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.Location = new System.Drawing.Point(832, 15);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(100, 40);
            this.btnServices.TabIndex = 5;
            this.btnServices.Text = "Услуги";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnCalculateMaterial
            // 
            this.btnCalculateMaterial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnCalculateMaterial.FlatAppearance.BorderSize = 0;
            this.btnCalculateMaterial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateMaterial.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnCalculateMaterial.ForeColor = System.Drawing.Color.White;
            this.btnCalculateMaterial.Location = new System.Drawing.Point(506, 15);
            this.btnCalculateMaterial.Name = "btnCalculateMaterial";
            this.btnCalculateMaterial.Size = new System.Drawing.Size(150, 40);
            this.btnCalculateMaterial.TabIndex = 4;
            this.btnCalculateMaterial.Text = "Расчет материалов";
            this.btnCalculateMaterial.UseVisualStyleBackColor = false;
            this.btnCalculateMaterial.Click += new System.EventHandler(this.btnCalculateMaterial_Click);
            // 
            // btnRatingHistory
            // 
            this.btnRatingHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnRatingHistory.FlatAppearance.BorderSize = 0;
            this.btnRatingHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRatingHistory.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnRatingHistory.ForeColor = System.Drawing.Color.White;
            this.btnRatingHistory.Location = new System.Drawing.Point(350, 15);
            this.btnRatingHistory.Name = "btnRatingHistory";
            this.btnRatingHistory.Size = new System.Drawing.Size(150, 40);
            this.btnRatingHistory.TabIndex = 3;
            this.btnRatingHistory.Text = "История рейтинга";
            this.btnRatingHistory.UseVisualStyleBackColor = false;
            this.btnRatingHistory.Click += new System.EventHandler(this.btnRatingHistory_Click);
            // 
            // btnViewServiceHistory
            // 
            this.btnViewServiceHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnViewServiceHistory.FlatAppearance.BorderSize = 0;
            this.btnViewServiceHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewServiceHistory.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnViewServiceHistory.ForeColor = System.Drawing.Color.White;
            this.btnViewServiceHistory.Location = new System.Drawing.Point(205, 15);
            this.btnViewServiceHistory.Name = "btnViewServiceHistory";
            this.btnViewServiceHistory.Size = new System.Drawing.Size(139, 40);
            this.btnViewServiceHistory.TabIndex = 2;
            this.btnViewServiceHistory.Text = "История услуг";
            this.btnViewServiceHistory.UseVisualStyleBackColor = false;
            this.btnViewServiceHistory.Click += new System.EventHandler(this.btnViewServiceHistory_Click);
            // 
            // btnEditPartner
            // 
            this.btnEditPartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnEditPartner.FlatAppearance.BorderSize = 0;
            this.btnEditPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditPartner.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnEditPartner.ForeColor = System.Drawing.Color.White;
            this.btnEditPartner.Location = new System.Drawing.Point(98, 15);
            this.btnEditPartner.Name = "btnEditPartner";
            this.btnEditPartner.Size = new System.Drawing.Size(101, 40);
            this.btnEditPartner.TabIndex = 1;
            this.btnEditPartner.Text = "Редактировать";
            this.btnEditPartner.UseVisualStyleBackColor = false;
            this.btnEditPartner.Click += new System.EventHandler(this.btnEditPartner_Click);
            // 
            // btnAddPartner
            // 
            this.btnAddPartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnAddPartner.FlatAppearance.BorderSize = 0;
            this.btnAddPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPartner.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnAddPartner.ForeColor = System.Drawing.Color.White;
            this.btnAddPartner.Location = new System.Drawing.Point(12, 15);
            this.btnAddPartner.Name = "btnAddPartner";
            this.btnAddPartner.Size = new System.Drawing.Size(80, 40);
            this.btnAddPartner.TabIndex = 0;
            this.btnAddPartner.Text = "Добавить";
            this.btnAddPartner.UseVisualStyleBackColor = false;
            this.btnAddPartner.Click += new System.EventHandler(this.btnAddPartner_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 492);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1264, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(210, 17);
            this.toolStripStatusLabel.Text = "Готово к работе. Выберите действие.";
            // 
            // flowLayoutPanelPartners
            // 
            this.flowLayoutPanelPartners.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelPartners.AutoScroll = true;
            this.flowLayoutPanelPartners.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.flowLayoutPanelPartners.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelPartners.Location = new System.Drawing.Point(12, 86);
            this.flowLayoutPanelPartners.Name = "flowLayoutPanelPartners";
            this.flowLayoutPanelPartners.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanelPartners.Size = new System.Drawing.Size(1240, 400);
            this.flowLayoutPanelPartners.TabIndex = 4;
            this.flowLayoutPanelPartners.WrapContents = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1264, 584);
            this.Controls.Add(this.flowLayoutPanelPartners);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1280, 623);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Чистая Планета - Управление партнерами";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnAddPartner;
        private System.Windows.Forms.Button btnEditPartner;
        private System.Windows.Forms.Button btnViewServiceHistory;
        private System.Windows.Forms.Button btnRatingHistory;
        private System.Windows.Forms.Button btnCalculateMaterial;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnMaterials;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelPartners;
        private System.Windows.Forms.Button btnSupplies;
    }
}