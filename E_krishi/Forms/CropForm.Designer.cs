namespace E_krishi.Forms
{
    partial class CropForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCropName = new System.Windows.Forms.Label();
            this.cmbCropName = new System.Windows.Forms.ComboBox();
            this.lblSeason = new System.Windows.Forms.Label();
            this.cmbSeason = new System.Windows.Forms.ComboBox();
            this.lblLandArea = new System.Windows.Forms.Label();
            this.txtLandArea = new System.Windows.Forms.TextBox();
            this.btnSuggest = new System.Windows.Forms.Button();
            this.lblSeedType = new System.Windows.Forms.Label();
            this.txtSeedType = new System.Windows.Forms.TextBox();
            this.lblTips = new System.Windows.Forms.Label();
            this.txtTips = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdateCrop = new System.Windows.Forms.Button();
            this.btnDeleteCrop = new System.Windows.Forms.Button();
            this.dataGridViewCrops = new System.Windows.Forms.DataGridView();
            this.labelYield = new System.Windows.Forms.Label();
            this.txtYield = new System.Windows.Forms.TextBox();
            this.labelCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.labelDate = new System.Windows.Forms.Label();
            this.dtEntryDate = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCrops)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCropName
            // 
            this.lblCropName.AutoSize = true;
            this.lblCropName.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCropName.Location = new System.Drawing.Point(12, 27);
            this.lblCropName.Name = "lblCropName";
            this.lblCropName.Size = new System.Drawing.Size(130, 28);
            this.lblCropName.TabIndex = 0;
            this.lblCropName.Text = "ফসলের নাম :";
            // 
            // cmbCropName
            // 
            this.cmbCropName.BackColor = System.Drawing.SystemColors.Info;
            this.cmbCropName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCropName.FormattingEnabled = true;
            this.cmbCropName.Items.AddRange(new object[] {
            "ধান",
            "পাট",
            "গম",
            "ভুট্টা"});
            this.cmbCropName.Location = new System.Drawing.Point(148, 27);
            this.cmbCropName.Name = "cmbCropName";
            this.cmbCropName.Size = new System.Drawing.Size(180, 28);
            this.cmbCropName.TabIndex = 1;
            // 
            // lblSeason
            // 
            this.lblSeason.AutoSize = true;
            this.lblSeason.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeason.Location = new System.Drawing.Point(60, 79);
            this.lblSeason.Name = "lblSeason";
            this.lblSeason.Size = new System.Drawing.Size(82, 28);
            this.lblSeason.TabIndex = 2;
            this.lblSeason.Text = "মৌসুম :";
            // 
            // cmbSeason
            // 
            this.cmbSeason.BackColor = System.Drawing.SystemColors.Info;
            this.cmbSeason.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSeason.FormattingEnabled = true;
            this.cmbSeason.Items.AddRange(new object[] {
            " রবি",
            " খরিফ",
            " বোরো"});
            this.cmbSeason.Location = new System.Drawing.Point(148, 79);
            this.cmbSeason.Name = "cmbSeason";
            this.cmbSeason.Size = new System.Drawing.Size(180, 28);
            this.cmbSeason.TabIndex = 3;
            // 
            // lblLandArea
            // 
            this.lblLandArea.AutoSize = true;
            this.lblLandArea.Font = new System.Drawing.Font("Nirmala UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLandArea.Location = new System.Drawing.Point(12, 138);
            this.lblLandArea.Name = "lblLandArea";
            this.lblLandArea.Size = new System.Drawing.Size(167, 23);
            this.lblLandArea.TabIndex = 4;
            this.lblLandArea.Text = "জমির পরিমাণ (একর)";
            // 
            // txtLandArea
            // 
            this.txtLandArea.BackColor = System.Drawing.SystemColors.Info;
            this.txtLandArea.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLandArea.Location = new System.Drawing.Point(185, 133);
            this.txtLandArea.Name = "txtLandArea";
            this.txtLandArea.Size = new System.Drawing.Size(143, 30);
            this.txtLandArea.TabIndex = 5;
            // 
            // btnSuggest
            // 
            this.btnSuggest.BackColor = System.Drawing.Color.MistyRose;
            this.btnSuggest.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuggest.Location = new System.Drawing.Point(84, 431);
            this.btnSuggest.Name = "btnSuggest";
            this.btnSuggest.Size = new System.Drawing.Size(170, 44);
            this.btnSuggest.TabIndex = 6;
            this.btnSuggest.Text = "পরামর্শ দেখুন";
            this.btnSuggest.UseVisualStyleBackColor = false;
            this.btnSuggest.Click += new System.EventHandler(this.btnSuggest_Click);
            // 
            // lblSeedType
            // 
            this.lblSeedType.AutoSize = true;
            this.lblSeedType.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeedType.Location = new System.Drawing.Point(447, 48);
            this.lblSeedType.Name = "lblSeedType";
            this.lblSeedType.Size = new System.Drawing.Size(123, 28);
            this.lblSeedType.TabIndex = 7;
            this.lblSeedType.Text = "বীজের ধরন :";
            // 
            // txtSeedType
            // 
            this.txtSeedType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSeedType.Location = new System.Drawing.Point(577, 46);
            this.txtSeedType.Name = "txtSeedType";
            this.txtSeedType.ReadOnly = true;
            this.txtSeedType.Size = new System.Drawing.Size(302, 30);
            this.txtSeedType.TabIndex = 8;
            this.txtSeedType.TextChanged += new System.EventHandler(this.txtSeedType_TextChanged);
            // 
            // lblTips
            // 
            this.lblTips.AutoSize = true;
            this.lblTips.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTips.Location = new System.Drawing.Point(463, 109);
            this.lblTips.Name = "lblTips";
            this.lblTips.Size = new System.Drawing.Size(87, 28);
            this.lblTips.TabIndex = 9;
            this.lblTips.Text = "পরামর্শ :";
            // 
            // txtTips
            // 
            this.txtTips.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTips.Location = new System.Drawing.Point(577, 106);
            this.txtTips.Multiline = true;
            this.txtTips.Name = "txtTips";
            this.txtTips.Size = new System.Drawing.Size(263, 100);
            this.txtTips.TabIndex = 10;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSave.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(452, 515);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(167, 51);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "সংরক্ষণ করুন";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdateCrop
            // 
            this.btnUpdateCrop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnUpdateCrop.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCrop.Location = new System.Drawing.Point(858, 515);
            this.btnUpdateCrop.Name = "btnUpdateCrop";
            this.btnUpdateCrop.Size = new System.Drawing.Size(187, 51);
            this.btnUpdateCrop.TabIndex = 12;
            this.btnUpdateCrop.Text = "আপডেট করুন";
            this.btnUpdateCrop.UseVisualStyleBackColor = false;
            this.btnUpdateCrop.Click += new System.EventHandler(this.btnUpdateCrop_Click);
            // 
            // btnDeleteCrop
            // 
            this.btnDeleteCrop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDeleteCrop.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCrop.Location = new System.Drawing.Point(647, 515);
            this.btnDeleteCrop.Name = "btnDeleteCrop";
            this.btnDeleteCrop.Size = new System.Drawing.Size(182, 51);
            this.btnDeleteCrop.TabIndex = 13;
            this.btnDeleteCrop.Text = "মুছে ফেলুন";
            this.btnDeleteCrop.UseVisualStyleBackColor = false;
            this.btnDeleteCrop.Click += new System.EventHandler(this.btnDeleteCrop_Click);
            // 
            // dataGridViewCrops
            // 
            this.dataGridViewCrops.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewCrops.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCrops.Location = new System.Drawing.Point(452, 280);
            this.dataGridViewCrops.Name = "dataGridViewCrops";
            this.dataGridViewCrops.RowHeadersWidth = 51;
            this.dataGridViewCrops.RowTemplate.Height = 24;
            this.dataGridViewCrops.Size = new System.Drawing.Size(593, 219);
            this.dataGridViewCrops.TabIndex = 14;
            this.dataGridViewCrops.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCrops_CellClick);
            // 
            // labelYield
            // 
            this.labelYield.AutoSize = true;
            this.labelYield.Font = new System.Drawing.Font("Nirmala UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelYield.Location = new System.Drawing.Point(8, 209);
            this.labelYield.Name = "labelYield";
            this.labelYield.Size = new System.Drawing.Size(201, 23);
            this.labelYield.TabIndex = 15;
            this.labelYield.Text = "আনুমানিক ফলন (কেজি):";
            // 
            // txtYield
            // 
            this.txtYield.BackColor = System.Drawing.SystemColors.Info;
            this.txtYield.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYield.Location = new System.Drawing.Point(215, 211);
            this.txtYield.Name = "txtYield";
            this.txtYield.Size = new System.Drawing.Size(113, 27);
            this.txtYield.TabIndex = 16;
            // 
            // labelCost
            // 
            this.labelCost.AutoSize = true;
            this.labelCost.Font = new System.Drawing.Font("Nirmala UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCost.Location = new System.Drawing.Point(46, 267);
            this.labelCost.Name = "labelCost";
            this.labelCost.Size = new System.Drawing.Size(163, 23);
            this.labelCost.TabIndex = 17;
            this.labelCost.Text = "আনুমানিক খরচ (৳):";
            // 
            // txtCost
            // 
            this.txtCost.BackColor = System.Drawing.SystemColors.Info;
            this.txtCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCost.Location = new System.Drawing.Point(215, 263);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(113, 27);
            this.txtCost.TabIndex = 18;
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Nirmala UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDate.Location = new System.Drawing.Point(45, 334);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(70, 25);
            this.labelDate.TabIndex = 19;
            this.labelDate.Text = "তারিখ :";
            // 
            // dtEntryDate
            // 
            this.dtEntryDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEntryDate.CalendarMonthBackground = System.Drawing.SystemColors.Info;
            this.dtEntryDate.Location = new System.Drawing.Point(128, 337);
            this.dtEntryDate.Name = "dtEntryDate";
            this.dtEntryDate.Size = new System.Drawing.Size(200, 22);
            this.dtEntryDate.TabIndex = 20;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.lblCropName);
            this.panel1.Controls.Add(this.dtEntryDate);
            this.panel1.Controls.Add(this.cmbCropName);
            this.panel1.Controls.Add(this.labelDate);
            this.panel1.Controls.Add(this.lblSeason);
            this.panel1.Controls.Add(this.txtCost);
            this.panel1.Controls.Add(this.cmbSeason);
            this.panel1.Controls.Add(this.labelCost);
            this.panel1.Controls.Add(this.lblLandArea);
            this.panel1.Controls.Add(this.txtYield);
            this.panel1.Controls.Add(this.txtLandArea);
            this.panel1.Controls.Add(this.labelYield);
            this.panel1.Controls.Add(this.btnSuggest);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(347, 607);
            this.panel1.TabIndex = 21;
            // 
            // CropForm
            // 
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1084, 607);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridViewCrops);
            this.Controls.Add(this.btnDeleteCrop);
            this.Controls.Add(this.btnUpdateCrop);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtTips);
            this.Controls.Add(this.lblTips);
            this.Controls.Add(this.txtSeedType);
            this.Controls.Add(this.lblSeedType);
            this.Name = "CropForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CropForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCrops)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCropName;
        private System.Windows.Forms.ComboBox cmbCropName;
        private System.Windows.Forms.Label lblSeason;
        private System.Windows.Forms.ComboBox cmbSeason;
        private System.Windows.Forms.Label lblLandArea;
        private System.Windows.Forms.TextBox txtLandArea;
        private System.Windows.Forms.Button btnSuggest;
        private System.Windows.Forms.Label lblSeedType;
        private System.Windows.Forms.TextBox txtSeedType;
        private System.Windows.Forms.Label lblTips;
        private System.Windows.Forms.TextBox txtTips;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdateCrop;
        private System.Windows.Forms.Button btnDeleteCrop;
        private System.Windows.Forms.DataGridView dataGridViewCrops;
        private System.Windows.Forms.Label labelYield;
        private System.Windows.Forms.TextBox txtYield;
        private System.Windows.Forms.Label labelCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker dtEntryDate;
        private System.Windows.Forms.Panel panel1;
    }
}