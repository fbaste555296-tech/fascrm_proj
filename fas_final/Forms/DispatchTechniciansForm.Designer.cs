namespace fas_final.Forms
{
    partial class DispatchTechniciansForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblSelectJob;
        private System.Windows.Forms.ComboBox cboJobSelector;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblCustomerVal;
        private System.Windows.Forms.Label lblServiceType;
        private System.Windows.Forms.Label lblServiceTypeVal;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblAddressVal;
        private System.Windows.Forms.Label lblCurrentTech;
        private System.Windows.Forms.Label lblCurrentTechVal;
        private System.Windows.Forms.Label lblAssignTech;
        private System.Windows.Forms.ComboBox cboTechnician;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtInstructions;
        private System.Windows.Forms.Button btnDispatch;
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
            this.btnDispatch = new System.Windows.Forms.Button();
            this.txtInstructions = new System.Windows.Forms.TextBox();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.cboTechnician = new System.Windows.Forms.ComboBox();
            this.lblAssignTech = new System.Windows.Forms.Label();
            this.lblCurrentTechVal = new System.Windows.Forms.Label();
            this.lblCurrentTech = new System.Windows.Forms.Label();
            this.lblAddressVal = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblServiceTypeVal = new System.Windows.Forms.Label();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.lblCustomerVal = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cboJobSelector = new System.Windows.Forms.ComboBox();
            this.lblSelectJob = new System.Windows.Forms.Label();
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
            this.lblSubtitle.Size = new System.Drawing.Size(430, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Assign scheduled service appointments to nearest available branch technicians";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(193, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dispatch Technicians";
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnDispatch);
            this.pnlEditor.Controls.Add(this.txtInstructions);
            this.pnlEditor.Controls.Add(this.lblInstructions);
            this.pnlEditor.Controls.Add(this.cboTechnician);
            this.pnlEditor.Controls.Add(this.lblAssignTech);
            this.pnlEditor.Controls.Add(this.lblCurrentTechVal);
            this.pnlEditor.Controls.Add(this.lblCurrentTech);
            this.pnlEditor.Controls.Add(this.lblAddressVal);
            this.pnlEditor.Controls.Add(this.lblAddress);
            this.pnlEditor.Controls.Add(this.lblServiceTypeVal);
            this.pnlEditor.Controls.Add(this.lblServiceType);
            this.pnlEditor.Controls.Add(this.lblCustomerVal);
            this.pnlEditor.Controls.Add(this.lblCustomer);
            this.pnlEditor.Controls.Add(this.cboJobSelector);
            this.pnlEditor.Controls.Add(this.lblSelectJob);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(0, 72);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlEditor.Size = new System.Drawing.Size(950, 150);
            this.pnlEditor.TabIndex = 1;
            // 
            // btnDispatch
            // 
            this.btnDispatch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDispatch.AutoSize = true;
            this.btnDispatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnDispatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDispatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDispatch.ForeColor = System.Drawing.Color.White;
            this.btnDispatch.Location = new System.Drawing.Point(740, 85);
            this.btnDispatch.Name = "btnDispatch";
            this.btnDispatch.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnDispatch.Size = new System.Drawing.Size(185, 42);
            this.btnDispatch.TabIndex = 14;
            this.btnDispatch.Text = "Dispatch Technician";
            this.btnDispatch.UseVisualStyleBackColor = false;
            this.btnDispatch.Click += new System.EventHandler(this.btnDispatch_Click);
            // 
            // txtInstructions
            // 
            this.txtInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInstructions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtInstructions.Location = new System.Drawing.Point(400, 85);
            this.txtInstructions.Multiline = true;
            this.txtInstructions.Name = "txtInstructions";
            this.txtInstructions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInstructions.Size = new System.Drawing.Size(320, 50);
            this.txtInstructions.TabIndex = 13;
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblInstructions.Location = new System.Drawing.Point(397, 65);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(125, 15);
            this.lblInstructions.TabIndex = 12;
            this.lblInstructions.Text = "Dispatch Instructions:";
            // 
            // cboTechnician
            // 
            this.cboTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechnician.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTechnician.FormattingEnabled = true;
            this.cboTechnician.Location = new System.Drawing.Point(400, 26);
            this.cboTechnician.Name = "cboTechnician";
            this.cboTechnician.Size = new System.Drawing.Size(260, 23);
            this.cboTechnician.TabIndex = 11;
            // 
            // lblAssignTech
            // 
            this.lblAssignTech.AutoSize = true;
            this.lblAssignTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAssignTech.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAssignTech.Location = new System.Drawing.Point(397, 8);
            this.lblAssignTech.Name = "lblAssignTech";
            this.lblAssignTech.Size = new System.Drawing.Size(183, 15);
            this.lblAssignTech.TabIndex = 10;
            this.lblAssignTech.Text = "Assign Technician (Specialty Matched):";
            // 
            // lblCurrentTechVal
            // 
            this.lblCurrentTechVal.AutoSize = true;
            this.lblCurrentTechVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentTechVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblCurrentTechVal.Location = new System.Drawing.Point(100, 120);
            this.lblCurrentTechVal.Name = "lblCurrentTechVal";
            this.lblCurrentTechVal.Size = new System.Drawing.Size(12, 15);
            this.lblCurrentTechVal.TabIndex = 9;
            this.lblCurrentTechVal.Text = "-";
            // 
            // lblCurrentTech
            // 
            this.lblCurrentTech.AutoSize = true;
            this.lblCurrentTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentTech.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCurrentTech.Location = new System.Drawing.Point(17, 120);
            this.lblCurrentTech.Name = "lblCurrentTech";
            this.lblCurrentTech.Size = new System.Drawing.Size(81, 15);
            this.lblCurrentTech.TabIndex = 8;
            this.lblCurrentTech.Text = "Current Tech:";
            // 
            // lblAddressVal
            // 
            this.lblAddressVal.AutoSize = true;
            this.lblAddressVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAddressVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAddressVal.Location = new System.Drawing.Point(100, 95);
            this.lblAddressVal.Name = "lblAddressVal";
            this.lblAddressVal.Size = new System.Drawing.Size(12, 15);
            this.lblAddressVal.TabIndex = 7;
            this.lblAddressVal.Text = "-";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAddress.Location = new System.Drawing.Point(17, 95);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(54, 15);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Address:";
            // 
            // lblServiceTypeVal
            // 
            this.lblServiceTypeVal.AutoSize = true;
            this.lblServiceTypeVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblServiceTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblServiceTypeVal.Location = new System.Drawing.Point(100, 72);
            this.lblServiceTypeVal.Name = "lblServiceTypeVal";
            this.lblServiceTypeVal.Size = new System.Drawing.Size(12, 15);
            this.lblServiceTypeVal.TabIndex = 5;
            this.lblServiceTypeVal.Text = "-";
            // 
            // lblServiceType
            // 
            this.lblServiceType.AutoSize = true;
            this.lblServiceType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblServiceType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblServiceType.Location = new System.Drawing.Point(17, 72);
            this.lblServiceType.Name = "lblServiceType";
            this.lblServiceType.Size = new System.Drawing.Size(51, 15);
            this.lblServiceType.TabIndex = 4;
            this.lblServiceType.Text = "Service:";
            // 
            // lblCustomerVal
            // 
            this.lblCustomerVal.AutoSize = true;
            this.lblCustomerVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCustomerVal.Location = new System.Drawing.Point(100, 50);
            this.lblCustomerVal.Name = "lblCustomerVal";
            this.lblCustomerVal.Size = new System.Drawing.Size(12, 15);
            this.lblCustomerVal.TabIndex = 3;
            this.lblCustomerVal.Text = "-";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomer.Location = new System.Drawing.Point(17, 50);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(63, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer:";
            // 
            // cboJobSelector
            // 
            this.cboJobSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboJobSelector.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboJobSelector.FormattingEnabled = true;
            this.cboJobSelector.Location = new System.Drawing.Point(20, 26);
            this.cboJobSelector.Name = "cboJobSelector";
            this.cboJobSelector.Size = new System.Drawing.Size(340, 23);
            this.cboJobSelector.TabIndex = 1;
            this.cboJobSelector.SelectedIndexChanged += new System.EventHandler(this.cboJobSelector_SelectedIndexChanged);
            // 
            // lblSelectJob
            // 
            this.lblSelectJob.AutoSize = true;
            this.lblSelectJob.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectJob.Location = new System.Drawing.Point(17, 8);
            this.lblSelectJob.Name = "lblSelectJob";
            this.lblSelectJob.Size = new System.Drawing.Size(125, 15);
            this.lblSelectJob.TabIndex = 0;
            this.lblSelectJob.Text = "Select Work Order / Job:";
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
            this.dgvJobs.SelectionChanged += new System.EventHandler(this.dgvJobs_SelectionChanged);
            // 
            // DispatchTechniciansForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DispatchTechniciansForm";
            this.Text = "Dispatch Technicians";
            this.Load += new System.EventHandler(this.DispatchTechniciansForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
