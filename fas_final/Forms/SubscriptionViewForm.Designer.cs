namespace fas_final.Forms
{
    partial class SubscriptionViewForm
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
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTenantNameVal = new System.Windows.Forms.Label();
            this.lblTenantName = new System.Windows.Forms.Label();
            this.lblTierVal = new System.Windows.Forms.Label();
            this.lblTier = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblBillingDateVal = new System.Windows.Forms.Label();
            this.lblBillingDate = new System.Windows.Forms.Label();
            this.lblAccessScopeVal = new System.Windows.Forms.Label();
            this.lblAccessScope = new System.Windows.Forms.Label();
            this.pnlTierMatrix = new System.Windows.Forms.Panel();
            this.lblTierMatrixTitle = new System.Windows.Forms.Label();
            this.lblTierMatrixText = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlTierMatrix.SuspendLayout();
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
            this.lblStatusBadge.Location = new System.Drawing.Point(676, 12);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Size = new System.Drawing.Size(320, 28);
            this.lblStatusBadge.TabIndex = 2;
            this.lblStatusBadge.Text = "\u25CF Active Subscription";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(4, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(433, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Tenant license tier, module permissions, and database server subscription details.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(2, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(201, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "View Subscription";
            // 
            // pnlCard
            // 
            this.pnlCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.btnRefresh);
            this.pnlCard.Controls.Add(this.lblAccessScopeVal);
            this.pnlCard.Controls.Add(this.lblAccessScope);
            this.pnlCard.Controls.Add(this.lblBillingDateVal);
            this.pnlCard.Controls.Add(this.lblBillingDate);
            this.pnlCard.Controls.Add(this.lblStatusVal);
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Controls.Add(this.lblTierVal);
            this.pnlCard.Controls.Add(this.lblTier);
            this.pnlCard.Controls.Add(this.lblTenantNameVal);
            this.pnlCard.Controls.Add(this.lblTenantName);
            this.pnlCard.Location = new System.Drawing.Point(12, 85);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlCard.Size = new System.Drawing.Size(996, 210);
            this.pnlCard.TabIndex = 1;
            // 
            // lblTenantNameVal
            // 
            this.lblTenantNameVal.AutoSize = true;
            this.lblTenantNameVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTenantNameVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTenantNameVal.Location = new System.Drawing.Point(20, 42);
            this.lblTenantNameVal.Name = "lblTenantNameVal";
            this.lblTenantNameVal.Size = new System.Drawing.Size(155, 21);
            this.lblTenantNameVal.TabIndex = 1;
            this.lblTenantNameVal.Text = "TenantA";
            // 
            // lblTenantName
            // 
            this.lblTenantName.AutoSize = true;
            this.lblTenantName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTenantName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTenantName.Location = new System.Drawing.Point(20, 20);
            this.lblTenantName.Name = "lblTenantName";
            this.lblTenantName.Size = new System.Drawing.Size(91, 15);
            this.lblTenantName.TabIndex = 0;
            this.lblTenantName.Text = "TENANT NAME";
            // 
            // lblTierVal
            // 
            this.lblTierVal.AutoSize = true;
            this.lblTierVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTierVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTierVal.Location = new System.Drawing.Point(280, 42);
            this.lblTierVal.Name = "lblTierVal";
            this.lblTierVal.Size = new System.Drawing.Size(78, 21);
            this.lblTierVal.TabIndex = 3;
            this.lblTierVal.Text = "Basic Tier";
            // 
            // lblTier
            // 
            this.lblTier.AutoSize = true;
            this.lblTier.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTier.Location = new System.Drawing.Point(280, 20);
            this.lblTier.Name = "lblTier";
            this.lblTier.Size = new System.Drawing.Size(126, 15);
            this.lblTier.TabIndex = 2;
            this.lblTier.Text = "SUBSCRIPTION TIER";
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.AutoSize = true;
            this.lblStatusVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatusVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.lblStatusVal.Location = new System.Drawing.Point(520, 42);
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.Size = new System.Drawing.Size(57, 21);
            this.lblStatusVal.TabIndex = 5;
            this.lblStatusVal.Text = "Active";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStatus.Location = new System.Drawing.Point(520, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(96, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "ACCOUNT STATUS";
            // 
            // lblBillingDateVal
            // 
            this.lblBillingDateVal.AutoSize = true;
            this.lblBillingDateVal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBillingDateVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBillingDateVal.Location = new System.Drawing.Point(20, 115);
            this.lblBillingDateVal.Name = "lblBillingDateVal";
            this.lblBillingDateVal.Size = new System.Drawing.Size(262, 19);
            this.lblBillingDateVal.TabIndex = 7;
            this.lblBillingDateVal.Text = "Billing Cycle: Monthly \u2022 Renews: Automatic";
            // 
            // lblBillingDate
            // 
            this.lblBillingDate.AutoSize = true;
            this.lblBillingDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBillingDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblBillingDate.Location = new System.Drawing.Point(20, 95);
            this.lblBillingDate.Name = "lblBillingDate";
            this.lblBillingDate.Size = new System.Drawing.Size(89, 15);
            this.lblBillingDate.TabIndex = 6;
            this.lblBillingDate.Text = "BILLING CYCLE";
            // 
            // lblAccessScopeVal
            // 
            this.lblAccessScopeVal.AutoSize = true;
            this.lblAccessScopeVal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAccessScopeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblAccessScopeVal.Location = new System.Drawing.Point(20, 165);
            this.lblAccessScopeVal.Name = "lblAccessScopeVal";
            this.lblAccessScopeVal.Size = new System.Drawing.Size(512, 19);
            this.lblAccessScopeVal.TabIndex = 9;
            this.lblAccessScopeVal.Text = "Access Grant: Receptionist modules only (Inquiries, Appointments, Invoices, Feedback)";
            // 
            // lblAccessScope
            // 
            this.lblAccessScope.AutoSize = true;
            this.lblAccessScope.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAccessScope.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAccessScope.Location = new System.Drawing.Point(20, 145);
            this.lblAccessScope.Name = "lblAccessScope";
            this.lblAccessScope.Size = new System.Drawing.Size(127, 15);
            this.lblAccessScope.TabIndex = 8;
            this.lblAccessScope.Text = "TIER ACCESS SCOPE";
            // 
            // pnlTierMatrix
            // 
            this.pnlTierMatrix.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTierMatrix.BackColor = System.Drawing.Color.White;
            this.pnlTierMatrix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTierMatrix.Controls.Add(this.lblTierMatrixText);
            this.pnlTierMatrix.Controls.Add(this.lblTierMatrixTitle);
            this.pnlTierMatrix.Location = new System.Drawing.Point(12, 310);
            this.pnlTierMatrix.Name = "pnlTierMatrix";
            this.pnlTierMatrix.Padding = new System.Windows.Forms.Padding(20);
            this.pnlTierMatrix.Size = new System.Drawing.Size(996, 260);
            this.pnlTierMatrix.TabIndex = 2;
            // 
            // lblTierMatrixTitle
            // 
            this.lblTierMatrixTitle.AutoSize = true;
            this.lblTierMatrixTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTierMatrixTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTierMatrixTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTierMatrixTitle.Name = "lblTierMatrixTitle";
            this.lblTierMatrixTitle.Size = new System.Drawing.Size(257, 21);
            this.lblTierMatrixTitle.TabIndex = 0;
            this.lblTierMatrixTitle.Text = "Tenant Subscription Tier Matrix";
            // 
            // lblTierMatrixText
            // 
            this.lblTierMatrixText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTierMatrixText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTierMatrixText.Location = new System.Drawing.Point(20, 50);
            this.lblTierMatrixText.Name = "lblTierMatrixText";
            this.lblTierMatrixText.Size = new System.Drawing.Size(940, 185);
            this.lblTierMatrixText.TabIndex = 1;
            this.lblTierMatrixText.Text = "Tenant A  |  Tier: Basic  |  Access: Admin and Receptionist modules only\n\nTenant B  |  Tier: Standard  |  Access: Receptionist + Technician + Manager modules\n\nTenant C  |  Tier: Enterprise  |  Access: All modules (full access)";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRefresh.Location = new System.Drawing.Point(880, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 30);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // SubscriptionViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.pnlTierMatrix);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SubscriptionViewForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "SubscriptionViewForm";
            this.Load += new System.EventHandler(this.SubscriptionViewForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlTierMatrix.ResumeLayout(false);
            this.pnlTierMatrix.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTenantName;
        private System.Windows.Forms.Label lblTenantNameVal;
        private System.Windows.Forms.Label lblTier;
        private System.Windows.Forms.Label lblTierVal;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Label lblBillingDate;
        private System.Windows.Forms.Label lblBillingDateVal;
        private System.Windows.Forms.Label lblAccessScope;
        private System.Windows.Forms.Label lblAccessScopeVal;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlTierMatrix;
        private System.Windows.Forms.Label lblTierMatrixTitle;
        private System.Windows.Forms.Label lblTierMatrixText;
    }
}
