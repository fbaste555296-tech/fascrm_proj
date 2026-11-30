namespace fas_final.Forms
{
    partial class MainDashboardForm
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

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCurrentModule = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserSummary = new System.Windows.Forms.Label();
            this.lblTierBadge = new System.Windows.Forms.Label();
            this.lblTenantBadge = new System.Windows.Forms.Label();
            this.btnSyncNow = new System.Windows.Forms.Button();
            this.btnToggleDbMode = new System.Windows.Forms.Button();
            this.pnlHeaderBrand = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.picHeaderLogo = new System.Windows.Forms.PictureBox();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNavHeader = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderLogo)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.pnlHeader.Controls.Add(this.btnToggleDbMode);
            this.pnlHeader.Controls.Add(this.btnSyncNow);
            this.pnlHeader.Controls.Add(this.lblTenantBadge);
            this.pnlHeader.Controls.Add(this.lblTierBadge);
            this.pnlHeader.Controls.Add(this.lblUserSummary);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblCurrentModule);
            this.pnlHeader.Controls.Add(this.pnlHeaderBrand);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1264, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblCurrentModule
            // 
            this.lblCurrentModule.AutoEllipsis = true;
            this.lblCurrentModule.UseMnemonic = false;
            this.lblCurrentModule.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCurrentModule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.lblCurrentModule.Location = new System.Drawing.Point(215, 0);
            this.lblCurrentModule.Name = "lblCurrentModule";
            this.lblCurrentModule.Size = new System.Drawing.Size(350, 60);
            this.lblCurrentModule.TabIndex = 0;
            this.lblCurrentModule.Text = "Dashboard";
            this.lblCurrentModule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(28)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1160, 16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(82, 28);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblUserSummary
            // 
            this.lblUserSummary.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUserSummary.AutoSize = true;
            this.lblUserSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserSummary.ForeColor = System.Drawing.Color.White;
            this.lblUserSummary.Location = new System.Drawing.Point(1010, 22);
            this.lblUserSummary.Name = "lblUserSummary";
            this.lblUserSummary.Size = new System.Drawing.Size(140, 15);
            this.lblUserSummary.TabIndex = 2;
            this.lblUserSummary.Text = "adminA \u2022 Admin";
            this.lblUserSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTierBadge
            // 
            this.lblTierBadge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTierBadge.AutoSize = false;
            this.lblTierBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.lblTierBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTierBadge.ForeColor = System.Drawing.Color.White;
            this.lblTierBadge.Location = new System.Drawing.Point(890, 16);
            this.lblTierBadge.Name = "lblTierBadge";
            this.lblTierBadge.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblTierBadge.Size = new System.Drawing.Size(120, 26);
            this.lblTierBadge.TabIndex = 3;
            this.lblTierBadge.Text = "BASIC TIER";
            this.lblTierBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTenantBadge
            // 
            this.lblTenantBadge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTenantBadge.AutoSize = false;
            this.lblTenantBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTenantBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTenantBadge.ForeColor = System.Drawing.Color.White;
            this.lblTenantBadge.Location = new System.Drawing.Point(740, 16);
            this.lblTenantBadge.Name = "lblTenantBadge";
            this.lblTenantBadge.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblTenantBadge.Size = new System.Drawing.Size(140, 26);
            this.lblTenantBadge.TabIndex = 4;
            this.lblTenantBadge.Text = "TenantA";
            this.lblTenantBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSyncNow
            // 
            this.btnSyncNow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSyncNow.AutoSize = true;
            this.btnSyncNow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.btnSyncNow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncNow.FlatAppearance.BorderSize = 0;
            this.btnSyncNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncNow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSyncNow.ForeColor = System.Drawing.Color.White;
            this.btnSyncNow.Location = new System.Drawing.Point(630, 16);
            this.btnSyncNow.Name = "btnSyncNow";
            this.btnSyncNow.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnSyncNow.Size = new System.Drawing.Size(100, 28);
            this.btnSyncNow.TabIndex = 5;
            this.btnSyncNow.Text = "Sync Cloud";
            this.btnSyncNow.UseVisualStyleBackColor = false;
            this.btnSyncNow.Click += new System.EventHandler(this.btnSyncNow_Click);
            // 
            // btnToggleDbMode
            // 
            this.btnToggleDbMode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnToggleDbMode.AutoSize = true;
            this.btnToggleDbMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnToggleDbMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleDbMode.FlatAppearance.BorderSize = 0;
            this.btnToggleDbMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleDbMode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnToggleDbMode.ForeColor = System.Drawing.Color.White;
            this.btnToggleDbMode.Location = new System.Drawing.Point(525, 16);
            this.btnToggleDbMode.Name = "btnToggleDbMode";
            this.btnToggleDbMode.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnToggleDbMode.Size = new System.Drawing.Size(95, 28);
            this.btnToggleDbMode.TabIndex = 6;
            this.btnToggleDbMode.Text = "Cloud DB";
            this.btnToggleDbMode.UseVisualStyleBackColor = false;
            this.btnToggleDbMode.Click += new System.EventHandler(this.btnToggleDbMode_Click);
            // 
            // pnlHeaderBrand
            // 
            this.pnlHeaderBrand.Controls.Add(this.lblAppName);
            this.pnlHeaderBrand.Controls.Add(this.picHeaderLogo);
            this.pnlHeaderBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlHeaderBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderBrand.Name = "pnlHeaderBrand";
            this.pnlHeaderBrand.Size = new System.Drawing.Size(220, 60);
            this.pnlHeaderBrand.TabIndex = 0;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(58, 17);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(89, 25);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "FAS CRM";
            // 
            // picHeaderLogo
            // 
            this.picHeaderLogo.Location = new System.Drawing.Point(14, 12);
            this.picHeaderLogo.Name = "picHeaderLogo";
            this.picHeaderLogo.Size = new System.Drawing.Size(36, 36);
            this.picHeaderLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHeaderLogo.TabIndex = 0;
            this.picHeaderLogo.TabStop = false;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(70)))), ((int)(((byte)(107)))));
            this.pnlSidebar.Controls.Add(this.pnlNavContainer);
            this.pnlSidebar.Controls.Add(this.lblNavHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 60);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(235, 661);
            this.pnlSidebar.TabIndex = 1;
            // 
            // pnlNavContainer
            // 
            this.pnlNavContainer.AutoScroll = true;
            this.pnlNavContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavContainer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlNavContainer.Location = new System.Drawing.Point(0, 35);
            this.pnlNavContainer.Name = "pnlNavContainer";
            this.pnlNavContainer.Padding = new System.Windows.Forms.Padding(8, 6, 8, 12);
            this.pnlNavContainer.Size = new System.Drawing.Size(235, 626);
            this.pnlNavContainer.TabIndex = 1;
            this.pnlNavContainer.WrapContents = false;
            // 
            // lblNavHeader
            // 
            this.lblNavHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNavHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this.lblNavHeader.Location = new System.Drawing.Point(0, 0);
            this.lblNavHeader.Name = "lblNavHeader";
            this.lblNavHeader.Padding = new System.Windows.Forms.Padding(12, 10, 0, 0);
            this.lblNavHeader.Size = new System.Drawing.Size(235, 35);
            this.lblNavHeader.TabIndex = 0;
            this.lblNavHeader.Text = "WORKSPACE MODULES";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(235, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1029, 661);
            this.pnlContent.TabIndex = 2;
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 721);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FAS CRM - Multi-Tenant Aircon Management Suite";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderLogo)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderBrand;
        private System.Windows.Forms.PictureBox picHeaderLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Button btnToggleDbMode;
        private System.Windows.Forms.Button btnSyncNow;
        private System.Windows.Forms.Label lblCurrentModule;
        private System.Windows.Forms.Label lblUserSummary;
        private System.Windows.Forms.Label lblTierBadge;
        private System.Windows.Forms.Label lblTenantBadge;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblNavHeader;
        private System.Windows.Forms.FlowLayoutPanel pnlNavContainer;
        private System.Windows.Forms.Panel pnlContent;
    }
}
