namespace CleanPlanetPartners
{
    partial class RatingHistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RatingHistoryForm));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblCurrentRating = new System.Windows.Forms.Label();
            this.panelRatingDisplay = new System.Windows.Forms.Panel();
            this.lblPartnerName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.dataGridViewRatingHistory = new System.Windows.Forms.DataGridView();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.numNewRating = new System.Windows.Forms.NumericUpDown();
            this.lblNewRating = new System.Windows.Forms.Label();
            this.btnUpdateRating = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRatingHistory)).BeginInit();
            this.panelControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNewRating)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblCurrentRating);
            this.panelHeader.Controls.Add(this.panelRatingDisplay);
            this.panelHeader.Controls.Add(this.lblPartnerName);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.pictureBoxLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // lblCurrentRating
            // 
            this.lblCurrentRating.AutoSize = true;
            this.lblCurrentRating.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentRating.Location = new System.Drawing.Point(300, 60);
            this.lblCurrentRating.Name = "lblCurrentRating";
            this.lblCurrentRating.Size = new System.Drawing.Size(130, 18);
            this.lblCurrentRating.TabIndex = 4;
            this.lblCurrentRating.Text = "Текущий рейтинг:";
            // 
            // panelRatingDisplay
            // 
            this.panelRatingDisplay.Location = new System.Drawing.Point(450, 55);
            this.panelRatingDisplay.Name = "panelRatingDisplay";
            this.panelRatingDisplay.Size = new System.Drawing.Size(125, 25);
            this.panelRatingDisplay.TabIndex = 3;
            // 
            // lblPartnerName
            // 
            this.lblPartnerName.AutoSize = true;
            this.lblPartnerName.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.lblPartnerName.Location = new System.Drawing.Point(80, 60);
            this.lblPartnerName.Name = "lblPartnerName";
            this.lblPartnerName.Size = new System.Drawing.Size(122, 18);
            this.lblPartnerName.TabIndex = 2;
            this.lblPartnerName.Text = "Имя партнера: ...";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(80, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(146, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "История рейтинга";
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
            // dataGridViewRatingHistory
            // 
            this.dataGridViewRatingHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewRatingHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRatingHistory.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewRatingHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRatingHistory.Location = new System.Drawing.Point(12, 106);
            this.dataGridViewRatingHistory.Name = "dataGridViewRatingHistory";
            this.dataGridViewRatingHistory.ReadOnly = true;
            this.dataGridViewRatingHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRatingHistory.Size = new System.Drawing.Size(876, 300);
            this.dataGridViewRatingHistory.TabIndex = 1;
            this.dataGridViewRatingHistory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridViewRatingHistory_DataBindingComplete);
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.White;
            this.panelControls.Controls.Add(this.cmbEmployee);
            this.panelControls.Controls.Add(this.lblEmployee);
            this.panelControls.Controls.Add(this.btnRefresh);
            this.panelControls.Controls.Add(this.txtReason);
            this.panelControls.Controls.Add(this.lblReason);
            this.panelControls.Controls.Add(this.numNewRating);
            this.panelControls.Controls.Add(this.lblNewRating);
            this.panelControls.Controls.Add(this.btnUpdateRating);
            this.panelControls.Controls.Add(this.btnClose);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 412);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(900, 150);
            this.panelControls.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(678, 100);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 40);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(300, 40);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(300, 100);
            this.txtReason.TabIndex = 5;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.lblReason.Location = new System.Drawing.Point(300, 20);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(54, 16);
            this.lblReason.TabIndex = 4;
            this.lblReason.Text = "Причина:";
            // 
            // numNewRating
            // 
            this.numNewRating.DecimalPlaces = 2;
            this.numNewRating.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.numNewRating.Location = new System.Drawing.Point(120, 70);
            this.numNewRating.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numNewRating.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNewRating.Name = "numNewRating";
            this.numNewRating.Size = new System.Drawing.Size(80, 21);
            this.numNewRating.TabIndex = 3;
            this.numNewRating.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numNewRating.ValueChanged += new System.EventHandler(this.numNewRating_ValueChanged);
            // 
            // lblNewRating
            // 
            this.lblNewRating.AutoSize = true;
            this.lblNewRating.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.lblNewRating.Location = new System.Drawing.Point(20, 72);
            this.lblNewRating.Name = "lblNewRating";
            this.lblNewRating.Size = new System.Drawing.Size(94, 16);
            this.lblNewRating.TabIndex = 2;
            this.lblNewRating.Text = "Новый рейтинг:";
            // 
            // btnUpdateRating
            // 
            this.btnUpdateRating.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdateRating.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnUpdateRating.FlatAppearance.BorderSize = 0;
            this.btnUpdateRating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateRating.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnUpdateRating.ForeColor = System.Drawing.Color.White;
            this.btnUpdateRating.Location = new System.Drawing.Point(784, 100);
            this.btnUpdateRating.Name = "btnUpdateRating";
            this.btnUpdateRating.Size = new System.Drawing.Size(100, 40);
            this.btnUpdateRating.TabIndex = 1;
            this.btnUpdateRating.Text = "Обновить рейтинг";
            this.btnUpdateRating.UseVisualStyleBackColor = false;
            this.btnUpdateRating.Click += new System.EventHandler(this.btnUpdateRating_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(784, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 40);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(120, 30);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(150, 24);
            this.cmbEmployee.TabIndex = 8;
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Font = new System.Drawing.Font("Franklin Gothic Medium", 9F);
            this.lblEmployee.Location = new System.Drawing.Point(20, 33);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(75, 16);
            this.lblEmployee.TabIndex = 7;
            this.lblEmployee.Text = "Сотрудник:";
            // 
            // RatingHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 562);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.dataGridViewRatingHistory);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(916, 601);
            this.Name = "RatingHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "История рейтинга - Чистая Планета";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRatingHistory)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNewRating)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.DataGridView dataGridViewRatingHistory;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblPartnerName;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.NumericUpDown numNewRating;
        private System.Windows.Forms.Label lblNewRating;
        private System.Windows.Forms.Button btnUpdateRating;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblCurrentRating;
        private System.Windows.Forms.Panel panelRatingDisplay;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblEmployee;
    }
}