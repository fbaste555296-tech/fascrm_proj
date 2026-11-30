namespace fas_final.Forms
{
    partial class TrackCommissionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlKpis;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblCompletedJobsVal;
        private System.Windows.Forms.Label lblCompletedJobsTitle;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblTotalPayoutVal;
        private System.Windows.Forms.Label lblTotalPayoutTitle;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblAvgCommissionVal;
        private System.Windows.Forms.Label lblAvgCommissionTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblSelectTech;
        private System.Windows.Forms.ComboBox cboTechnicians;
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
            this.card3 = new System.Windows.Forms.Panel();
            this.lblAvgCommissionVal = new System.Windows.Forms.Label();
            this.lblAvgCommissionTitle = new System.Windows.Forms.Label();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblTotalPayoutVal = new System.Windows.Forms.Label();
            this.lblTotalPayoutTitle = new System.Windows.Forms.Label();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblCompletedJobsVal = new System.Windows.Forms.Label();
            this.lblCompletedJobsTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cboTechnicians = new System.Windows.Forms.ComboBox();
            this.lblSelectTech = new System.Windows.Forms.Label();
            this.dgvCommissions = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlKpis.SuspendLayout();
            this.card3.SuspendLayout();
            this.card2.SuspendLayout();
            this.card1.SuspendLayout();
            this.pnlFilter.SuspendLayout();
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
            this.lblSubtitle.Size = new System.Drawing.Size(430, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Calculate and track technician service commissions based on job completion rates";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(183, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Track Commissions";
            // 
            // pnlKpis
            // 
            this.pnlKpis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlKpis.Controls.Add(this.card3);
            this.pnlKpis.Controls.Add(this.card2);
            this.pnlKpis.Controls.Add(this.card1);
            this.pnlKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpis.Location = new System.Drawing.Point(0, 72);
            this.pnlKpis.Name = "pnlKpis";
            this.pnlKpis.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlKpis.Size = new System.Drawing.Size(950, 75);
            this.pnlKpis.TabIndex = 1;
            // 
            // card3
            // 
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card3.Controls.Add(this.lblAvgCommissionVal);
            this.card3.Controls.Add(this.lblAvgCommissionTitle);
            this.card3.Location = new System.Drawing.Point(490, 8);
            this.card3.Name = "card3";
            this.card3.Padding = new System.Windows.Forms.Padding(10);
            this.card3.Size = new System.Drawing.Size(220, 56);
            this.card3.TabIndex = 2;
            // 
            // lblAvgCommissionVal
            // 
            this.lblAvgCommissionVal.AutoSize = true;
            this.lblAvgCommissionVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAvgCommissionVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblAvgCommissionVal.Location = new System.Drawing.Point(10, 24);
            this.lblAvgCommissionVal.Name = "lblAvgCommissionVal";
            this.lblAvgCommissionVal.Size = new System.Drawing.Size(51, 21);
            this.lblAvgCommissionVal.TabIndex = 1;
            this.lblAvgCommissionVal.Text = "\u20B10.00";
            // 
            // lblAvgCommissionTitle
            // 
            this.lblAvgCommissionTitle.AutoSize = true;
            this.lblAvgCommissionTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAvgCommissionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAvgCommissionTitle.Location = new System.Drawing.Point(10, 8);
            this.lblAvgCommissionTitle.Name = "lblAvgCommissionTitle";
            this.lblAvgCommissionTitle.Size = new System.Drawing.Size(130, 12);
            this.lblAvgCommissionTitle.TabIndex = 0;
            this.lblAvgCommissionTitle.Text = "AVERAGE PAYOUT PER JOB";
            // 
            // card2
            // 
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card2.Controls.Add(this.lblTotalPayoutVal);
            this.card2.Controls.Add(this.lblTotalPayoutTitle);
            this.card2.Location = new System.Drawing.Point(250, 8);
            this.card2.Name = "card2";
            this.card2.Padding = new System.Windows.Forms.Padding(10);
            this.card2.Size = new System.Drawing.Size(220, 56);
            this.card2.TabIndex = 1;
            // 
            // lblTotalPayoutVal
            // 
            this.lblTotalPayoutVal.AutoSize = true;
            this.lblTotalPayoutVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalPayoutVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblTotalPayoutVal.Location = new System.Drawing.Point(10, 24);
            this.lblTotalPayoutVal.Name = "lblTotalPayoutVal";
            this.lblTotalPayoutVal.Size = new System.Drawing.Size(51, 21);
            this.lblTotalPayoutVal.TabIndex = 1;
            this.lblTotalPayoutVal.Text = "\u20B10.00";
            // 
            // lblTotalPayoutTitle
            // 
            this.lblTotalPayoutTitle.AutoSize = true;
            this.lblTotalPayoutTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPayoutTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTotalPayoutTitle.Location = new System.Drawing.Point(10, 8);
            this.lblTotalPayoutTitle.Name = "lblTotalPayoutTitle";
            this.lblTotalPayoutTitle.Size = new System.Drawing.Size(125, 12);
            this.lblTotalPayoutTitle.TabIndex = 0;
            this.lblTotalPayoutTitle.Text = "TOTAL COMMISSION POOL";
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card1.Controls.Add(this.lblCompletedJobsVal);
            this.card1.Controls.Add(this.lblCompletedJobsTitle);
            this.card1.Location = new System.Drawing.Point(20, 8);
            this.card1.Name = "card1";
            this.card1.Padding = new System.Windows.Forms.Padding(10);
            this.card1.Size = new System.Drawing.Size(210, 56);
            this.card1.TabIndex = 0;
            // 
            // lblCompletedJobsVal
            // 
            this.lblCompletedJobsVal.AutoSize = true;
            this.lblCompletedJobsVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCompletedJobsVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblCompletedJobsVal.Location = new System.Drawing.Point(10, 24);
            this.lblCompletedJobsVal.Name = "lblCompletedJobsVal";
            this.lblCompletedJobsVal.Size = new System.Drawing.Size(19, 21);
            this.lblCompletedJobsVal.TabIndex = 1;
            this.lblCompletedJobsVal.Text = "0";
            // 
            // lblCompletedJobsTitle
            // 
            this.lblCompletedJobsTitle.AutoSize = true;
            this.lblCompletedJobsTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCompletedJobsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCompletedJobsTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCompletedJobsTitle.Name = "lblCompletedJobsTitle";
            this.lblCompletedJobsTitle.Size = new System.Drawing.Size(117, 12);
            this.lblCompletedJobsTitle.TabIndex = 0;
            this.lblCompletedJobsTitle.Text = "TOTAL COMPLETED JOBS";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnRefresh);
            this.pnlFilter.Controls.Add(this.cboTechnicians);
            this.pnlFilter.Controls.Add(this.lblSelectTech);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 147);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlFilter.Size = new System.Drawing.Size(950, 48);
            this.pnlFilter.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(820, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cboTechnicians
            // 
            this.cboTechnicians.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechnicians.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTechnicians.FormattingEnabled = true;
            this.cboTechnicians.Location = new System.Drawing.Point(145, 12);
            this.cboTechnicians.Name = "cboTechnicians";
            this.cboTechnicians.Size = new System.Drawing.Size(280, 23);
            this.cboTechnicians.TabIndex = 1;
            this.cboTechnicians.SelectedIndexChanged += new System.EventHandler(this.cboTechnicians_SelectedIndexChanged);
            // 
            // lblSelectTech
            // 
            this.lblSelectTech.AutoSize = true;
            this.lblSelectTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectTech.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectTech.Location = new System.Drawing.Point(17, 16);
            this.lblSelectTech.Name = "lblSelectTech";
            this.lblSelectTech.Size = new System.Drawing.Size(115, 15);
            this.lblSelectTech.TabIndex = 0;
            this.lblSelectTech.Text = "Filter by Technician:";
            // 
            // dgvCommissions
            // 
            this.dgvCommissions.BackgroundColor = System.Drawing.Color.White;
            this.dgvCommissions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCommissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCommissions.Location = new System.Drawing.Point(0, 195);
            this.dgvCommissions.Name = "dgvCommissions";
            this.dgvCommissions.RowTemplate.Height = 24;
            this.dgvCommissions.Size = new System.Drawing.Size(950, 445);
            this.dgvCommissions.TabIndex = 3;
            // 
            // TrackCommissionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvCommissions);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlKpis);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TrackCommissionsForm";
            this.Text = "Track Commissions";
            this.Load += new System.EventHandler(this.TrackCommissionsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlKpis.ResumeLayout(false);
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommissions)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
