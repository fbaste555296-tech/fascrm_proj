namespace fas_final.Forms
{
    partial class DashboardForm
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
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCardModules = new System.Windows.Forms.Panel();
            this.lblModulesTitle = new System.Windows.Forms.Label();
            this.lblModulesCount = new System.Windows.Forms.Label();
            this.lblModulesSubtitle = new System.Windows.Forms.Label();
            this.pnlCardCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.lblCustomersSubtitle = new System.Windows.Forms.Label();
            this.pnlCardAppointments = new System.Windows.Forms.Panel();
            this.lblApptsTitle = new System.Windows.Forms.Label();
            this.lblApptsCount = new System.Windows.Forms.Label();
            this.lblApptsSubtitle = new System.Windows.Forms.Label();
            this.pnlCardInvoices = new System.Windows.Forms.Panel();
            this.lblInvoicesTitle = new System.Windows.Forms.Label();
            this.lblInvoicesCount = new System.Windows.Forms.Label();
            this.lblInvoicesSubtitle = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblDetailsBody = new System.Windows.Forms.Label();
            this.pnlQuickActions = new System.Windows.Forms.Panel();
            this.lblQuickTitle = new System.Windows.Forms.Label();
            this.flpQuickButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDbStatusBadge = new System.Windows.Forms.Label();
            this.pnlContainer.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlCardModules.SuspendLayout();
            this.pnlCardCustomers.SuspendLayout();
            this.pnlCardAppointments.SuspendLayout();
            this.pnlCardInvoices.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlQuickActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.AutoScroll = true;
            this.pnlContainer.Controls.Add(this.lblDbStatusBadge);
            this.pnlContainer.Controls.Add(this.pnlQuickActions);
            this.pnlContainer.Controls.Add(this.pnlDetails);
            this.pnlContainer.Controls.Add(this.pnlCards);
            this.pnlContainer.Controls.Add(this.lblHeaderSubtitle);
            this.pnlContainer.Controls.Add(this.lblHeaderTitle);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.pnlContainer.Size = new System.Drawing.Size(1020, 640);
            this.pnlContainer.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 16);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(262, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Tenant Dashboard";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(462, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Connected to active tenant database. Real-time metrics overview.";
            // 
            // pnlCards
            // 
            this.pnlCards.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCards.Controls.Add(this.pnlCardModules);
            this.pnlCards.Controls.Add(this.pnlCardCustomers);
            this.pnlCards.Controls.Add(this.pnlCardAppointments);
            this.pnlCards.Controls.Add(this.pnlCardInvoices);
            this.pnlCards.Location = new System.Drawing.Point(24, 85);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(970, 125);
            this.pnlCards.TabIndex = 2;
            // 
            // pnlCardModules
            // 
            this.pnlCardModules.BackColor = System.Drawing.Color.White;
            this.pnlCardModules.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardModules.Controls.Add(this.lblModulesSubtitle);
            this.pnlCardModules.Controls.Add(this.lblModulesCount);
            this.pnlCardModules.Controls.Add(this.lblModulesTitle);
            this.pnlCardModules.Location = new System.Drawing.Point(3, 3);
            this.pnlCardModules.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.pnlCardModules.Name = "pnlCardModules";
            this.pnlCardModules.Size = new System.Drawing.Size(220, 110);
            this.pnlCardModules.TabIndex = 0;
            // 
            // lblModulesTitle
            // 
            this.lblModulesTitle.AutoSize = true;
            this.lblModulesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblModulesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblModulesTitle.Location = new System.Drawing.Point(12, 12);
            this.lblModulesTitle.Name = "lblModulesTitle";
            this.lblModulesTitle.Size = new System.Drawing.Size(117, 15);
            this.lblModulesTitle.TabIndex = 0;
            this.lblModulesTitle.Text = "ENABLED MODULES";
            // 
            // lblModulesCount
            // 
            this.lblModulesCount.AutoSize = true;
            this.lblModulesCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblModulesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblModulesCount.Location = new System.Drawing.Point(10, 32);
            this.lblModulesCount.Name = "lblModulesCount";
            this.lblModulesCount.Size = new System.Drawing.Size(56, 45);
            this.lblModulesCount.TabIndex = 1;
            this.lblModulesCount.Text = "07";
            // 
            // lblModulesSubtitle
            // 
            this.lblModulesSubtitle.AutoSize = true;
            this.lblModulesSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblModulesSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblModulesSubtitle.Location = new System.Drawing.Point(13, 82);
            this.lblModulesSubtitle.Name = "lblModulesSubtitle";
            this.lblModulesSubtitle.Size = new System.Drawing.Size(126, 13);
            this.lblModulesSubtitle.TabIndex = 2;
            this.lblModulesSubtitle.Text = "Active Tenant Access";
            // 
            // pnlCardCustomers
            // 
            this.pnlCardCustomers.BackColor = System.Drawing.Color.White;
            this.pnlCardCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCustomers.Controls.Add(this.lblCustomersSubtitle);
            this.pnlCardCustomers.Controls.Add(this.lblCustomersCount);
            this.pnlCardCustomers.Controls.Add(this.lblCustomersTitle);
            this.pnlCardCustomers.Location = new System.Drawing.Point(242, 3);
            this.pnlCardCustomers.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.pnlCardCustomers.Name = "pnlCardCustomers";
            this.pnlCardCustomers.Size = new System.Drawing.Size(220, 110);
            this.pnlCardCustomers.TabIndex = 1;
            // 
            // lblCustomersTitle
            // 
            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomersTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.Size = new System.Drawing.Size(117, 15);
            this.lblCustomersTitle.TabIndex = 0;
            this.lblCustomersTitle.Text = "TOTAL CUSTOMERS";
            // 
            // lblCustomersCount
            // 
            this.lblCustomersCount.AutoSize = true;
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblCustomersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCustomersCount.Location = new System.Drawing.Point(10, 32);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Size = new System.Drawing.Size(56, 45);
            this.lblCustomersCount.TabIndex = 1;
            this.lblCustomersCount.Text = "--";
            // 
            // lblCustomersSubtitle
            // 
            this.lblCustomersSubtitle.AutoSize = true;
            this.lblCustomersSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCustomersSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblCustomersSubtitle.Location = new System.Drawing.Point(13, 82);
            this.lblCustomersSubtitle.Name = "lblCustomersSubtitle";
            this.lblCustomersSubtitle.Size = new System.Drawing.Size(125, 13);
            this.lblCustomersSubtitle.TabIndex = 2;
            this.lblCustomersSubtitle.Text = "Live Database Records";
            // 
            // pnlCardAppointments
            // 
            this.pnlCardAppointments.BackColor = System.Drawing.Color.White;
            this.pnlCardAppointments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardAppointments.Controls.Add(this.lblApptsSubtitle);
            this.pnlCardAppointments.Controls.Add(this.lblApptsCount);
            this.pnlCardAppointments.Controls.Add(this.lblApptsTitle);
            this.pnlCardAppointments.Location = new System.Drawing.Point(481, 3);
            this.pnlCardAppointments.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.pnlCardAppointments.Name = "pnlCardAppointments";
            this.pnlCardAppointments.Size = new System.Drawing.Size(220, 110);
            this.pnlCardAppointments.TabIndex = 2;
            // 
            // lblApptsTitle
            // 
            this.lblApptsTitle.AutoSize = true;
            this.lblApptsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblApptsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblApptsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblApptsTitle.Name = "lblApptsTitle";
            this.lblApptsTitle.Size = new System.Drawing.Size(139, 15);
            this.lblApptsTitle.TabIndex = 0;
            this.lblApptsTitle.Text = "ACTIVE APPOINTMENTS";
            // 
            // lblApptsCount
            // 
            this.lblApptsCount.AutoSize = true;
            this.lblApptsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblApptsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.lblApptsCount.Location = new System.Drawing.Point(10, 32);
            this.lblApptsCount.Name = "lblApptsCount";
            this.lblApptsCount.Size = new System.Drawing.Size(56, 45);
            this.lblApptsCount.TabIndex = 1;
            this.lblApptsCount.Text = "--";
            // 
            // lblApptsSubtitle
            // 
            this.lblApptsSubtitle.AutoSize = true;
            this.lblApptsSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblApptsSubtitle.UseMnemonic = false;
            this.lblApptsSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblApptsSubtitle.Location = new System.Drawing.Point(13, 82);
            this.lblApptsSubtitle.Name = "lblApptsSubtitle";
            this.lblApptsSubtitle.Size = new System.Drawing.Size(130, 13);
            this.lblApptsSubtitle.TabIndex = 2;
            this.lblApptsSubtitle.Text = "Pending & In-Progress jobs";
            // 
            // pnlCardInvoices
            // 
            this.pnlCardInvoices.BackColor = System.Drawing.Color.White;
            this.pnlCardInvoices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardInvoices.Controls.Add(this.lblInvoicesSubtitle);
            this.pnlCardInvoices.Controls.Add(this.lblInvoicesCount);
            this.pnlCardInvoices.Controls.Add(this.lblInvoicesTitle);
            this.pnlCardInvoices.Location = new System.Drawing.Point(720, 3);
            this.pnlCardInvoices.Name = "pnlCardInvoices";
            this.pnlCardInvoices.Size = new System.Drawing.Size(220, 110);
            this.pnlCardInvoices.TabIndex = 3;
            // 
            // lblInvoicesTitle
            // 
            this.lblInvoicesTitle.AutoSize = true;
            this.lblInvoicesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblInvoicesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblInvoicesTitle.Location = new System.Drawing.Point(12, 12);
            this.lblInvoicesTitle.Name = "lblInvoicesTitle";
            this.lblInvoicesTitle.Size = new System.Drawing.Size(117, 15);
            this.lblInvoicesTitle.TabIndex = 0;
            this.lblInvoicesTitle.Text = "PENDING INVOICES";
            // 
            // lblInvoicesCount
            // 
            this.lblInvoicesCount.AutoSize = true;
            this.lblInvoicesCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblInvoicesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.lblInvoicesCount.Location = new System.Drawing.Point(10, 32);
            this.lblInvoicesCount.Name = "lblInvoicesCount";
            this.lblInvoicesCount.Size = new System.Drawing.Size(56, 45);
            this.lblInvoicesCount.TabIndex = 1;
            this.lblInvoicesCount.Text = "--";
            // 
            // lblInvoicesSubtitle
            // 
            this.lblInvoicesSubtitle.AutoSize = true;
            this.lblInvoicesSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblInvoicesSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblInvoicesSubtitle.Location = new System.Drawing.Point(13, 82);
            this.lblInvoicesSubtitle.Name = "lblInvoicesSubtitle";
            this.lblInvoicesSubtitle.Size = new System.Drawing.Size(126, 13);
            this.lblInvoicesSubtitle.TabIndex = 2;
            this.lblInvoicesSubtitle.Text = "Awaiting customer settlement";
            // 
            // pnlDetails
            // 
            this.pnlDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.pnlDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetails.Controls.Add(this.lblDetailsBody);
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Location = new System.Drawing.Point(27, 230);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Padding = new System.Windows.Forms.Padding(16);
            this.pnlDetails.Size = new System.Drawing.Size(950, 150);
            this.pnlDetails.TabIndex = 3;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.UseMnemonic = false;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblDetailsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(193, 20);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Tenant Scope & Permissions";
            // 
            // lblDetailsBody
            // 
            this.lblDetailsBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetailsBody.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDetailsBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDetailsBody.Location = new System.Drawing.Point(16, 45);
            this.lblDetailsBody.Name = "lblDetailsBody";
            this.lblDetailsBody.Size = new System.Drawing.Size(915, 85);
            this.lblDetailsBody.TabIndex = 1;
            this.lblDetailsBody.Text = "Loading workspace permissions...";
            // 
            // pnlQuickActions
            // 
            this.pnlQuickActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQuickActions.AutoSize = true;
            this.pnlQuickActions.MinimumSize = new System.Drawing.Size(950, 110);
            this.pnlQuickActions.BackColor = System.Drawing.Color.White;
            this.pnlQuickActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickActions.Controls.Add(this.flpQuickButtons);
            this.pnlQuickActions.Controls.Add(this.lblQuickTitle);
            this.pnlQuickActions.Location = new System.Drawing.Point(27, 400);
            this.pnlQuickActions.Name = "pnlQuickActions";
            this.pnlQuickActions.Padding = new System.Windows.Forms.Padding(16);
            this.pnlQuickActions.Size = new System.Drawing.Size(950, 110);
            this.pnlQuickActions.TabIndex = 4;
            // 
            // lblQuickTitle
            // 
            this.lblQuickTitle.AutoSize = true;
            this.lblQuickTitle.UseMnemonic = false;
            this.lblQuickTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblQuickTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblQuickTitle.Location = new System.Drawing.Point(16, 14);
            this.lblQuickTitle.Name = "lblQuickTitle";
            this.lblQuickTitle.Size = new System.Drawing.Size(188, 20);
            this.lblQuickTitle.TabIndex = 0;
            this.lblQuickTitle.Text = "Quick Actions & Navigation";
            // 
            // flpQuickButtons
            // 
            this.flpQuickButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpQuickButtons.AutoSize = true;
            this.flpQuickButtons.BackColor = System.Drawing.Color.Transparent;
            this.flpQuickButtons.Location = new System.Drawing.Point(16, 45);
            this.flpQuickButtons.Name = "flpQuickButtons";
            this.flpQuickButtons.Size = new System.Drawing.Size(915, 50);
            this.flpQuickButtons.TabIndex = 1;
            this.flpQuickButtons.WrapContents = true;
            // 
            // lblDbStatusBadge
            // 
            this.lblDbStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDbStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblDbStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDbStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblDbStatusBadge.Location = new System.Drawing.Point(620, 20);
            this.lblDbStatusBadge.Name = "lblDbStatusBadge";
            this.lblDbStatusBadge.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblDbStatusBadge.Size = new System.Drawing.Size(350, 28);
            this.lblDbStatusBadge.TabIndex = 5;
            this.lblDbStatusBadge.Text = "\u25CF Connected";
            this.lblDbStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.pnlContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.pnlCardModules.ResumeLayout(false);
            this.pnlCardModules.PerformLayout();
            this.pnlCardCustomers.ResumeLayout(false);
            this.pnlCardCustomers.PerformLayout();
            this.pnlCardAppointments.ResumeLayout(false);
            this.pnlCardAppointments.PerformLayout();
            this.pnlCardInvoices.ResumeLayout(false);
            this.pnlCardInvoices.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlQuickActions.ResumeLayout(false);
            this.pnlQuickActions.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.FlowLayoutPanel pnlCards;
        private System.Windows.Forms.Panel pnlCardModules;
        private System.Windows.Forms.Label lblModulesTitle;
        private System.Windows.Forms.Label lblModulesCount;
        private System.Windows.Forms.Label lblModulesSubtitle;
        private System.Windows.Forms.Panel pnlCardCustomers;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Label lblCustomersSubtitle;
        private System.Windows.Forms.Panel pnlCardAppointments;
        private System.Windows.Forms.Label lblApptsTitle;
        private System.Windows.Forms.Label lblApptsCount;
        private System.Windows.Forms.Label lblApptsSubtitle;
        private System.Windows.Forms.Panel pnlCardInvoices;
        private System.Windows.Forms.Label lblInvoicesTitle;
        private System.Windows.Forms.Label lblInvoicesCount;
        private System.Windows.Forms.Label lblInvoicesSubtitle;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblDetailsBody;
        private System.Windows.Forms.Panel pnlQuickActions;
        private System.Windows.Forms.Label lblQuickTitle;
        public System.Windows.Forms.FlowLayoutPanel flpQuickButtons;
        private System.Windows.Forms.Label lblDbStatusBadge;
    }
}
