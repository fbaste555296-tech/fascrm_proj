namespace fas_final.Forms
{
    partial class MonitorLiveJobStatusForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlKpis;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblEnRouteVal;
        private System.Windows.Forms.Label lblEnRouteTitle;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblOnSiteVal;
        private System.Windows.Forms.Label lblOnSiteTitle;
        private System.Windows.Forms.Panel card4;
        private System.Windows.Forms.Label lblCompletedVal;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.Label lblFilterTech;
        private System.Windows.Forms.ComboBox cboTechFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvJobs;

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
            this.card4 = new System.Windows.Forms.Panel();
            this.lblCompletedVal = new System.Windows.Forms.Label();
            this.lblCompletedTitle = new System.Windows.Forms.Label();
            this.card3 = new System.Windows.Forms.Panel();
            this.lblOnSiteVal = new System.Windows.Forms.Label();
            this.lblOnSiteTitle = new System.Windows.Forms.Label();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblEnRouteVal = new System.Windows.Forms.Label();
            this.lblEnRouteTitle = new System.Windows.Forms.Label();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cboTechFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterTech = new System.Windows.Forms.Label();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlKpis.SuspendLayout();
            this.card4.SuspendLayout();
            this.card3.SuspendLayout();
            this.card2.SuspendLayout();
            this.card1.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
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
            this.lblSubtitle.Text = "Real-time visibility into technician stages: Pending, Servicing, Completed";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(225, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Monitor Live Job Status";
            // 
            // pnlKpis
            // 
            this.pnlKpis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlKpis.Controls.Add(this.card4);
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
            // card4
            // 
            this.card4.BackColor = System.Drawing.Color.White;
            this.card4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card4.Controls.Add(this.lblCompletedVal);
            this.card4.Controls.Add(this.lblCompletedTitle);
            this.card4.Location = new System.Drawing.Point(590, 8);
            this.card4.Name = "card4";
            this.card4.Padding = new System.Windows.Forms.Padding(10);
            this.card4.Size = new System.Drawing.Size(180, 56);
            this.card4.TabIndex = 3;
            // 
            // lblCompletedVal
            // 
            this.lblCompletedVal.AutoSize = true;
            this.lblCompletedVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCompletedVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblCompletedVal.Location = new System.Drawing.Point(10, 24);
            this.lblCompletedVal.Name = "lblCompletedVal";
            this.lblCompletedVal.Size = new System.Drawing.Size(19, 21);
            this.lblCompletedVal.TabIndex = 1;
            this.lblCompletedVal.Text = "0";
            // 
            // lblCompletedTitle
            // 
            this.lblCompletedTitle.AutoSize = true;
            this.lblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCompletedTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCompletedTitle.Name = "lblCompletedTitle";
            this.lblCompletedTitle.Size = new System.Drawing.Size(69, 12);
            this.lblCompletedTitle.TabIndex = 0;
            this.lblCompletedTitle.Text = "COMPLETED";
            // 
            // card3
            // 
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card3.Controls.Add(this.lblOnSiteVal);
            this.card3.Controls.Add(this.lblOnSiteTitle);
            this.card3.Location = new System.Drawing.Point(400, 8);
            this.card3.Name = "card3";
            this.card3.Padding = new System.Windows.Forms.Padding(10);
            this.card3.Size = new System.Drawing.Size(180, 56);
            this.card3.TabIndex = 2;
            // 
            // lblOnSiteVal
            // 
            this.lblOnSiteVal.AutoSize = true;
            this.lblOnSiteVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOnSiteVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblOnSiteVal.Location = new System.Drawing.Point(10, 24);
            this.lblOnSiteVal.Name = "lblOnSiteVal";
            this.lblOnSiteVal.Size = new System.Drawing.Size(19, 21);
            this.lblOnSiteVal.TabIndex = 1;
            this.lblOnSiteVal.Text = "0";
            // 
            // lblOnSiteTitle
            // 
            this.lblOnSiteTitle.AutoSize = true;
            this.lblOnSiteTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblOnSiteTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblOnSiteTitle.Location = new System.Drawing.Point(10, 8);
            this.lblOnSiteTitle.Name = "lblOnSiteTitle";
            this.lblOnSiteTitle.Size = new System.Drawing.Size(117, 12);
            this.lblOnSiteTitle.TabIndex = 0;
            this.lblOnSiteTitle.Text = "SERVICING";
            // 
            // card2
            // 
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card2.Controls.Add(this.lblEnRouteVal);
            this.card2.Controls.Add(this.lblEnRouteTitle);
            this.card2.Location = new System.Drawing.Point(210, 8);
            this.card2.Name = "card2";
            this.card2.Padding = new System.Windows.Forms.Padding(10);
            this.card2.Size = new System.Drawing.Size(180, 56);
            this.card2.TabIndex = 1;
            // 
            // lblEnRouteVal
            // 
            this.lblEnRouteVal.AutoSize = true;
            this.lblEnRouteVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblEnRouteVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblEnRouteVal.Location = new System.Drawing.Point(10, 24);
            this.lblEnRouteVal.Name = "lblEnRouteVal";
            this.lblEnRouteVal.Size = new System.Drawing.Size(19, 21);
            this.lblEnRouteVal.TabIndex = 1;
            this.lblEnRouteVal.Text = "0";
            // 
            // lblEnRouteTitle
            // 
            this.lblEnRouteTitle.AutoSize = true;
            this.lblEnRouteTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblEnRouteTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEnRouteTitle.Location = new System.Drawing.Point(10, 8);
            this.lblEnRouteTitle.Name = "lblEnRouteTitle";
            this.lblEnRouteTitle.Size = new System.Drawing.Size(126, 12);
            this.lblEnRouteTitle.TabIndex = 0;
            this.lblEnRouteTitle.Text = "PENDING / ACTIVE";
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card1.Controls.Add(this.lblTotalVal);
            this.card1.Controls.Add(this.lblTotalTitle);
            this.card1.Location = new System.Drawing.Point(20, 8);
            this.card1.Name = "card1";
            this.card1.Padding = new System.Windows.Forms.Padding(10);
            this.card1.Size = new System.Drawing.Size(180, 56);
            this.card1.TabIndex = 0;
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.AutoSize = true;
            this.lblTotalVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTotalVal.Location = new System.Drawing.Point(10, 24);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Size = new System.Drawing.Size(19, 21);
            this.lblTotalVal.TabIndex = 1;
            this.lblTotalVal.Text = "0";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(10, 8);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(107, 12);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "TOTAL MATCHED JOBS";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnRefresh);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.lblSearch);
            this.pnlFilter.Controls.Add(this.cboTechFilter);
            this.pnlFilter.Controls.Add(this.lblFilterTech);
            this.pnlFilter.Controls.Add(this.cboStatusFilter);
            this.pnlFilter.Controls.Add(this.lblFilterStatus);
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
            this.btnRefresh.Location = new System.Drawing.Point(780, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.btnRefresh.Size = new System.Drawing.Size(150, 30);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Refresh Live Status";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(520, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 23);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearch.Location = new System.Drawing.Point(468, 16);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 15);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Search:";
            // 
            // cboTechFilter
            // 
            this.cboTechFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTechFilter.FormattingEnabled = true;
            this.cboTechFilter.Location = new System.Drawing.Point(280, 12);
            this.cboTechFilter.Name = "cboTechFilter";
            this.cboTechFilter.Size = new System.Drawing.Size(170, 23);
            this.cboTechFilter.TabIndex = 3;
            this.cboTechFilter.SelectedIndexChanged += new System.EventHandler(this.cboTechFilter_SelectedIndexChanged);
            // 
            // lblFilterTech
            // 
            this.lblFilterTech.AutoSize = true;
            this.lblFilterTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterTech.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFilterTech.Location = new System.Drawing.Point(205, 16);
            this.lblFilterTech.Name = "lblFilterTech";
            this.lblFilterTech.Size = new System.Drawing.Size(69, 15);
            this.lblFilterTech.TabIndex = 2;
            this.lblFilterTech.Text = "Technician:";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(65, 12);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(125, 23);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cboStatusFilter_SelectedIndexChanged);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFilterStatus.Location = new System.Drawing.Point(17, 16);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(45, 15);
            this.lblFilterStatus.TabIndex = 0;
            this.lblFilterStatus.Text = "Status:";
            // 
            // dgvJobs
            // 
            this.dgvJobs.BackgroundColor = System.Drawing.Color.White;
            this.dgvJobs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJobs.Location = new System.Drawing.Point(0, 195);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.RowTemplate.Height = 24;
            this.dgvJobs.Size = new System.Drawing.Size(950, 445);
            this.dgvJobs.TabIndex = 3;
            // 
            // MonitorLiveJobStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlKpis);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MonitorLiveJobStatusForm";
            this.Text = "Monitor Live Job Status";
            this.Load += new System.EventHandler(this.MonitorLiveJobStatusForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlKpis.ResumeLayout(false);
            this.card4.ResumeLayout(false);
            this.card4.PerformLayout();
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
