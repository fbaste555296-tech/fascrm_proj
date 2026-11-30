namespace fas_final.Forms
{
    partial class CreateAssignJobsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblServiceType;
        private System.Windows.Forms.ComboBox cboServiceType;
        private System.Windows.Forms.Label lblTechnician;
        private System.Windows.Forms.ComboBox cboTechnician;
        private System.Windows.Forms.Label lblTechStatus;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.DateTimePicker dtpScheduledDate;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cboPriority;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnCreateJob;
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
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.btnCreateJob = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.cboPriority = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.dtpScheduledDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblTechStatus = new System.Windows.Forms.Label();
            this.cboTechnician = new System.Windows.Forms.ComboBox();
            this.lblTechnician = new System.Windows.Forms.Label();
            this.cboServiceType = new System.Windows.Forms.ComboBox();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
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
            this.lblSubtitle.Size = new System.Drawing.Size(460, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create work orders, assign specialized branch technicians, and prevent double booking";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(268, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Create & Assign Service Jobs";
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnCreateJob);
            this.pnlEditor.Controls.Add(this.txtNotes);
            this.pnlEditor.Controls.Add(this.lblNotes);
            this.pnlEditor.Controls.Add(this.cboPriority);
            this.pnlEditor.Controls.Add(this.lblPriority);
            this.pnlEditor.Controls.Add(this.dtpScheduledDate);
            this.pnlEditor.Controls.Add(this.lblDateTime);
            this.pnlEditor.Controls.Add(this.lblTechStatus);
            this.pnlEditor.Controls.Add(this.cboTechnician);
            this.pnlEditor.Controls.Add(this.lblTechnician);
            this.pnlEditor.Controls.Add(this.cboServiceType);
            this.pnlEditor.Controls.Add(this.lblServiceType);
            this.pnlEditor.Controls.Add(this.cboCustomer);
            this.pnlEditor.Controls.Add(this.lblCustomer);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(0, 72);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlEditor.Size = new System.Drawing.Size(950, 150);
            this.pnlEditor.TabIndex = 1;
            // 
            // btnCreateJob
            // 
            this.btnCreateJob.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateJob.AutoSize = true;
            this.btnCreateJob.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnCreateJob.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateJob.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCreateJob.ForeColor = System.Drawing.Color.White;
            this.btnCreateJob.UseMnemonic = false;
            this.btnCreateJob.Location = new System.Drawing.Point(740, 85);
            this.btnCreateJob.Name = "btnCreateJob";
            this.btnCreateJob.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnCreateJob.Size = new System.Drawing.Size(185, 42);
            this.btnCreateJob.TabIndex = 13;
            this.btnCreateJob.Text = "Create & Assign Job";
            this.btnCreateJob.UseVisualStyleBackColor = false;
            this.btnCreateJob.Click += new System.EventHandler(this.btnCreateJob_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotes.Location = new System.Drawing.Point(400, 95);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(320, 42);
            this.txtNotes.TabIndex = 12;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNotes.Location = new System.Drawing.Point(397, 78);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(89, 15);
            this.lblNotes.TabIndex = 11;
            this.lblNotes.Text = "Job Instructions:";
            // 
            // cboPriority
            // 
            this.cboPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPriority.FormattingEnabled = true;
            this.cboPriority.Location = new System.Drawing.Point(620, 26);
            this.cboPriority.Name = "cboPriority";
            this.cboPriority.Size = new System.Drawing.Size(120, 23);
            this.cboPriority.TabIndex = 10;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPriority.Location = new System.Drawing.Point(617, 8);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(51, 15);
            this.lblPriority.TabIndex = 9;
            this.lblPriority.Text = "Priority:";
            // 
            // dtpScheduledDate
            // 
            this.dtpScheduledDate.CustomFormat = "yyyy-MM-dd  hh:mm tt";
            this.dtpScheduledDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpScheduledDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpScheduledDate.Location = new System.Drawing.Point(400, 26);
            this.dtpScheduledDate.Name = "dtpScheduledDate";
            this.dtpScheduledDate.Size = new System.Drawing.Size(200, 23);
            this.dtpScheduledDate.TabIndex = 8;
            this.dtpScheduledDate.ValueChanged += new System.EventHandler(this.dtpScheduledDate_ValueChanged);
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDateTime.Location = new System.Drawing.Point(397, 8);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(124, 15);
            this.lblDateTime.TabIndex = 7;
            this.lblDateTime.Text = "Scheduled Date / Time:";
            // 
            // lblTechStatus
            // 
            this.lblTechStatus.AutoSize = true;
            this.lblTechStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTechStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblTechStatus.Location = new System.Drawing.Point(180, 122);
            this.lblTechStatus.Name = "lblTechStatus";
            this.lblTechStatus.Size = new System.Drawing.Size(100, 13);
            this.lblTechStatus.TabIndex = 6;
            this.lblTechStatus.Text = "\u2713 Technicians filtered";
            // 
            // cboTechnician
            // 
            this.cboTechnician.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechnician.DropDownWidth = 320;
            this.cboTechnician.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTechnician.FormattingEnabled = true;
            this.cboTechnician.Location = new System.Drawing.Point(180, 95);
            this.cboTechnician.Name = "cboTechnician";
            this.cboTechnician.Size = new System.Drawing.Size(200, 23);
            this.cboTechnician.TabIndex = 5;
            this.cboTechnician.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cboTechnician_DrawItem);
            this.cboTechnician.SelectedIndexChanged += new System.EventHandler(this.cboTechnician_SelectedIndexChanged);
            // 
            // lblTechnician
            // 
            this.lblTechnician.AutoSize = true;
            this.lblTechnician.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTechnician.Location = new System.Drawing.Point(177, 78);
            this.lblTechnician.Name = "lblTechnician";
            this.lblTechnician.Size = new System.Drawing.Size(116, 15);
            this.lblTechnician.TabIndex = 4;
            this.lblTechnician.Text = "Assigned Technician:";
            // 
            // cboServiceType
            // 
            this.cboServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboServiceType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboServiceType.FormattingEnabled = true;
            this.cboServiceType.Location = new System.Drawing.Point(20, 95);
            this.cboServiceType.Name = "cboServiceType";
            this.cboServiceType.Size = new System.Drawing.Size(140, 23);
            this.cboServiceType.TabIndex = 3;
            this.cboServiceType.SelectedIndexChanged += new System.EventHandler(this.cboServiceType_SelectedIndexChanged);
            // 
            // lblServiceType
            // 
            this.lblServiceType.AutoSize = true;
            this.lblServiceType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblServiceType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblServiceType.Location = new System.Drawing.Point(17, 78);
            this.lblServiceType.Name = "lblServiceType";
            this.lblServiceType.Size = new System.Drawing.Size(77, 15);
            this.lblServiceType.TabIndex = 2;
            this.lblServiceType.Text = "Service Type:";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(20, 26);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(360, 23);
            this.cboCustomer.TabIndex = 1;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCustomer.Location = new System.Drawing.Point(17, 8);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(235, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Select Customer / Booked Appointment:";
            // 
            // dgvJobs
            // 
            this.dgvJobs.BackgroundColor = System.Drawing.Color.White;
            this.dgvJobs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJobs.Location = new System.Drawing.Point(0, 222);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.RowTemplate.Height = 24;
            this.dgvJobs.Size = new System.Drawing.Size(950, 418);
            this.dgvJobs.TabIndex = 2;
            // 
            // CreateAssignJobsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "CreateAssignJobsForm";
            this.Text = "Create and Assign Service Jobs";
            this.Load += new System.EventHandler(this.CreateAssignJobsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
