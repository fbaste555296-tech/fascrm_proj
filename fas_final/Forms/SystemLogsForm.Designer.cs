namespace fas_final.Forms
{
    partial class SystemLogsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cboTenantFilter = new System.Windows.Forms.ComboBox();
            this.lblTenantFilter = new System.Windows.Forms.Label();
            this.lblUserFilter = new System.Windows.Forms.Label();
            this.cboUserFilter = new System.Windows.Forms.ComboBox();
            this.lblActionFilter = new System.Windows.Forms.Label();
            this.cboActionFilter = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblStatusBadge);
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(12, 12);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(996, 60);
            this.pnlTop.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblStatusBadge.Location = new System.Drawing.Point(636, 12);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Size = new System.Drawing.Size(360, 28);
            this.lblStatusBadge.TabIndex = 2;
            this.lblStatusBadge.Text = "\u25CF System Logs";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(4, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(560, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Monitor administrative audit logs, plan assignments, user sign-in events, and cross-tenant security actions.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(2, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "View System Logs";
            // 
            // dgvLogs
            // 
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLogs.Location = new System.Drawing.Point(12, 118);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.Size = new System.Drawing.Size(996, 510);
            this.dgvLogs.TabIndex = 2;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnExportCsv);
            this.pnlFilter.Controls.Add(this.btnRefresh);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.lblSearch);
            this.pnlFilter.Controls.Add(this.cboActionFilter);
            this.pnlFilter.Controls.Add(this.lblActionFilter);
            this.pnlFilter.Controls.Add(this.cboUserFilter);
            this.pnlFilter.Controls.Add(this.lblUserFilter);
            this.pnlFilter.Controls.Add(this.cboTenantFilter);
            this.pnlFilter.Controls.Add(this.lblTenantFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(12, 72);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(996, 46);
            this.pnlFilter.TabIndex = 1;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(780, 8);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(95, 28);
            this.btnExportCsv.TabIndex = 9;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRefresh.Location = new System.Drawing.Point(885, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 28);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(625, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(145, 23);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblSearch.Location = new System.Drawing.Point(572, 14);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 15);
            this.lblSearch.TabIndex = 6;
            this.lblSearch.Text = "Search:";
            // 
            // cboActionFilter
            // 
            this.cboActionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActionFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboActionFilter.FormattingEnabled = true;
            this.cboActionFilter.Location = new System.Drawing.Point(435, 11);
            this.cboActionFilter.Name = "cboActionFilter";
            this.cboActionFilter.Size = new System.Drawing.Size(130, 23);
            this.cboActionFilter.TabIndex = 5;
            this.cboActionFilter.SelectedIndexChanged += new System.EventHandler(this.cboActionFilter_SelectedIndexChanged);
            // 
            // lblActionFilter
            // 
            this.lblActionFilter.AutoSize = true;
            this.lblActionFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblActionFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblActionFilter.Location = new System.Drawing.Point(384, 14);
            this.lblActionFilter.Name = "lblActionFilter";
            this.lblActionFilter.Size = new System.Drawing.Size(47, 15);
            this.lblActionFilter.TabIndex = 4;
            this.lblActionFilter.Text = "Action:";
            // 
            // cboUserFilter
            // 
            this.cboUserFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboUserFilter.FormattingEnabled = true;
            this.cboUserFilter.Location = new System.Drawing.Point(245, 11);
            this.cboUserFilter.Name = "cboUserFilter";
            this.cboUserFilter.Size = new System.Drawing.Size(130, 23);
            this.cboUserFilter.TabIndex = 3;
            this.cboUserFilter.SelectedIndexChanged += new System.EventHandler(this.cboUserFilter_SelectedIndexChanged);
            // 
            // lblUserFilter
            // 
            this.lblUserFilter.AutoSize = true;
            this.lblUserFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUserFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblUserFilter.Location = new System.Drawing.Point(203, 14);
            this.lblUserFilter.Name = "lblUserFilter";
            this.lblUserFilter.Size = new System.Drawing.Size(36, 15);
            this.lblUserFilter.TabIndex = 2;
            this.lblUserFilter.Text = "Staff:";
            // 
            // cboTenantFilter
            // 
            this.cboTenantFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTenantFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTenantFilter.FormattingEnabled = true;
            this.cboTenantFilter.Items.AddRange(new object[] {
            "All",
            "TenantA",
            "TenantB",
            "TenantC",
            "MasterCrm"});
            this.cboTenantFilter.Location = new System.Drawing.Point(68, 11);
            this.cboTenantFilter.Name = "cboTenantFilter";
            this.cboTenantFilter.Size = new System.Drawing.Size(125, 23);
            this.cboTenantFilter.TabIndex = 1;
            this.cboTenantFilter.SelectedIndexChanged += new System.EventHandler(this.cboTenantFilter_SelectedIndexChanged);
            // 
            // lblTenantFilter
            // 
            this.lblTenantFilter.AutoSize = true;
            this.lblTenantFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTenantFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTenantFilter.Location = new System.Drawing.Point(12, 14);
            this.lblTenantFilter.Name = "lblTenantFilter";
            this.lblTenantFilter.Size = new System.Drawing.Size(49, 15);
            this.lblTenantFilter.TabIndex = 0;
            this.lblTenantFilter.Text = "Tenant:";
            // 
            // SystemLogsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.dgvLogs);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SystemLogsForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "SystemLogsForm";
            this.Load += new System.EventHandler(this.SystemLogsForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTenantFilter;
        private System.Windows.Forms.ComboBox cboTenantFilter;
        private System.Windows.Forms.Label lblUserFilter;
        private System.Windows.Forms.ComboBox cboUserFilter;
        private System.Windows.Forms.Label lblActionFilter;
        private System.Windows.Forms.ComboBox cboActionFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvLogs;
    }
}
