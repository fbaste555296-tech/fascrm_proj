namespace fas_final.Forms
{
    partial class InventoryRestockForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblSelectPart;
        private System.Windows.Forms.ComboBox cboPartSelector;
        private System.Windows.Forms.Label lblPartName;
        private System.Windows.Forms.Label lblPartNameVal;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblCategoryVal;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblStockVal;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.Label lblReorderVal;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblPriceVal;
        private System.Windows.Forms.Label lblReorderAlert;
        private System.Windows.Forms.Label lblRestockQty;
        private System.Windows.Forms.NumericUpDown numRestockQty;
        private System.Windows.Forms.Button btnRestock;
        private System.Windows.Forms.Panel pnlAddNewItem;
        private System.Windows.Forms.Label lblNewItemHeader;
        private System.Windows.Forms.Label lblNewPartCode;
        private System.Windows.Forms.TextBox txtNewPartCode;
        private System.Windows.Forms.Label lblNewPartName;
        private System.Windows.Forms.TextBox txtNewPartName;
        private System.Windows.Forms.Label lblNewCategory;
        private System.Windows.Forms.ComboBox cboNewCategory;
        private System.Windows.Forms.Label lblNewUnitPrice;
        private System.Windows.Forms.NumericUpDown numNewUnitPrice;
        private System.Windows.Forms.Label lblNewStockQty;
        private System.Windows.Forms.NumericUpDown numNewStockQty;
        private System.Windows.Forms.Label lblNewReorderPoint;
        private System.Windows.Forms.NumericUpDown numNewReorderPoint;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvParts;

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
            this.pnlAddNewItem = new System.Windows.Forms.Panel();
            this.lblNewItemHeader = new System.Windows.Forms.Label();
            this.lblNewPartCode = new System.Windows.Forms.Label();
            this.txtNewPartCode = new System.Windows.Forms.TextBox();
            this.lblNewPartName = new System.Windows.Forms.Label();
            this.txtNewPartName = new System.Windows.Forms.TextBox();
            this.lblNewCategory = new System.Windows.Forms.Label();
            this.cboNewCategory = new System.Windows.Forms.ComboBox();
            this.lblNewUnitPrice = new System.Windows.Forms.Label();
            this.numNewUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblNewStockQty = new System.Windows.Forms.Label();
            this.numNewStockQty = new System.Windows.Forms.NumericUpDown();
            this.lblNewReorderPoint = new System.Windows.Forms.Label();
            this.numNewReorderPoint = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnRestock = new System.Windows.Forms.Button();
            this.numRestockQty = new System.Windows.Forms.NumericUpDown();
            this.lblRestockQty = new System.Windows.Forms.Label();
            this.lblReorderAlert = new System.Windows.Forms.Label();
            this.lblPriceVal = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblReorderVal = new System.Windows.Forms.Label();
            this.lblReorder = new System.Windows.Forms.Label();
            this.lblStockVal = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCategoryVal = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblPartNameVal = new System.Windows.Forms.Label();
            this.lblPartName = new System.Windows.Forms.Label();
            this.cboPartSelector = new System.Windows.Forms.ComboBox();
            this.lblSelectPart = new System.Windows.Forms.Label();
            this.dgvParts = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            this.pnlAddNewItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRestockQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewStockQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewReorderPoint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).BeginInit();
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
            this.lblSubtitle.Text = "Monitor aircon spare parts, refrigerants, and replenish inventory stock levels";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(170, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Inventory Restock";
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnRestock);
            this.pnlEditor.Controls.Add(this.numRestockQty);
            this.pnlEditor.Controls.Add(this.lblRestockQty);
            this.pnlEditor.Controls.Add(this.lblReorderAlert);
            this.pnlEditor.Controls.Add(this.lblPriceVal);
            this.pnlEditor.Controls.Add(this.lblPrice);
            this.pnlEditor.Controls.Add(this.lblReorderVal);
            this.pnlEditor.Controls.Add(this.lblReorder);
            this.pnlEditor.Controls.Add(this.lblStockVal);
            this.pnlEditor.Controls.Add(this.lblStock);
            this.pnlEditor.Controls.Add(this.lblCategoryVal);
            this.pnlEditor.Controls.Add(this.lblCategory);
            this.pnlEditor.Controls.Add(this.lblPartNameVal);
            this.pnlEditor.Controls.Add(this.lblPartName);
            this.pnlEditor.Controls.Add(this.cboPartSelector);
            this.pnlEditor.Controls.Add(this.lblSelectPart);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(0, 72);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlEditor.Size = new System.Drawing.Size(950, 140);
            this.pnlEditor.TabIndex = 1;
            // 
            // btnRestock
            // 
            this.btnRestock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRestock.AutoSize = true;
            this.btnRestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.btnRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRestock.ForeColor = System.Drawing.Color.White;
            this.btnRestock.Location = new System.Drawing.Point(760, 75);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnRestock.Size = new System.Drawing.Size(165, 42);
            this.btnRestock.TabIndex = 15;
            this.btnRestock.Text = "Restock Item";
            this.btnRestock.UseVisualStyleBackColor = false;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            // 
            // numRestockQty
            // 
            this.numRestockQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numRestockQty.Location = new System.Drawing.Point(520, 85);
            this.numRestockQty.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numRestockQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRestockQty.Name = "numRestockQty";
            this.numRestockQty.Size = new System.Drawing.Size(120, 24);
            this.numRestockQty.TabIndex = 14;
            this.numRestockQty.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblRestockQty
            // 
            this.lblRestockQty.AutoSize = true;
            this.lblRestockQty.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRestockQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblRestockQty.Location = new System.Drawing.Point(517, 65);
            this.lblRestockQty.Name = "lblRestockQty";
            this.lblRestockQty.Size = new System.Drawing.Size(107, 15);
            this.lblRestockQty.TabIndex = 13;
            this.lblRestockQty.Text = "Restock Quantity:";
            // 
            // lblReorderAlert
            // 
            this.lblReorderAlert.AutoSize = true;
            this.lblReorderAlert.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblReorderAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblReorderAlert.Location = new System.Drawing.Point(517, 28);
            this.lblReorderAlert.Name = "lblReorderAlert";
            this.lblReorderAlert.Size = new System.Drawing.Size(120, 13);
            this.lblReorderAlert.TabIndex = 12;
            this.lblReorderAlert.Text = "LOW STOCK ALERT";
            this.lblReorderAlert.Visible = false;
            // 
            // lblPriceVal
            // 
            this.lblPriceVal.AutoSize = true;
            this.lblPriceVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPriceVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblPriceVal.Location = new System.Drawing.Point(340, 95);
            this.lblPriceVal.Name = "lblPriceVal";
            this.lblPriceVal.Size = new System.Drawing.Size(12, 15);
            this.lblPriceVal.TabIndex = 11;
            this.lblPriceVal.Text = "-";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPrice.Location = new System.Drawing.Point(260, 95);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(64, 15);
            this.lblPrice.TabIndex = 10;
            this.lblPrice.Text = "Unit Price:";
            // 
            // lblReorderVal
            // 
            this.lblReorderVal.AutoSize = true;
            this.lblReorderVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReorderVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblReorderVal.Location = new System.Drawing.Point(340, 70);
            this.lblReorderVal.Name = "lblReorderVal";
            this.lblReorderVal.Size = new System.Drawing.Size(12, 15);
            this.lblReorderVal.TabIndex = 9;
            this.lblReorderVal.Text = "-";
            // 
            // lblReorder
            // 
            this.lblReorder.AutoSize = true;
            this.lblReorder.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReorder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblReorder.Location = new System.Drawing.Point(260, 70);
            this.lblReorder.Name = "lblReorder";
            this.lblReorder.Size = new System.Drawing.Size(78, 15);
            this.lblReorder.TabIndex = 8;
            this.lblReorder.Text = "Reorder Pnt:";
            // 
            // lblStockVal
            // 
            this.lblStockVal.AutoSize = true;
            this.lblStockVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStockVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblStockVal.Location = new System.Drawing.Point(95, 115);
            this.lblStockVal.Name = "lblStockVal";
            this.lblStockVal.Size = new System.Drawing.Size(12, 15);
            this.lblStockVal.TabIndex = 7;
            this.lblStockVal.Text = "-";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStock.Location = new System.Drawing.Point(17, 115);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(42, 15);
            this.lblStock.TabIndex = 6;
            this.lblStock.Text = "Stock:";
            // 
            // lblCategoryVal
            // 
            this.lblCategoryVal.AutoSize = true;
            this.lblCategoryVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCategoryVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCategoryVal.Location = new System.Drawing.Point(95, 92);
            this.lblCategoryVal.Name = "lblCategoryVal";
            this.lblCategoryVal.Size = new System.Drawing.Size(12, 15);
            this.lblCategoryVal.TabIndex = 5;
            this.lblCategoryVal.Text = "-";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCategory.Location = new System.Drawing.Point(17, 92);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(60, 15);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Category:";
            // 
            // lblPartNameVal
            // 
            this.lblPartNameVal.AutoSize = true;
            this.lblPartNameVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPartNameVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblPartNameVal.Location = new System.Drawing.Point(95, 70);
            this.lblPartNameVal.Name = "lblPartNameVal";
            this.lblPartNameVal.Size = new System.Drawing.Size(12, 15);
            this.lblPartNameVal.TabIndex = 3;
            this.lblPartNameVal.Text = "-";
            // 
            // lblPartName
            // 
            this.lblPartName.AutoSize = true;
            this.lblPartName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPartName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPartName.Location = new System.Drawing.Point(17, 70);
            this.lblPartName.Name = "lblPartName";
            this.lblPartName.Size = new System.Drawing.Size(70, 15);
            this.lblPartName.TabIndex = 2;
            this.lblPartName.Text = "Part Name:";
            // 
            // cboPartSelector
            // 
            this.cboPartSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPartSelector.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPartSelector.FormattingEnabled = true;
            this.cboPartSelector.Location = new System.Drawing.Point(20, 26);
            this.cboPartSelector.Name = "cboPartSelector";
            this.cboPartSelector.Size = new System.Drawing.Size(460, 23);
            this.cboPartSelector.TabIndex = 1;
            this.cboPartSelector.SelectedIndexChanged += new System.EventHandler(this.cboPartSelector_SelectedIndexChanged);
            // 
            // lblSelectPart
            // 
            this.lblSelectPart.AutoSize = true;
            this.lblSelectPart.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectPart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectPart.Location = new System.Drawing.Point(17, 8);
            this.lblSelectPart.Name = "lblSelectPart";
            this.lblSelectPart.Size = new System.Drawing.Size(155, 15);
            this.lblSelectPart.TabIndex = 0;
            this.lblSelectPart.Text = "Select Inventory Part / SKU:";
            // 
            // pnlAddNewItem
            // 
            this.pnlAddNewItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAddNewItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddNewItem.Controls.Add(this.lblNewItemHeader);
            this.pnlAddNewItem.Controls.Add(this.lblNewPartCode);
            this.pnlAddNewItem.Controls.Add(this.txtNewPartCode);
            this.pnlAddNewItem.Controls.Add(this.lblNewPartName);
            this.pnlAddNewItem.Controls.Add(this.txtNewPartName);
            this.pnlAddNewItem.Controls.Add(this.lblNewCategory);
            this.pnlAddNewItem.Controls.Add(this.cboNewCategory);
            this.pnlAddNewItem.Controls.Add(this.lblNewUnitPrice);
            this.pnlAddNewItem.Controls.Add(this.numNewUnitPrice);
            this.pnlAddNewItem.Controls.Add(this.lblNewStockQty);
            this.pnlAddNewItem.Controls.Add(this.numNewStockQty);
            this.pnlAddNewItem.Controls.Add(this.lblNewReorderPoint);
            this.pnlAddNewItem.Controls.Add(this.numNewReorderPoint);
            this.pnlAddNewItem.Controls.Add(this.btnAddItem);
            this.pnlAddNewItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAddNewItem.Location = new System.Drawing.Point(0, 212);
            this.pnlAddNewItem.Name = "pnlAddNewItem";
            this.pnlAddNewItem.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlAddNewItem.Size = new System.Drawing.Size(950, 92);
            this.pnlAddNewItem.TabIndex = 2;
            // 
            // lblNewItemHeader
            // 
            this.lblNewItemHeader.AutoSize = true;
            this.lblNewItemHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNewItemHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNewItemHeader.Location = new System.Drawing.Point(16, 8);
            this.lblNewItemHeader.Name = "lblNewItemHeader";
            this.lblNewItemHeader.Size = new System.Drawing.Size(262, 15);
            this.lblNewItemHeader.TabIndex = 0;
            this.lblNewItemHeader.Text = "+ ADD NEW INVENTORY ITEM / SKU (CATALOG)";
            // 
            // lblNewPartCode
            // 
            this.lblNewPartCode.AutoSize = true;
            this.lblNewPartCode.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewPartCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewPartCode.Location = new System.Drawing.Point(16, 30);
            this.lblNewPartCode.Name = "lblNewPartCode";
            this.lblNewPartCode.Size = new System.Drawing.Size(89, 13);
            this.lblNewPartCode.TabIndex = 1;
            this.lblNewPartCode.Text = "Part Code / SKU:";
            // 
            // txtNewPartCode
            // 
            this.txtNewPartCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewPartCode.Location = new System.Drawing.Point(16, 48);
            this.txtNewPartCode.Name = "txtNewPartCode";
            this.txtNewPartCode.Size = new System.Drawing.Size(110, 23);
            this.txtNewPartCode.TabIndex = 2;
            // 
            // lblNewPartName
            // 
            this.lblNewPartName.AutoSize = true;
            this.lblNewPartName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewPartName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewPartName.Location = new System.Drawing.Point(135, 30);
            this.lblNewPartName.Name = "lblNewPartName";
            this.lblNewPartName.Size = new System.Drawing.Size(65, 13);
            this.lblNewPartName.TabIndex = 3;
            this.lblNewPartName.Text = "Part Name:";
            // 
            // txtNewPartName
            // 
            this.txtNewPartName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewPartName.Location = new System.Drawing.Point(135, 48);
            this.txtNewPartName.Name = "txtNewPartName";
            this.txtNewPartName.Size = new System.Drawing.Size(175, 23);
            this.txtNewPartName.TabIndex = 4;
            // 
            // lblNewCategory
            // 
            this.lblNewCategory.AutoSize = true;
            this.lblNewCategory.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewCategory.Location = new System.Drawing.Point(320, 30);
            this.lblNewCategory.Name = "lblNewCategory";
            this.lblNewCategory.Size = new System.Drawing.Size(57, 13);
            this.lblNewCategory.TabIndex = 5;
            this.lblNewCategory.Text = "Category:";
            // 
            // cboNewCategory
            // 
            this.cboNewCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNewCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboNewCategory.FormattingEnabled = true;
            this.cboNewCategory.Location = new System.Drawing.Point(320, 48);
            this.cboNewCategory.Name = "cboNewCategory";
            this.cboNewCategory.Size = new System.Drawing.Size(125, 23);
            this.cboNewCategory.TabIndex = 6;
            // 
            // lblNewUnitPrice
            // 
            this.lblNewUnitPrice.AutoSize = true;
            this.lblNewUnitPrice.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewUnitPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewUnitPrice.Location = new System.Drawing.Point(455, 30);
            this.lblNewUnitPrice.Name = "lblNewUnitPrice";
            this.lblNewUnitPrice.Size = new System.Drawing.Size(76, 13);
            this.lblNewUnitPrice.TabIndex = 7;
            this.lblNewUnitPrice.Text = "Unit Price (\u20B1):";
            // 
            // numNewUnitPrice
            // 
            this.numNewUnitPrice.DecimalPlaces = 2;
            this.numNewUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numNewUnitPrice.Location = new System.Drawing.Point(455, 48);
            this.numNewUnitPrice.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numNewUnitPrice.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numNewUnitPrice.Name = "numNewUnitPrice";
            this.numNewUnitPrice.Size = new System.Drawing.Size(95, 23);
            this.numNewUnitPrice.TabIndex = 8;
            this.numNewUnitPrice.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // lblNewStockQty
            // 
            this.lblNewStockQty.AutoSize = true;
            this.lblNewStockQty.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewStockQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewStockQty.Location = new System.Drawing.Point(560, 30);
            this.lblNewStockQty.Name = "lblNewStockQty";
            this.lblNewStockQty.Size = new System.Drawing.Size(71, 13);
            this.lblNewStockQty.TabIndex = 9;
            this.lblNewStockQty.Text = "Initial Stock:";
            // 
            // numNewStockQty
            // 
            this.numNewStockQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numNewStockQty.Location = new System.Drawing.Point(560, 48);
            this.numNewStockQty.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numNewStockQty.Name = "numNewStockQty";
            this.numNewStockQty.Size = new System.Drawing.Size(70, 23);
            this.numNewStockQty.TabIndex = 10;
            this.numNewStockQty.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblNewReorderPoint
            // 
            this.lblNewReorderPoint.AutoSize = true;
            this.lblNewReorderPoint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNewReorderPoint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNewReorderPoint.Location = new System.Drawing.Point(640, 30);
            this.lblNewReorderPoint.Name = "lblNewReorderPoint";
            this.lblNewReorderPoint.Size = new System.Drawing.Size(72, 13);
            this.lblNewReorderPoint.TabIndex = 11;
            this.lblNewReorderPoint.Text = "Reorder Pnt:";
            // 
            // numNewReorderPoint
            // 
            this.numNewReorderPoint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numNewReorderPoint.Location = new System.Drawing.Point(640, 48);
            this.numNewReorderPoint.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numNewReorderPoint.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNewReorderPoint.Name = "numNewReorderPoint";
            this.numNewReorderPoint.Size = new System.Drawing.Size(70, 23);
            this.numNewReorderPoint.TabIndex = 12;
            this.numNewReorderPoint.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnAddItem
            // 
            this.btnAddItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddItem.AutoSize = true;
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(740, 42);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.btnAddItem.Size = new System.Drawing.Size(185, 32);
            this.btnAddItem.TabIndex = 13;
            this.btnAddItem.Text = "+ Add New Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // dgvParts
            // 
            this.dgvParts.BackgroundColor = System.Drawing.Color.White;
            this.dgvParts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParts.Location = new System.Drawing.Point(0, 304);
            this.dgvParts.Name = "dgvParts";
            this.dgvParts.RowTemplate.Height = 24;
            this.dgvParts.Size = new System.Drawing.Size(950, 336);
            this.dgvParts.TabIndex = 3;
            this.dgvParts.SelectionChanged += new System.EventHandler(this.dgvParts_SelectionChanged);
            // 
            // InventoryRestockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.dgvParts);
            this.Controls.Add(this.pnlAddNewItem);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "InventoryRestockForm";
            this.Text = "Inventory Restock";
            this.Load += new System.EventHandler(this.InventoryRestockForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            this.pnlAddNewItem.ResumeLayout(false);
            this.pnlAddNewItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRestockQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewStockQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewReorderPoint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
