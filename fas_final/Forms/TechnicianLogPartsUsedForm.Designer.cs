namespace fas_final.Forms
{
    partial class TechnicianLogPartsUsedForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblSelectJob;
        private System.Windows.Forms.ComboBox cboJobSelector;
        private System.Windows.Forms.Label lblSelectPart;
        private System.Windows.Forms.ComboBox cboPartSelector;
        private System.Windows.Forms.Label lblStockInfo;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Button btnLogStockOut;
        private System.Windows.Forms.DataGridView dgvUsageHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.btnLogStockOut = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblStockInfo = new System.Windows.Forms.Label();
            this.cboPartSelector = new System.Windows.Forms.ComboBox();
            this.lblSelectPart = new System.Windows.Forms.Label();
            this.cboJobSelector = new System.Windows.Forms.ComboBox();
            this.lblSelectJob = new System.Windows.Forms.Label();
            this.dgvUsageHistory = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsageHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblStatusBadge);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlHeader.Size = new System.Drawing.Size(950, 72);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.AutoSize = true;
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblStatusBadge.Location = new System.Drawing.Point(620, 24);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Size = new System.Drawing.Size(120, 23);
            this.lblStatusBadge.TabIndex = 2;
            this.lblStatusBadge.Text = "\u25CF Ready";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(24, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(465, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Log spare parts, refrigerant usage, and automatic inventory stock deduction for jobs";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(262, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Log Parts Used / Stock Out";
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnLogStockOut);
            this.pnlEditor.Controls.Add(this.lblTotalCost);
            this.pnlEditor.Controls.Add(this.numQuantity);
            this.pnlEditor.Controls.Add(this.lblQty);
            this.pnlEditor.Controls.Add(this.lblStockInfo);
            this.pnlEditor.Controls.Add(this.cboPartSelector);
            this.pnlEditor.Controls.Add(this.lblSelectPart);
            this.pnlEditor.Controls.Add(this.cboJobSelector);
            this.pnlEditor.Controls.Add(this.lblSelectJob);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(0, 72);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(20);
            this.pnlEditor.Size = new System.Drawing.Size(950, 115);
            this.pnlEditor.TabIndex = 1;
            // 
            // btnLogStockOut
            // 
            this.btnLogStockOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogStockOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnLogStockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogStockOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogStockOut.ForeColor = System.Drawing.Color.White;
            this.btnLogStockOut.Location = new System.Drawing.Point(780, 24);
            this.btnLogStockOut.Name = "btnLogStockOut";
            this.btnLogStockOut.Size = new System.Drawing.Size(145, 60);
            this.btnLogStockOut.TabIndex = 8;
            this.btnLogStockOut.Text = "Log Stock Out";
            this.btnLogStockOut.UseVisualStyleBackColor = false;
            this.btnLogStockOut.Click += new System.EventHandler(this.btnLogStockOut_Click);
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTotalCost.Location = new System.Drawing.Point(620, 60);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(95, 15);
            this.lblTotalCost.TabIndex = 7;
            this.lblTotalCost.Text = "Total: \u20B10.00";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numQuantity.Location = new System.Drawing.Point(623, 26);
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(90, 24);
            this.numQuantity.TabIndex = 6;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.ValueChanged += new System.EventHandler(this.numQuantity_ValueChanged);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblQty.Location = new System.Drawing.Point(620, 8);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(89, 15);
            this.lblQty.TabIndex = 5;
            this.lblQty.Text = "Quantity Used:";
            // 
            // lblStockInfo
            // 
            this.lblStockInfo.AutoSize = true;
            this.lblStockInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStockInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblStockInfo.Location = new System.Drawing.Point(297, 60);
            this.lblStockInfo.Name = "lblStockInfo";
            this.lblStockInfo.Size = new System.Drawing.Size(120, 15);
            this.lblStockInfo.TabIndex = 4;
            this.lblStockInfo.Text = "Stock: Loading...";
            // 
            // cboPartSelector
            // 
            this.cboPartSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPartSelector.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPartSelector.FormattingEnabled = true;
            this.cboPartSelector.Location = new System.Drawing.Point(300, 26);
            this.cboPartSelector.Name = "cboPartSelector";
            this.cboPartSelector.Size = new System.Drawing.Size(300, 23);
            this.cboPartSelector.TabIndex = 3;
            this.cboPartSelector.SelectedIndexChanged += new System.EventHandler(this.cboPartSelector_SelectedIndexChanged);
            // 
            // lblSelectPart
            // 
            this.lblSelectPart.AutoSize = true;
            this.lblSelectPart.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectPart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectPart.Location = new System.Drawing.Point(297, 8);
            this.lblSelectPart.Name = "lblSelectPart";
            this.lblSelectPart.Size = new System.Drawing.Size(125, 15);
            this.lblSelectPart.TabIndex = 2;
            this.lblSelectPart.Text = "Select Inventory Part:";
            // 
            // cboJobSelector
            // 
            this.cboJobSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboJobSelector.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboJobSelector.FormattingEnabled = true;
            this.cboJobSelector.Location = new System.Drawing.Point(20, 26);
            this.cboJobSelector.Name = "cboJobSelector";
            this.cboJobSelector.Size = new System.Drawing.Size(260, 23);
            this.cboJobSelector.TabIndex = 1;
            // 
            // lblSelectJob
            // 
            this.lblSelectJob.AutoSize = true;
            this.lblSelectJob.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectJob.Location = new System.Drawing.Point(17, 8);
            this.lblSelectJob.Name = "lblSelectJob";
            this.lblSelectJob.Size = new System.Drawing.Size(130, 15);
            this.lblSelectJob.TabIndex = 0;
            this.lblSelectJob.Text = "Select Assigned Job:";
            // 
            // dgvUsageHistory
            // 
            this.dgvUsageHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsageHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsageHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsageHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsageHistory.Location = new System.Drawing.Point(0, 187);
            this.dgvUsageHistory.Name = "dgvUsageHistory";
            this.dgvUsageHistory.RowTemplate.Height = 24;
            this.dgvUsageHistory.Size = new System.Drawing.Size(950, 453);
            this.dgvUsageHistory.TabIndex = 2;
            // 
            // TechnicianLogPartsUsedForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvUsageHistory);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TechnicianLogPartsUsedForm";
            this.Text = "Parts Used / Stock Out";
            this.Load += new System.EventHandler(this.TechnicianLogPartsUsedForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsageHistory)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
