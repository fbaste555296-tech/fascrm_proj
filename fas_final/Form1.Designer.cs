namespace fas_final
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Panel pnlLoginCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblLoginError;
        private System.Windows.Forms.Label lblDemoHint;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblCurrentModule;
        private System.Windows.Forms.Label lblUserSummary;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTenantBadge;
        private System.Windows.Forms.Label lblTierBadge;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnSidebarLogout;
        private System.Windows.Forms.Label lblSidebarSection;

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
            this.components = new System.ComponentModel.Container();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.pnlLoginCard = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblLoginSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblLoginError = new System.Windows.Forms.Label();
            this.lblDemoHint = new System.Windows.Forms.Label();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblCurrentModule = new System.Windows.Forms.Label();
            this.lblUserSummary = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblTenantBadge = new System.Windows.Forms.Label();
            this.lblTierBadge = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnSidebarLogout = new System.Windows.Forms.Button();
            this.lblSidebarSection = new System.Windows.Forms.Label();
            this.pnlLogin.SuspendLayout();
            this.pnlLoginCard.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(232, 244, 253);
            this.pnlLogin.Controls.Add(this.pnlLoginCard);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Resize += new System.EventHandler(this.pnlLogin_Resize);

            this.pnlLoginCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlLoginCard.BackColor = System.Drawing.Color.White;
            this.pnlLoginCard.Controls.Add(this.lblBrand);
            this.pnlLoginCard.Controls.Add(this.picLogo);
            this.pnlLoginCard.Controls.Add(this.lblLoginTitle);
            this.pnlLoginCard.Controls.Add(this.lblLoginSubtitle);
            this.pnlLoginCard.Controls.Add(this.lblUsername);
            this.pnlLoginCard.Controls.Add(this.txtUsername);
            this.pnlLoginCard.Controls.Add(this.lblPassword);
            this.pnlLoginCard.Controls.Add(this.txtPassword);
            this.pnlLoginCard.Controls.Add(this.btnLogin);
            this.pnlLoginCard.Controls.Add(this.lblLoginError);
            this.pnlLoginCard.Location = new System.Drawing.Point(390, 105);
            this.pnlLoginCard.Name = "pnlLoginCard";
            this.pnlLoginCard.Size = new System.Drawing.Size(400, 490);

            this.picLogo.BackColor = System.Drawing.Color.White;
            this.picLogo.Location = new System.Drawing.Point(110, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 118);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblBrand.AutoSize = true;
            this.lblBrand.Visible = false;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(26, 74, 122);
            this.lblBrand.Location = new System.Drawing.Point(42, 34);
            this.lblBrand.Text = "FAS CRM";

            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(26, 74, 122);
            this.lblLoginTitle.Location = new System.Drawing.Point(44, 145);
            this.lblLoginTitle.Text = "Welcome back";

            this.lblLoginSubtitle.AutoSize = true;
            this.lblLoginSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoginSubtitle.ForeColor = System.Drawing.Color.FromArgb(40, 128, 190);
            this.lblLoginSubtitle.Location = new System.Drawing.Point(46, 179);
            this.lblLoginSubtitle.Text = "Sign in to your TenantA workspace";

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(26, 74, 122);
            this.lblUsername.Location = new System.Drawing.Point(46, 225);
            this.lblUsername.Text = "Username";

            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Location = new System.Drawing.Point(46, 248);
            this.txtUsername.Size = new System.Drawing.Size(308, 25);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(26, 74, 122);
            this.lblPassword.Location = new System.Drawing.Point(46, 292);
            this.lblPassword.Text = "Password";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(46, 315);
            this.txtPassword.PasswordChar = '\u25CF';
            this.txtPassword.Size = new System.Drawing.Size(308, 25);

            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(58, 154, 217);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(46, 367);
            this.btnLogin.Size = new System.Drawing.Size(308, 42);
            this.btnLogin.Text = "Sign in";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lblLoginError.AutoSize = true;
            this.lblLoginError.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLoginError.Location = new System.Drawing.Point(46, 422);
            this.lblLoginError.Text = "";

            this.lblDemoHint.AutoSize = true;
            this.lblDemoHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDemoHint.ForeColor = System.Drawing.Color.FromArgb(106, 159, 207);
            this.lblDemoHint.Location = new System.Drawing.Point(46, 426);
            this.lblDemoHint.Text = "Demo: receptionist / admin / technician / manager";

            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(232, 244, 253);
            this.pnlDashboard.Controls.Add(this.pnlContent);
            this.pnlDashboard.Controls.Add(this.pnlHeader);
            this.pnlDashboard.Controls.Add(this.pnlSidebar);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Visible = false;

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(20, 70, 107);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.lblTenantBadge);
            this.pnlSidebar.Controls.Add(this.lblTierBadge);
            this.pnlSidebar.Controls.Add(this.lblSidebarSection);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnAppointments);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnProducts);
            this.pnlSidebar.Controls.Add(this.btnProfile);
            this.pnlSidebar.Controls.Add(this.btnSidebarLogout);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 235;

            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(25, 28);
            this.lblAppName.Text = "FAS CRM";

            this.lblTenantBadge.AutoSize = true;
            this.lblTenantBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenantBadge.ForeColor = System.Drawing.Color.FromArgb(200, 229, 248);
            this.lblTenantBadge.Location = new System.Drawing.Point(28, 76);
            this.lblTenantBadge.Text = "TenantA  \u2022  db80282";

            this.lblTierBadge.AutoSize = true;
            this.lblTierBadge.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTierBadge.ForeColor = System.Drawing.Color.FromArgb(168, 219, 253);
            this.lblTierBadge.Location = new System.Drawing.Point(28, 99);
            this.lblTierBadge.Text = "BASIC TIER  \u2022  RECEPTIONIST";

            this.lblSidebarSection.AutoSize = true;
            this.lblSidebarSection.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSidebarSection.ForeColor = System.Drawing.Color.FromArgb(168, 219, 253);
            this.lblSidebarSection.Location = new System.Drawing.Point(28, 154);
            this.lblSidebarSection.Text = "WORKSPACE";

            this.ConfigureNavButton(this.btnDashboard, "Dashboard", 183);
            this.ConfigureNavButton(this.btnAppointments, "Appointments", 231);
            this.ConfigureNavButton(this.btnCustomers, "Customers", 279);
            this.ConfigureNavButton(this.btnProducts, "Products", 327);
            this.ConfigureNavButton(this.btnProfile, "My profile", 375);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);

            this.btnSidebarLogout.BackColor = System.Drawing.Color.FromArgb(20, 70, 107);
            this.btnSidebarLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(168, 219, 253);
            this.btnSidebarLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSidebarLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSidebarLogout.ForeColor = System.Drawing.Color.White;
            this.btnSidebarLogout.Location = new System.Drawing.Point(15, 645);
            this.btnSidebarLogout.Size = new System.Drawing.Size(205, 36);
            this.btnSidebarLogout.Text = "Logout";
            this.btnSidebarLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSidebarLogout.UseVisualStyleBackColor = false;
            this.btnSidebarLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblCurrentModule);
            this.pnlHeader.Controls.Add(this.lblUserSummary);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 78;

            this.lblCurrentModule.AutoSize = true;
            this.lblCurrentModule.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCurrentModule.ForeColor = System.Drawing.Color.FromArgb(26, 74, 122);
            this.lblCurrentModule.Location = new System.Drawing.Point(28, 23);
            this.lblCurrentModule.Text = "Dashboard";

            this.lblUserSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblUserSummary.AutoSize = true;
            this.lblUserSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserSummary.ForeColor = System.Drawing.Color.FromArgb(40, 128, 190);
            this.lblUserSummary.Location = new System.Drawing.Point(650, 30);
            this.lblUserSummary.Text = "receptionist  \u2022  Receptionist";

            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(58, 154, 217);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(20, 70, 107);
            this.btnLogout.Location = new System.Drawing.Point(870, 22);
            this.btnLogout.Size = new System.Drawing.Size(88, 34);
            this.btnLogout.Text = "Sign out";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(232, 244, 253);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30);

            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlLogin);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FAS CRM | TenantA";
            this.pnlLogin.ResumeLayout(false);
            this.pnlLoginCard.ResumeLayout(false);
            this.pnlLoginCard.PerformLayout();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        private void ConfigureNavButton(System.Windows.Forms.Button button, string text, int top)
        {
            button.BackColor = System.Drawing.Color.FromArgb(20, 70, 107);
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.Font = new System.Drawing.Font("Segoe UI", 10F);
            button.ForeColor = System.Drawing.Color.White;
            button.Location = new System.Drawing.Point(15, top);
            button.Size = new System.Drawing.Size(205, 40);
            button.Text = text;
            button.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
        }

        #endregion
    }
}

