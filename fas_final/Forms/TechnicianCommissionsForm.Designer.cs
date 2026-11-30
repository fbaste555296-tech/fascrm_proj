namespace fas_final.Forms
{
    partial class TechnicianCommissionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlKpis;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblCompletedVal;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblCommissionVal;
        private System.Windows.Forms.Label lblCommissionTitle;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblActiveVal;
        private System.Windows.Forms.Label lblActiveTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCommissions;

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
            this.pnlKpis = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.card3 = new System.Windows.Forms.Panel();
            this.lblActiveVal = new System.Windows.Forms.Label();
            this.lblActiveTitle = new System.Windows.Forms.Label();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblCommissionVal = new System.Windows.Forms.Label();
            this.lblCommissionTitle = new System.Windows.Forms.Label();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblCompletedVal = new System.Windows.Forms.Label();
            this.lblCompletedTitle = new System.Windows.Forms.Label();
            this.dgvCommissions = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlKpis.SuspendLayout();
            this.card3.SuspendLayout();
            this.card2.SuspendLayout();
            this.card1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommissions)).BeginInit();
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
            this.lblSubtitle.Text = "Personal technician earnings, completed tickets, and per-job service commission payout";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My Commissions & Earnings";
            // 
            // pnlKpis
            // 
            this.pnlKpis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlKpis.Controls.Add(this.btnRefresh);
            this.pnlKpis.Controls.Add(this.card3);
            this.pnlKpis.Controls.Add(this.card2);
            this.pnlKpis.Controls.Add(this.card1);
            this.pnlKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpis.Location = new System.Drawing.Point(0, 72);
            this.pnlKpis.Name = "pnlKpis";
            this.pnlKpis.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlKpis.Size = new System.Drawing.Size(950, 90);
            this.pnlKpis.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(820, 25);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 38);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // card3
            // 
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card3.Controls.Add(this.lblActiveVal);
            this.card3.Controls.Add(this.lblActiveTitle);
            this.card3.Location = new System.Drawing.Point(520, 12);
            this.card3.Name = "card3";
            this.card3.Padding = new System.Windows.Forms.Padding(12);
            this.card3.Size = new System.Drawing.Size(230, 65);
            this.card3.TabIndex = 2;
            // 
            // lblActiveVal
            // 
            this.lblActiveVal.AutoSize = true;
            this.lblActiveVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblActiveVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblActiveVal.Location = new System.Drawing.Point(12, 30);
            this.lblActiveVal.Name = "lblActiveVal";
            this.lblActiveVal.Size = new System.Drawing.Size(23, 25);
            this.lblActiveVal.TabIndex = 1;
            this.lblActiveVal.Text = "0";
            // 
            // lblActiveTitle
            // 
            this.lblActiveTitle.AutoSize = true;
            this.lblActiveTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblActiveTitle.Location = new System.Drawing.Point(12, 10);
            this.lblActiveTitle.Name = "lblActiveTitle";
            this.lblActiveTitle.Size = new System.Drawing.Size(125, 13);
            this.lblActiveTitle.TabIndex = 0;
            this.lblActiveTitle.Text = "ACTIVE / IN-PROGRESS";
            // 
            // card2
            // 
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card2.Controls.Add(this.lblCommissionVal);
            this.card2.Controls.Add(this.lblCommissionTitle);
            this.card2.Location = new System.Drawing.Point(270, 12);
            this.card2.Name = "card2";
            this.card2.Padding = new System.Windows.Forms.Padding(12);
            this.card2.Size = new System.Drawing.Size(230, 65);
            this.card2.TabIndex = 1;
            // 
            // lblCommissionVal
            // 
            this.lblCommissionVal.AutoSize = true;
            this.lblCommissionVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCommissionVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblCommissionVal.Location = new System.Drawing.Point(12, 30);
            this.lblCommissionVal.Name = "lblCommissionVal";
            this.lblCommissionVal.Size = new System.Drawing.Size(61, 25);
            this.lblCommissionVal.TabIndex = 1;
            this.lblCommissionVal.Text = "\u20B10.00";
            // 
            // lblCommissionTitle
            // 
            this.lblCommissionTitle.AutoSize = true;
            this.lblCommissionTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCommissionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCommissionTitle.Location = new System.Drawing.Point(12, 10);
            this.lblCommissionTitle.Name = "lblCommissionTitle";
            this.lblCommissionTitle.Size = new System.Drawing.Size(155, 13);
            this.lblCommissionTitle.TabIndex = 0;
            this.lblCommissionTitle.Text = "TOTAL COMMISSION EARNED";
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card1.Controls.Add(this.lblCompletedVal);
            this.card1.Controls.Add(this.lblCompletedTitle);
            this.card1.Location = new System.Drawing.Point(20, 12);
            this.card1.Name = "card1";
            this.card1.Padding = new System.Windows.Forms.Padding(12);
            this.card1.Size = new System.Drawing.Size(230, 65);
            this.card1.TabIndex = 0;
            // 
            // lblCompletedVal
            // 
            this.lblCompletedVal.AutoSize = true;
            this.lblCompletedVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCompletedVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblCompletedVal.Location = new System.Drawing.Point(12, 30);
            this.lblCompletedVal.Name = "lblCompletedVal";
            this.lblCompletedVal.Size = new System.Drawing.Size(23, 25);
            this.lblCompletedVal.TabIndex = 1;
            this.lblCompletedVal.Text = "0";
            // 
            // lblCompletedTitle
            // 
            this.lblCompletedTitle.AutoSize = true;
            this.lblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCompletedTitle.Location = new System.Drawing.Point(12, 10);
            this.lblCompletedTitle.Name = "lblCompletedTitle";
            this.lblCompletedTitle.Size = new System.Drawing.Size(134, 13);
            this.lblCompletedTitle.TabIndex = 0;
            this.lblCompletedTitle.Text = "COMPLETED WORK JOBS";
            // 
            // dgvCommissions
            // 
            this.dgvCommissions.BackgroundColor = System.Drawing.Color.White;
            this.dgvCommissions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCommissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCommissions.Location = new System.Drawing.Point(0, 162);
            this.dgvCommissions.Name = "dgvCommissions";
            this.dgvCommissions.RowTemplate.Height = 24;
            this.dgvCommissions.Size = new System.Drawing.Size(950, 478);
            this.dgvCommissions.TabIndex = 2;
            // 
            // TechnicianCommissionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvCommissions);
            this.Controls.Add(this.pnlKpis);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TechnicianCommissionsForm";
            this.Text = "My Commissions";
            this.Load += new System.EventHandler(this.TechnicianCommissionsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlKpis.ResumeLayout(false);
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommissions)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
