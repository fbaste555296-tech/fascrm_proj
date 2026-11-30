namespace fas_final.Forms
{
    partial class UseCasePlaceholderForm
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
            this.btnAction = new System.Windows.Forms.Button();
            this.lblTierNotice = new System.Windows.Forms.Label();
            this.lblTierTitle = new System.Windows.Forms.Label();
            this.lblScopeBody = new System.Windows.Forms.Label();
            this.lblScopeTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblDescTitle = new System.Windows.Forms.Label();
            this.dgvDataPreview = new System.Windows.Forms.DataGridView();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataPreview)).BeginInit();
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
            this.lblStatusBadge.Text = "\u25CF Connected";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(4, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(431, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Aircon Service Booking System - Operational module mapped from Use Case Model.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(2, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(157, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Module Name";
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.btnAction);
            this.pnlCard.Controls.Add(this.lblTierNotice);
            this.pnlCard.Controls.Add(this.lblTierTitle);
            this.pnlCard.Controls.Add(this.lblScopeBody);
            this.pnlCard.Controls.Add(this.lblScopeTitle);
            this.pnlCard.Controls.Add(this.lblDescription);
            this.pnlCard.Controls.Add(this.lblDescTitle);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard.Location = new System.Drawing.Point(12, 72);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlCard.Size = new System.Drawing.Size(996, 210);
            this.pnlCard.TabIndex = 1;
            // 
            // btnAction
            // 
            this.btnAction.AutoSize = true;
            this.btnAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAction.FlatAppearance.BorderSize = 0;
            this.btnAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAction.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAction.ForeColor = System.Drawing.Color.White;
            this.btnAction.Location = new System.Drawing.Point(20, 155);
            this.btnAction.MinimumSize = new System.Drawing.Size(220, 36);
            this.btnAction.Name = "btnAction";
            this.btnAction.Padding = new System.Windows.Forms.Padding(16, 4, 16, 4);
            this.btnAction.Size = new System.Drawing.Size(220, 36);
            this.btnAction.TabIndex = 6;
            this.btnAction.Text = "Execute Action";
            this.btnAction.UseVisualStyleBackColor = false;
            this.btnAction.Click += new System.EventHandler(this.btnAction_Click);
            // 
            // lblTierNotice
            // 
            this.lblTierNotice.AutoSize = true;
            this.lblTierNotice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTierNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblTierNotice.Location = new System.Drawing.Point(540, 115);
            this.lblTierNotice.Name = "lblTierNotice";
            this.lblTierNotice.Size = new System.Drawing.Size(193, 17);
            this.lblTierNotice.TabIndex = 5;
            this.lblTierNotice.Text = "Tier Authorization: GRANTED";
            // 
            // lblTierTitle
            // 
            this.lblTierTitle.AutoSize = true;
            this.lblTierTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTierTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTierTitle.Location = new System.Drawing.Point(540, 95);
            this.lblTierTitle.Name = "lblTierTitle";
            this.lblTierTitle.Size = new System.Drawing.Size(117, 15);
            this.lblTierTitle.TabIndex = 4;
            this.lblTierTitle.Text = "REQUIRED ACCESS";
            // 
            // lblScopeBody
            // 
            this.lblScopeBody.AutoSize = true;
            this.lblScopeBody.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblScopeBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblScopeBody.Location = new System.Drawing.Point(20, 115);
            this.lblScopeBody.Name = "lblScopeBody";
            this.lblScopeBody.Size = new System.Drawing.Size(269, 17);
            this.lblScopeBody.TabIndex = 3;
            this.lblScopeBody.Text = "Account: adminA \u2022 Tenant: TenantA";
            // 
            // lblScopeTitle
            // 
            this.lblScopeTitle.AutoSize = true;
            this.lblScopeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblScopeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblScopeTitle.Location = new System.Drawing.Point(20, 95);
            this.lblScopeTitle.Name = "lblScopeTitle";
            this.lblScopeTitle.Size = new System.Drawing.Size(127, 15);
            this.lblScopeTitle.TabIndex = 2;
            this.lblScopeTitle.Text = "CURRENT OPERATOR";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDescription.Location = new System.Drawing.Point(20, 42);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(950, 45);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Module operational workflow description.";
            // 
            // lblDescTitle
            // 
            this.lblDescTitle.AutoSize = true;
            this.lblDescTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDescTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDescTitle.Location = new System.Drawing.Point(20, 20);
            this.lblDescTitle.Name = "lblDescTitle";
            this.lblDescTitle.Size = new System.Drawing.Size(149, 15);
            this.lblDescTitle.TabIndex = 0;
            this.lblDescTitle.Text = "USE CASE SPECIFICATION";
            // 
            // dgvDataPreview
            // 
            this.dgvDataPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDataPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDataPreview.Location = new System.Drawing.Point(12, 317);
            this.dgvDataPreview.Name = "dgvDataPreview";
            this.dgvDataPreview.Size = new System.Drawing.Size(996, 311);
            this.dgvDataPreview.TabIndex = 2;
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblGridTitle.Location = new System.Drawing.Point(12, 282);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.lblGridTitle.Size = new System.Drawing.Size(996, 35);
            this.lblGridTitle.TabIndex = 3;
            this.lblGridTitle.Text = "Associated Live Records Preview";
            // 
            // UseCasePlaceholderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.dgvDataPreview);
            this.Controls.Add(this.lblGridTitle);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "UseCasePlaceholderForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "UseCasePlaceholderForm";
            this.Load += new System.EventHandler(this.UseCasePlaceholderForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataPreview)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblDescTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblScopeTitle;
        private System.Windows.Forms.Label lblScopeBody;
        private System.Windows.Forms.Label lblTierTitle;
        private System.Windows.Forms.Label lblTierNotice;
        private System.Windows.Forms.Button btnAction;
        private System.Windows.Forms.DataGridView dgvDataPreview;
        private System.Windows.Forms.Label lblGridTitle;
    }
}
