namespace fas_final.Forms
{
    partial class ReportingAnalyticsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblDbBadge = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlKpiCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblKpiVal1 = new System.Windows.Forms.Label();
            this.lblKpiTitle1 = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblKpiVal2 = new System.Windows.Forms.Label();
            this.lblKpiTitle2 = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblKpiVal3 = new System.Windows.Forms.Label();
            this.lblKpiTitle3 = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblKpiVal4 = new System.Windows.Forms.Label();
            this.lblKpiTitle4 = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.chartAnalytics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.lblGridHeader = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlKpiCards.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAnalytics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnExportCsv);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.lblDbBadge);
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(12, 10);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 56);
            this.pnlTop.TabIndex = 0;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(785, 12);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(100, 32);
            this.btnExportCsv.TabIndex = 4;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(895, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblDbBadge
            // 
            this.lblDbBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDbBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblDbBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDbBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblDbBadge.Location = new System.Drawing.Point(530, 14);
            this.lblDbBadge.Name = "lblDbBadge";
            this.lblDbBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblDbBadge.Size = new System.Drawing.Size(245, 28);
            this.lblDbBadge.TabIndex = 2;
            this.lblDbBadge.Text = "\u25CF Connected to Tenant Database";
            this.lblDbBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(2, 33);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(340, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Real-time analytics and visual telemetry from live tenant database.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reporting Module";
            // 
            // pnlKpiCards
            // 
            this.pnlKpiCards.ColumnCount = 4;
            this.pnlKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpiCards.Controls.Add(this.pnlCard1, 0, 0);
            this.pnlKpiCards.Controls.Add(this.pnlCard2, 1, 0);
            this.pnlKpiCards.Controls.Add(this.pnlCard3, 2, 0);
            this.pnlKpiCards.Controls.Add(this.pnlCard4, 3, 0);
            this.pnlKpiCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpiCards.Location = new System.Drawing.Point(12, 66);
            this.pnlKpiCards.Name = "pnlKpiCards";
            this.pnlKpiCards.RowCount = 1;
            this.pnlKpiCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlKpiCards.Size = new System.Drawing.Size(1000, 72);
            this.pnlKpiCards.TabIndex = 1;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard1.Controls.Add(this.lblKpiVal1);
            this.pnlCard1.Controls.Add(this.lblKpiTitle1);
            this.pnlCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard1.Location = new System.Drawing.Point(3, 3);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCard1.Size = new System.Drawing.Size(244, 66);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblKpiVal1
            // 
            this.lblKpiVal1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiVal1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(149)))), ((int)(((byte)(93)))));
            this.lblKpiVal1.Location = new System.Drawing.Point(10, 24);
            this.lblKpiVal1.Name = "lblKpiVal1";
            this.lblKpiVal1.Size = new System.Drawing.Size(222, 34);
            this.lblKpiVal1.TabIndex = 1;
            this.lblKpiVal1.Text = "\u20B10.00";
            this.lblKpiVal1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle1
            // 
            this.lblKpiTitle1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiTitle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle1.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTitle1.Name = "lblKpiTitle1";
            this.lblKpiTitle1.Size = new System.Drawing.Size(222, 18);
            this.lblKpiTitle1.TabIndex = 0;
            this.lblKpiTitle1.Text = "TOTAL PAID REVENUE";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard2.Controls.Add(this.lblKpiVal2);
            this.pnlCard2.Controls.Add(this.lblKpiTitle2);
            this.pnlCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard2.Location = new System.Drawing.Point(253, 3);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCard2.Size = new System.Drawing.Size(244, 66);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblKpiVal2
            // 
            this.lblKpiVal2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiVal2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblKpiVal2.Location = new System.Drawing.Point(10, 24);
            this.lblKpiVal2.Name = "lblKpiVal2";
            this.lblKpiVal2.Size = new System.Drawing.Size(222, 34);
            this.lblKpiVal2.TabIndex = 1;
            this.lblKpiVal2.Text = "0 Jobs";
            this.lblKpiVal2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle2
            // 
            this.lblKpiTitle2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiTitle2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle2.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTitle2.Name = "lblKpiTitle2";
            this.lblKpiTitle2.Size = new System.Drawing.Size(222, 18);
            this.lblKpiTitle2.TabIndex = 0;
            this.lblKpiTitle2.Text = "ACTIVE SERVICE JOBS";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard3.Controls.Add(this.lblKpiVal3);
            this.pnlCard3.Controls.Add(this.lblKpiTitle3);
            this.pnlCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard3.Location = new System.Drawing.Point(503, 3);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCard3.Size = new System.Drawing.Size(244, 66);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblKpiVal3
            // 
            this.lblKpiVal3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiVal3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblKpiVal3.Location = new System.Drawing.Point(10, 24);
            this.lblKpiVal3.Name = "lblKpiVal3";
            this.lblKpiVal3.Size = new System.Drawing.Size(222, 34);
            this.lblKpiVal3.TabIndex = 1;
            this.lblKpiVal3.Text = "0.0%";
            this.lblKpiVal3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle3
            // 
            this.lblKpiTitle3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiTitle3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle3.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTitle3.Name = "lblKpiTitle3";
            this.lblKpiTitle3.Size = new System.Drawing.Size(222, 18);
            this.lblKpiTitle3.TabIndex = 0;
            this.lblKpiTitle3.Text = "COMPLETION RATE";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard4.Controls.Add(this.lblKpiVal4);
            this.pnlCard4.Controls.Add(this.lblKpiTitle4);
            this.pnlCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard4.Location = new System.Drawing.Point(753, 3);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCard4.Size = new System.Drawing.Size(244, 66);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblKpiVal4
            // 
            this.lblKpiVal4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiVal4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKpiVal4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.lblKpiVal4.Location = new System.Drawing.Point(10, 24);
            this.lblKpiVal4.Name = "lblKpiVal4";
            this.lblKpiVal4.Size = new System.Drawing.Size(222, 34);
            this.lblKpiVal4.TabIndex = 1;
            this.lblKpiVal4.Text = "0 Clients";
            this.lblKpiVal4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle4
            // 
            this.lblKpiTitle4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiTitle4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiTitle4.Location = new System.Drawing.Point(10, 6);
            this.lblKpiTitle4.Name = "lblKpiTitle4";
            this.lblKpiTitle4.Size = new System.Drawing.Size(222, 18);
            this.lblKpiTitle4.TabIndex = 0;
            this.lblKpiTitle4.Text = "TOTAL CUSTOMERS";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(12, 138);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.BackColor = System.Drawing.Color.White;
            this.splitMain.Panel1.Controls.Add(this.chartAnalytics);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(8);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.dgvDetails);
            this.splitMain.Panel2.Controls.Add(this.lblGridHeader);
            this.splitMain.Size = new System.Drawing.Size(1000, 520);
            this.splitMain.SplitterDistance = 290;
            this.splitMain.TabIndex = 2;
            // 
            // chartAnalytics
            // 
            chartArea1.Name = "MainArea";
            chartArea1.BackColor = System.Drawing.Color.White;
            this.chartAnalytics.ChartAreas.Add(chartArea1);
            this.chartAnalytics.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "MainLegend";
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Alignment = System.Drawing.StringAlignment.Far;
            this.chartAnalytics.Legends.Add(legend1);
            this.chartAnalytics.Location = new System.Drawing.Point(8, 8);
            this.chartAnalytics.Name = "chartAnalytics";
            series1.ChartArea = "MainArea";
            series1.Legend = "MainLegend";
            series1.Name = "Metric";
            this.chartAnalytics.Series.Add(series1);
            this.chartAnalytics.Size = new System.Drawing.Size(984, 274);
            this.chartAnalytics.TabIndex = 0;
            this.chartAnalytics.Text = "Analytics Chart";
            // 
            // dgvDetails
            // 
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetails.Location = new System.Drawing.Point(0, 26);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.Size = new System.Drawing.Size(1000, 200);
            this.dgvDetails.TabIndex = 1;
            // 
            // lblGridHeader
            // 
            this.lblGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGridHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblGridHeader.Location = new System.Drawing.Point(0, 0);
            this.lblGridHeader.Name = "lblGridHeader";
            this.lblGridHeader.Padding = new System.Windows.Forms.Padding(4, 4, 0, 0);
            this.lblGridHeader.Size = new System.Drawing.Size(1000, 26);
            this.lblGridHeader.TabIndex = 0;
            this.lblGridHeader.Text = "Live Database Query Telemetry Records";
            this.lblGridHeader.UseMnemonic = false;
            // 
            // ReportingAnalyticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1024, 670);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlKpiCards);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ReportingAnalyticsForm";
            this.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);
            this.Text = "Reporting & Analytics";
            this.Load += new System.EventHandler(this.ReportingAnalyticsForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlKpiCards.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard4.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartAnalytics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDbBadge;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel pnlKpiCards;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblKpiVal1;
        private System.Windows.Forms.Label lblKpiTitle1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblKpiVal2;
        private System.Windows.Forms.Label lblKpiTitle2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblKpiVal3;
        private System.Windows.Forms.Label lblKpiTitle3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblKpiVal4;
        private System.Windows.Forms.Label lblKpiTitle4;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAnalytics;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Label lblGridHeader;
    }
}
