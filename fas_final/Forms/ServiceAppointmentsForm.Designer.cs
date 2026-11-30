namespace fas_final.Forms
{
    partial class ServiceAppointmentsForm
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
            this.pnlAvailabilityAlert = new System.Windows.Forms.Panel();
            this.lblAvailabilityAlert = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.lblPolicyNotice = new System.Windows.Forms.Label();
            this.btnCancelAppt = new System.Windows.Forms.Button();
            this.btnCancelStale = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnQuickStatus = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblCustomerPoints = new System.Windows.Forms.Label();
            this.cboLoyaltyDiscount = new System.Windows.Forms.ComboBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dtpScheduledDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboServiceType = new System.Windows.Forms.ComboBox();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.cboTechnician = new System.Windows.Forms.ComboBox();
            this.lblTechnician = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlEditor.SuspendLayout();
            this.grpEditor.SuspendLayout();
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
            this.lblStatusBadge.Location = new System.Drawing.Point(620, 12);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Size = new System.Drawing.Size(376, 28);
            this.lblStatusBadge.TabIndex = 2;
            this.lblStatusBadge.Text = "\u25CF Appointments Loaded";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(4, 34);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(530, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Book, schedule, and track customer service appointments. Auto-cancellation policy applies after 3 days of no response.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(2, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(438, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Book & Track Service Appointments";
            // 
            // pnlAvailabilityAlert
            // 
            this.pnlAvailabilityAlert.Controls.Add(this.lblAvailabilityAlert);
            this.pnlAvailabilityAlert.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAvailabilityAlert.Location = new System.Drawing.Point(12, 72);
            this.pnlAvailabilityAlert.Name = "pnlAvailabilityAlert";
            this.pnlAvailabilityAlert.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlAvailabilityAlert.Size = new System.Drawing.Size(996, 36);
            this.pnlAvailabilityAlert.TabIndex = 3;
            // 
            // lblAvailabilityAlert
            // 
            this.lblAvailabilityAlert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(244)))));
            this.lblAvailabilityAlert.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAvailabilityAlert.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvailabilityAlert.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAvailabilityAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblAvailabilityAlert.Location = new System.Drawing.Point(0, 4);
            this.lblAvailabilityAlert.Name = "lblAvailabilityAlert";
            this.lblAvailabilityAlert.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblAvailabilityAlert.Size = new System.Drawing.Size(996, 28);
            this.lblAvailabilityAlert.TabIndex = 0;
            this.lblAvailabilityAlert.Text = "Checking technician availability...";
            this.lblAvailabilityAlert.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Location = new System.Drawing.Point(12, 108);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.Size = new System.Drawing.Size(996, 322);
            this.dgvAppointments.TabIndex = 1;
            this.dgvAppointments.SelectionChanged += new System.EventHandler(this.dgvAppointments_SelectionChanged);
            // 
            // pnlEditor
            // 
            this.pnlEditor.Controls.Add(this.grpEditor);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEditor.Location = new System.Drawing.Point(12, 430);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlEditor.Size = new System.Drawing.Size(996, 198);
            this.pnlEditor.TabIndex = 2;
            // 
            // grpEditor
            // 
            this.grpEditor.BackColor = System.Drawing.Color.White;
            this.grpEditor.Controls.Add(this.btnCancelAppt);
            this.grpEditor.Controls.Add(this.lblPolicyNotice);
            this.grpEditor.Controls.Add(this.btnCancelStale);
            this.grpEditor.Controls.Add(this.btnRefresh);
            this.grpEditor.Controls.Add(this.btnClear);
            this.grpEditor.Controls.Add(this.btnDelete);
            this.grpEditor.Controls.Add(this.btnQuickStatus);
            this.grpEditor.Controls.Add(this.btnUpdate);
            this.grpEditor.Controls.Add(this.btnAdd);
            this.grpEditor.Controls.Add(this.lblCustomerPoints);
            this.grpEditor.Controls.Add(this.cboLoyaltyDiscount);
            this.grpEditor.Controls.Add(this.txtNotes);
            this.grpEditor.Controls.Add(this.lblNotes);
            this.grpEditor.Controls.Add(this.cboStatus);
            this.grpEditor.Controls.Add(this.lblStatus);
            this.grpEditor.Controls.Add(this.dtpScheduledDate);
            this.grpEditor.Controls.Add(this.lblDate);
            this.grpEditor.Controls.Add(this.cboServiceType);
            this.grpEditor.Controls.Add(this.lblServiceType);
            this.grpEditor.Controls.Add(this.cboTechnician);
            this.grpEditor.Controls.Add(this.lblTechnician);
            this.grpEditor.Controls.Add(this.cboCustomer);
            this.grpEditor.Controls.Add(this.lblCustomer);
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEditor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.grpEditor.Location = new System.Drawing.Point(0, 10);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(996, 188);
            this.grpEditor.TabIndex = 0;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Appointment Booking && Status Editor (Searchable Customer Dropdown)";
            // 
            // lblPolicyNotice
            // 
            this.lblPolicyNotice.AutoSize = true;
            this.lblPolicyNotice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblPolicyNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblPolicyNotice.Location = new System.Drawing.Point(15, 118);
            this.lblPolicyNotice.Name = "lblPolicyNotice";
            this.lblPolicyNotice.Size = new System.Drawing.Size(460, 15);
            this.lblPolicyNotice.TabIndex = 21;
            this.lblPolicyNotice.Text = "Cancellation Policy: Cutoff 24h prior. Late cancellations require Manager/Admin override.";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(15, 140);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(115, 30);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "+ Book Appt";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(138, 140);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 30);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update Details";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnQuickStatus
            // 
            this.btnQuickStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnQuickStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickStatus.FlatAppearance.BorderSize = 0;
            this.btnQuickStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickStatus.ForeColor = System.Drawing.Color.White;
            this.btnQuickStatus.Location = new System.Drawing.Point(256, 140);
            this.btnQuickStatus.Name = "btnQuickStatus";
            this.btnQuickStatus.Size = new System.Drawing.Size(125, 30);
            this.btnQuickStatus.TabIndex = 16;
            this.btnQuickStatus.Text = "Save Status Only";
            this.btnQuickStatus.UseVisualStyleBackColor = false;
            this.btnQuickStatus.Click += new System.EventHandler(this.btnQuickStatus_Click);
            // 
            // btnCancelStale
            // 
            this.btnCancelStale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnCancelStale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelStale.FlatAppearance.BorderSize = 0;
            this.btnCancelStale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelStale.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelStale.ForeColor = System.Drawing.Color.White;
            this.btnCancelStale.Location = new System.Drawing.Point(389, 140);
            this.btnCancelStale.Name = "btnCancelStale";
            this.btnCancelStale.Size = new System.Drawing.Size(145, 30);
            this.btnCancelStale.TabIndex = 17;
            this.btnCancelStale.Text = "3-Day Inactivity";
            this.btnCancelStale.UseVisualStyleBackColor = false;
            this.btnCancelStale.Click += new System.EventHandler(this.btnCancelStale_Click);
            // 
            // btnCancelAppt
            // 
            this.btnCancelAppt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCancelAppt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelAppt.FlatAppearance.BorderSize = 0;
            this.btnCancelAppt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAppt.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelAppt.ForeColor = System.Drawing.Color.White;
            this.btnCancelAppt.Location = new System.Drawing.Point(542, 140);
            this.btnCancelAppt.Name = "btnCancelAppt";
            this.btnCancelAppt.Size = new System.Drawing.Size(125, 30);
            this.btnCancelAppt.TabIndex = 18;
            this.btnCancelAppt.Text = "Cancel Appt";
            this.btnCancelAppt.UseVisualStyleBackColor = false;
            this.btnCancelAppt.Click += new System.EventHandler(this.btnCancelAppt_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(675, 140);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 30);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.Location = new System.Drawing.Point(768, 140);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.TabIndex = 20;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRefresh.Location = new System.Drawing.Point(870, 140);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 21;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotes.Location = new System.Drawing.Point(515, 92);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(450, 23);
            this.txtNotes.TabIndex = 13;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNotes.Location = new System.Drawing.Point(515, 75);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(97, 13);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "Work Notes / Unit";
            // 
            // lblCustomerPoints
            // 
            this.lblCustomerPoints.AutoSize = true;
            this.lblCustomerPoints.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCustomerPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomerPoints.Location = new System.Drawing.Point(170, 75);
            this.lblCustomerPoints.Name = "lblCustomerPoints";
            this.lblCustomerPoints.Size = new System.Drawing.Size(185, 13);
            this.lblCustomerPoints.TabIndex = 22;
            this.lblCustomerPoints.Text = "Loyalty Reward Discount (Select customer)";
            // 
            // cboLoyaltyDiscount
            // 
            this.cboLoyaltyDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoyaltyDiscount.DropDownWidth = 380;
            this.cboLoyaltyDiscount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboLoyaltyDiscount.FormattingEnabled = true;
            this.cboLoyaltyDiscount.Location = new System.Drawing.Point(170, 92);
            this.cboLoyaltyDiscount.Name = "cboLoyaltyDiscount";
            this.cboLoyaltyDiscount.Size = new System.Drawing.Size(330, 23);
            this.cboLoyaltyDiscount.TabIndex = 12;
            this.cboLoyaltyDiscount.SelectedIndexChanged += new System.EventHandler(this.cboLoyaltyDiscount_SelectedIndexChanged);
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Pending",
            "Confirmed",
            "In Progress",
            "Completed",
            "Cancelled",
            "Cancelled (3 Days No Response)"});
            this.cboStatus.Location = new System.Drawing.Point(15, 92);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(145, 23);
            this.cboStatus.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStatus.Location = new System.Drawing.Point(15, 75);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 13);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "Status";
            // 
            // dtpScheduledDate
            // 
            this.dtpScheduledDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpScheduledDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpScheduledDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpScheduledDate.Location = new System.Drawing.Point(785, 42);
            this.dtpScheduledDate.Name = "dtpScheduledDate";
            this.dtpScheduledDate.Size = new System.Drawing.Size(180, 23);
            this.dtpScheduledDate.TabIndex = 9;
            this.dtpScheduledDate.ValueChanged += new System.EventHandler(this.dtpScheduledDate_ValueChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDate.Location = new System.Drawing.Point(785, 25);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(86, 13);
            this.lblDate.TabIndex = 8;
            this.lblDate.Text = "Scheduled Date";
            // 
            // cboServiceType
            // 
            this.cboServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboServiceType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboServiceType.FormattingEnabled = true;
            this.cboServiceType.Items.AddRange(new object[] {
            "Installation",
            "Maintenance",
            "Repair"});
            this.cboServiceType.Location = new System.Drawing.Point(565, 42);
            this.cboServiceType.Name = "cboServiceType";
            this.cboServiceType.Size = new System.Drawing.Size(200, 23);
            this.cboServiceType.TabIndex = 7;
            this.cboServiceType.SelectedIndexChanged += new System.EventHandler(this.cboServiceType_SelectedIndexChanged);
            // 
            // lblServiceType
            // 
            this.lblServiceType.AutoSize = true;
            this.lblServiceType.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblServiceType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblServiceType.Location = new System.Drawing.Point(565, 25);
            this.lblServiceType.Name = "lblServiceType";
            this.lblServiceType.Size = new System.Drawing.Size(69, 13);
            this.lblServiceType.TabIndex = 6;
            this.lblServiceType.Text = "Service Type";
            // 
            // cboTechnician
            // 
            this.cboTechnician.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechnician.DropDownWidth = 320;
            this.cboTechnician.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTechnician.FormattingEnabled = true;
            this.cboTechnician.Location = new System.Drawing.Point(325, 42);
            this.cboTechnician.Name = "cboTechnician";
            this.cboTechnician.Size = new System.Drawing.Size(220, 23);
            this.cboTechnician.TabIndex = 5;
            this.cboTechnician.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cboTechnician_DrawItem);
            this.cboTechnician.SelectedIndexChanged += new System.EventHandler(this.cboTechnician_SelectedIndexChanged);
            // 
            // lblTechnician
            // 
            this.lblTechnician.AutoSize = true;
            this.lblTechnician.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTechnician.Location = new System.Drawing.Point(325, 25);
            this.lblTechnician.Name = "lblTechnician";
            this.lblTechnician.Size = new System.Drawing.Size(107, 13);
            this.lblTechnician.TabIndex = 4;
            this.lblTechnician.Text = "Assigned Technician";
            // 
            // cboCustomer
            // 
            this.cboCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(15, 42);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(290, 23);
            this.cboCustomer.TabIndex = 1;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomer.Location = new System.Drawing.Point(15, 25);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(155, 13);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer (Search or Select)";
            // 
            // ServiceAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlAvailabilityAlert);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ServiceAppointmentsForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "ServiceAppointmentsForm";
            this.Load += new System.EventHandler(this.ServiceAppointmentsForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlEditor.ResumeLayout(false);
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlAvailabilityAlert;
        private System.Windows.Forms.Label lblAvailabilityAlert;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblCustomerPoints;
        private System.Windows.Forms.ComboBox cboLoyaltyDiscount;
        private System.Windows.Forms.Label lblTechnician;
        private System.Windows.Forms.ComboBox cboTechnician;
        private System.Windows.Forms.Label lblServiceType;
        private System.Windows.Forms.ComboBox cboServiceType;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpScheduledDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnQuickStatus;
        private System.Windows.Forms.Button btnCancelStale;
        private System.Windows.Forms.Button btnCancelAppt;
        private System.Windows.Forms.Label lblPolicyNotice;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
    }
}
