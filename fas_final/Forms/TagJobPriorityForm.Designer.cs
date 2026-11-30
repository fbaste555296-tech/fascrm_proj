namespace fas_final.Forms
{
    partial class TagJobPriorityForm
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
        private System.Windows.Forms.Label lblTech;
        private System.Windows.Forms.Label lblTechVal;
        private System.Windows.Forms.Label lblCurrentPriority;
        private System.Windows.Forms.Label lblCurrentPriorityVal;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cboPriority;
        private System.Windows.Forms.Button btnSavePriority;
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
            this.btnSavePriority = new System.Windows.Forms.Button();
            this.cboPriority = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.lblCurrentPriorityVal = new System.Windows.Forms.Label();
            this.lblCurrentPriority = new System.Windows.Forms.Label();
            this.lblTechVal = new System.Windows.Forms.Label();
            this.lblTech = new System.Windows.Forms.Label();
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
            this.lblSubtitle.Text = "Designate high-priority customer cooling emergencies and VIP dispatch queues";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(217, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tag Service Job Priority";
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnSavePriority);
            this.pnlEditor.Controls.Add(this.cboPriority);
            this.pnlEditor.Controls.Add(this.lblPriority);
            this.pnlEditor.Controls.Add(this.lblCurrentPriorityVal);
            this.pnlEditor.Controls.Add(this.lblCurrentPriority);
            this.pnlEditor.Controls.Add(this.lblTechVal);
            this.pnlEditor.Controls.Add(this.lblTech);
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
            this.pnlEditor.Size = new System.Drawing.Size(950, 130);
            this.pnlEditor.TabIndex = 1;
            // 
            // btnSavePriority
            // 
            this.btnSavePriority.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePriority.AutoSize = true;
            this.btnSavePriority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnSavePriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePriority.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSavePriority.ForeColor = System.Drawing.Color.White;
            this.btnSavePriority.Location = new System.Drawing.Point(760, 65);
            this.btnSavePriority.Name = "btnSavePriority";
            this.btnSavePriority.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnSavePriority.Size = new System.Drawing.Size(165, 42);
            this.btnSavePriority.TabIndex = 12;
            this.btnSavePriority.Text = "Save Priority";
            this.btnSavePriority.UseVisualStyleBackColor = false;
            this.btnSavePriority.Click += new System.EventHandler(this.btnSavePriority_Click);
            // 
            // cboPriority
            // 
            this.cboPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPriority.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cboPriority.FormattingEnabled = true;
            this.cboPriority.Location = new System.Drawing.Point(520, 75);
            this.cboPriority.Name = "cboPriority";
            this.cboPriority.Size = new System.Drawing.Size(180, 25);
            this.cboPriority.TabIndex = 11;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPriority.Location = new System.Drawing.Point(517, 55);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(107, 15);
            this.lblPriority.TabIndex = 10;
            this.lblPriority.Text = "Assign Priority:";
            // 
            // lblCurrentPriorityVal
            // 
            this.lblCurrentPriorityVal.AutoSize = true;
            this.lblCurrentPriorityVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPriorityVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblCurrentPriorityVal.Location = new System.Drawing.Point(520, 28);
            this.lblCurrentPriorityVal.Name = "lblCurrentPriorityVal";
            this.lblCurrentPriorityVal.Size = new System.Drawing.Size(12, 15);
            this.lblCurrentPriorityVal.TabIndex = 9;
            this.lblCurrentPriorityVal.Text = "-";
            // 
            // lblCurrentPriority
            // 
            this.lblCurrentPriority.AutoSize = true;
            this.lblCurrentPriority.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCurrentPriority.Location = new System.Drawing.Point(517, 8);
            this.lblCurrentPriority.Name = "lblCurrentPriority";
            this.lblCurrentPriority.Size = new System.Drawing.Size(95, 15);
            this.lblCurrentPriority.TabIndex = 8;
            this.lblCurrentPriority.Text = "Current Priority:";
            // 
            // lblTechVal
            // 
            this.lblTechVal.AutoSize = true;
            this.lblTechVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTechVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTechVal.Location = new System.Drawing.Point(100, 102);
            this.lblTechVal.Name = "lblTechVal";
            this.lblTechVal.Size = new System.Drawing.Size(12, 15);
            this.lblTechVal.TabIndex = 7;
            this.lblTechVal.Text = "-";
            // 
            // lblTech
            // 
            this.lblTech.AutoSize = true;
            this.lblTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTech.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTech.Location = new System.Drawing.Point(17, 102);
            this.lblTech.Name = "lblTech";
            this.lblTech.Size = new System.Drawing.Size(69, 15);
            this.lblTech.TabIndex = 6;
            this.lblTech.Text = "Technician:";
            // 
            // lblServiceTypeVal
            // 
            this.lblServiceTypeVal.AutoSize = true;
            this.lblServiceTypeVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblServiceTypeVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblServiceTypeVal.Location = new System.Drawing.Point(100, 78);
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
            this.lblServiceType.Location = new System.Drawing.Point(17, 78);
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
            this.lblCustomerVal.Location = new System.Drawing.Point(100, 56);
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
            this.lblCustomer.Location = new System.Drawing.Point(17, 56);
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
            this.cboJobSelector.Size = new System.Drawing.Size(460, 23);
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
            this.dgvJobs.Location = new System.Drawing.Point(0, 202);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.RowTemplate.Height = 24;
            this.dgvJobs.Size = new System.Drawing.Size(950, 438);
            this.dgvJobs.TabIndex = 2;
            this.dgvJobs.SelectionChanged += new System.EventHandler(this.dgvJobs_SelectionChanged);
            // 
            // TagJobPriorityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TagJobPriorityForm";
            this.Text = "Tag Service Job Priority";
            this.Load += new System.EventHandler(this.TagJobPriorityForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
