namespace fas_final.Forms
{
    partial class CancellationPolicyForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlContentCard;
        private System.Windows.Forms.Label lblCutoffHours;
        private System.Windows.Forms.NumericUpDown nudCutoffHours;
        private System.Windows.Forms.Label lblCutoffHint;
        private System.Windows.Forms.CheckBox chkAllowOverride;
        private System.Windows.Forms.Label lblOverrideHint;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.TextBox txtPolicyTerms;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.pnlContentCard = new System.Windows.Forms.Panel();
            this.lblCutoffHours = new System.Windows.Forms.Label();
            this.nudCutoffHours = new System.Windows.Forms.NumericUpDown();
            this.lblCutoffHint = new System.Windows.Forms.Label();
            this.chkAllowOverride = new System.Windows.Forms.CheckBox();
            this.lblOverrideHint = new System.Windows.Forms.Label();
            this.lblTerms = new System.Windows.Forms.Label();
            this.txtPolicyTerms = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCutoffHours)).BeginInit();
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
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlHeader.Size = new System.Drawing.Size(950, 75);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(70)))), ((int)(((byte)(107)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Booking Cancellation Policy";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(21, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(460, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Configure cutoff hours, override permissions, and terms attached to customer bookings.";
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblStatusBadge.Location = new System.Drawing.Point(670, 22);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblStatusBadge.Size = new System.Drawing.Size(260, 28);
            this.lblStatusBadge.TabIndex = 2;
            this.lblStatusBadge.Text = "\u25CF Policy Loaded";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContentCard
            // 
            this.pnlContentCard.BackColor = System.Drawing.Color.White;
            this.pnlContentCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContentCard.Controls.Add(this.btnReset);
            this.pnlContentCard.Controls.Add(this.btnSave);
            this.pnlContentCard.Controls.Add(this.txtPolicyTerms);
            this.pnlContentCard.Controls.Add(this.lblTerms);
            this.pnlContentCard.Controls.Add(this.lblOverrideHint);
            this.pnlContentCard.Controls.Add(this.chkAllowOverride);
            this.pnlContentCard.Controls.Add(this.lblCutoffHint);
            this.pnlContentCard.Controls.Add(this.nudCutoffHours);
            this.pnlContentCard.Controls.Add(this.lblCutoffHours);
            this.pnlContentCard.Location = new System.Drawing.Point(24, 95);
            this.pnlContentCard.Name = "pnlContentCard";
            this.pnlContentCard.Padding = new System.Windows.Forms.Padding(25);
            this.pnlContentCard.Size = new System.Drawing.Size(900, 480);
            this.pnlContentCard.TabIndex = 1;
            // 
            // lblCutoffHours
            // 
            this.lblCutoffHours.AutoSize = true;
            this.lblCutoffHours.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCutoffHours.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCutoffHours.Location = new System.Drawing.Point(25, 25);
            this.lblCutoffHours.Name = "lblCutoffHours";
            this.lblCutoffHours.Size = new System.Drawing.Size(236, 19);
            this.lblCutoffHours.TabIndex = 0;
            this.lblCutoffHours.Text = "Cancellation Cutoff Window (Hours)";
            // 
            // nudCutoffHours
            // 
            this.nudCutoffHours.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudCutoffHours.Location = new System.Drawing.Point(29, 52);
            this.nudCutoffHours.Maximum = new decimal(new int[] { 168, 0, 0, 0 });
            this.nudCutoffHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCutoffHours.Name = "nudCutoffHours";
            this.nudCutoffHours.Size = new System.Drawing.Size(140, 27);
            this.nudCutoffHours.TabIndex = 1;
            this.nudCutoffHours.Value = new decimal(new int[] { 24, 0, 0, 0 });
            // 
            // lblCutoffHint
            // 
            this.lblCutoffHint.AutoSize = true;
            this.lblCutoffHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCutoffHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCutoffHint.Location = new System.Drawing.Point(185, 58);
            this.lblCutoffHint.Name = "lblCutoffHint";
            this.lblCutoffHint.Size = new System.Drawing.Size(434, 15);
            this.lblCutoffHint.TabIndex = 2;
            this.lblCutoffHint.Text = "Standard: 24 hours. Cancellations within this window are considered Late Cancellations.";
            // 
            // chkAllowOverride
            // 
            this.chkAllowOverride.AutoSize = true;
            this.chkAllowOverride.Checked = true;
            this.chkAllowOverride.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllowOverride.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkAllowOverride.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkAllowOverride.Location = new System.Drawing.Point(29, 105);
            this.chkAllowOverride.Name = "chkAllowOverride";
            this.chkAllowOverride.Size = new System.Drawing.Size(378, 23);
            this.chkAllowOverride.TabIndex = 3;
            this.chkAllowOverride.Text = "Allow Late Cancellations with Manager/Admin Override";
            this.chkAllowOverride.UseVisualStyleBackColor = true;
            // 
            // lblOverrideHint
            // 
            this.lblOverrideHint.AutoSize = true;
            this.lblOverrideHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOverrideHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblOverrideHint.Location = new System.Drawing.Point(48, 132);
            this.lblOverrideHint.Name = "lblOverrideHint";
            this.lblOverrideHint.Size = new System.Drawing.Size(568, 15);
            this.lblOverrideHint.TabIndex = 4;
            this.lblOverrideHint.Text = "When enabled, late cancellations past the cutoff deadline require manager approval and are flagged as LateCancelled.";
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTerms.Location = new System.Drawing.Point(25, 175);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(325, 19);
            this.lblTerms.TabIndex = 5;
            this.lblTerms.Text = "Active Cancellation Policy Terms (Customer Text)";
            // 
            // txtPolicyTerms
            // 
            this.txtPolicyTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPolicyTerms.Location = new System.Drawing.Point(29, 202);
            this.txtPolicyTerms.Multiline = true;
            this.txtPolicyTerms.Name = "txtPolicyTerms";
            this.txtPolicyTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPolicyTerms.Size = new System.Drawing.Size(830, 150);
            this.txtPolicyTerms.TabIndex = 6;
            this.txtPolicyTerms.Text = "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(70)))), ((int)(((byte)(107)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(29, 380);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Policy";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnReset.Location = new System.Drawing.Point(225, 380);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reload";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // CancellationPolicyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Controls.Add(this.pnlContentCard);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "CancellationPolicyForm";
            this.Text = "Manage Booking Cancellation Policy";
            this.Load += new System.EventHandler(this.CancellationPolicyForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContentCard.ResumeLayout(false);
            this.pnlContentCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCutoffHours)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
