namespace CleanPlanetPartners
{
    partial class PartnerDashboardForm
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
            this.groupBoxPartnerInfo = new System.Windows.Forms.GroupBox();
            this.lblContactInfo = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblPartnerName = new System.Windows.Forms.Label();
            this.groupBoxStatistics = new System.Windows.Forms.GroupBox();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalServices = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRatingHistory = new System.Windows.Forms.Button();
            this.btnServiceHistory = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.groupBoxPartnerInfo.SuspendLayout();
            this.groupBoxStatistics.SuspendLayout();
            this.panelControls.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(600, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(80, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(143, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Личный кабинет";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 10);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            // 
            // groupBoxPartnerInfo
            // 
            this.groupBoxPartnerInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxPartnerInfo.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxPartnerInfo.Controls.Add(this.lblContactInfo);
            this.groupBoxPartnerInfo.Controls.Add(this.lblRating);
            this.groupBoxPartnerInfo.Controls.Add(this.lblPartnerName);
            this.groupBoxPartnerInfo.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxPartnerInfo.Location = new System.Drawing.Point(12, 86);
            this.groupBoxPartnerInfo.Name = "groupBoxPartnerInfo";
            this.groupBoxPartnerInfo.Size = new System.Drawing.Size(576, 100);
            this.groupBoxPartnerInfo.TabIndex = 1;
            this.groupBoxPartnerInfo.TabStop = false;
            this.groupBoxPartnerInfo.Text = "Информация о партнере";
            // 
            // lblContactInfo
            // 
            this.lblContactInfo.AutoSize = true;
            this.lblContactInfo.Location = new System.Drawing.Point(20, 70);
            this.lblContactInfo.Name = "lblContactInfo";
            this.lblContactInfo.Size = new System.Drawing.Size(0, 17);
            this.lblContactInfo.TabIndex = 2;
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(20, 45);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(0, 17);
            this.lblRating.TabIndex = 1;
            // 
            // lblPartnerName
            // 
            this.lblPartnerName.AutoSize = true;
            this.lblPartnerName.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.lblPartnerName.Location = new System.Drawing.Point(20, 20);
            this.lblPartnerName.Name = "lblPartnerName";
            this.lblPartnerName.Size = new System.Drawing.Size(0, 18);
            this.lblPartnerName.TabIndex = 0;
            // 
            // groupBoxStatistics
            // 
            this.groupBoxStatistics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStatistics.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxStatistics.Controls.Add(this.lblTotalOrders);
            this.groupBoxStatistics.Controls.Add(this.lblTotalRevenue);
            this.groupBoxStatistics.Controls.Add(this.lblTotalServices);
            this.groupBoxStatistics.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxStatistics.Location = new System.Drawing.Point(12, 192);
            this.groupBoxStatistics.Name = "groupBoxStatistics";
            this.groupBoxStatistics.Size = new System.Drawing.Size(576, 80);
            this.groupBoxStatistics.TabIndex = 2;
            this.groupBoxStatistics.TabStop = false;
            this.groupBoxStatistics.Text = "Статистика";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Location = new System.Drawing.Point(400, 30);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(0, 17);
            this.lblTotalOrders.TabIndex = 2;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(200, 30);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(0, 17);
            this.lblTotalRevenue.TabIndex = 1;
            // 
            // lblTotalServices
            // 
            this.lblTotalServices.AutoSize = true;
            this.lblTotalServices.Location = new System.Drawing.Point(20, 30);
            this.lblTotalServices.Name = "lblTotalServices";
            this.lblTotalServices.Size = new System.Drawing.Size(0, 17);
            this.lblTotalServices.TabIndex = 0;
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.White;
            this.panelControls.Controls.Add(this.btnClose);
            this.panelControls.Controls.Add(this.btnRatingHistory);
            this.panelControls.Controls.Add(this.btnServiceHistory);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 288);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(600, 70);
            this.panelControls.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(488, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 40);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRatingHistory
            // 
            this.btnRatingHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnRatingHistory.FlatAppearance.BorderSize = 0;
            this.btnRatingHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRatingHistory.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnRatingHistory.ForeColor = System.Drawing.Color.White;
            this.btnRatingHistory.Location = new System.Drawing.Point(150, 15);
            this.btnRatingHistory.Name = "btnRatingHistory";
            this.btnRatingHistory.Size = new System.Drawing.Size(120, 40);
            this.btnRatingHistory.TabIndex = 1;
            this.btnRatingHistory.Text = "История рейтинга";
            this.btnRatingHistory.UseVisualStyleBackColor = false;
            this.btnRatingHistory.Click += new System.EventHandler(this.btnRatingHistory_Click);
            // 
            // btnServiceHistory
            // 
            this.btnServiceHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnServiceHistory.FlatAppearance.BorderSize = 0;
            this.btnServiceHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceHistory.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnServiceHistory.ForeColor = System.Drawing.Color.White;
            this.btnServiceHistory.Location = new System.Drawing.Point(12, 15);
            this.btnServiceHistory.Name = "btnServiceHistory";
            this.btnServiceHistory.Size = new System.Drawing.Size(120, 40);
            this.btnServiceHistory.TabIndex = 0;
            this.btnServiceHistory.Text = "История услуг";
            this.btnServiceHistory.UseVisualStyleBackColor = false;
            this.btnServiceHistory.Click += new System.EventHandler(this.btnServiceHistory_Click);
            // 
            // PartnerDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 358);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.groupBoxStatistics);
            this.Controls.Add(this.groupBoxPartnerInfo);
            this.Controls.Add(this.panelHeader);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PartnerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Личный кабинет партнера";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.groupBoxPartnerInfo.ResumeLayout(false);
            this.groupBoxPartnerInfo.PerformLayout();
            this.groupBoxStatistics.ResumeLayout(false);
            this.groupBoxStatistics.PerformLayout();
            this.panelControls.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.GroupBox groupBoxPartnerInfo;
        private System.Windows.Forms.Label lblContactInfo;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblPartnerName;
        private System.Windows.Forms.GroupBox groupBoxStatistics;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTotalServices;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRatingHistory;
        private System.Windows.Forms.Button btnServiceHistory;
    }
}