namespace PMS_v1.Pages
{
    partial class ReportsModule
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblBreadcrumb = new Label();
            lblRange = new Label();
            tlpMetrics = new TableLayoutPanel();
            statCardCollected = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardBills = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardOutstanding = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardAverage = new PMS_v1.UserControls.AppearanceIconStatcard();
            pnlActions = new Panel();
            txtSearch = new Krypton.Toolkit.KryptonTextBox();
            cmbPeriod = new Krypton.Toolkit.KryptonComboBox();
            roundedPanelTable = new RoundedPanel();
            dgvReport = new DataGridView();
            tlpMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpMetrics.SuspendLayout();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbPeriod).BeginInit();
            roundedPanelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlHeader, 0, 0);
            tlpMain.Controls.Add(tlpMetrics, 0, 1);
            tlpMain.Controls.Add(pnlActions, 0, 2);
            tlpMain.Controls.Add(roundedPanelTable, 0, 3);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Margin = new Padding(3, 2, 3, 2);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle());
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1150, 938);
            tlpMain.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblBreadcrumb);
            pnlHeader.Controls.Add(lblRange);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 2);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(13, 0, 0, 0);
            pnlHeader.Size = new Size(1144, 53);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Century Gothic", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.Location = new Point(13, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(98, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Reports";
            // 
            // lblBreadcrumb
            // 
            lblBreadcrumb.AutoSize = true;
            lblBreadcrumb.Dock = DockStyle.Top;
            lblBreadcrumb.Font = new Font("Century Gothic", 8.5F);
            lblBreadcrumb.ForeColor = Color.FromArgb(108, 117, 125);
            lblBreadcrumb.Location = new Point(13, 0);
            lblBreadcrumb.Name = "lblBreadcrumb";
            lblBreadcrumb.Padding = new Padding(3, 0, 0, 8);
            lblBreadcrumb.Size = new Size(102, 25);
            lblBreadcrumb.TabIndex = 0;
            lblBreadcrumb.Text = "Home / Reports";
            // 
            // lblRange
            // 
            lblRange.AutoSize = true;
            lblRange.Dock = DockStyle.Right;
            lblRange.Font = new Font("Century Gothic", 9.5F);
            lblRange.ForeColor = Color.FromArgb(108, 117, 125);
            lblRange.Location = new Point(1131, 0);
            lblRange.Name = "lblRange";
            lblRange.Padding = new Padding(0, 0, 13, 6);
            lblRange.Size = new Size(13, 23);
            lblRange.TabIndex = 2;
            lblRange.TextAlign = ContentAlignment.BottomRight;
            // 
            // tlpMetrics
            // 
            tlpMetrics.ColumnCount = 4;
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.Controls.Add(statCardCollected, 0, 0);
            tlpMetrics.Controls.Add(statCardBills, 1, 0);
            tlpMetrics.Controls.Add(statCardOutstanding, 2, 0);
            tlpMetrics.Controls.Add(statCardAverage, 3, 0);
            tlpMetrics.Dock = DockStyle.Fill;
            tlpMetrics.Location = new Point(3, 59);
            tlpMetrics.Margin = new Padding(3, 2, 3, 2);
            tlpMetrics.Name = "tlpMetrics";
            tlpMetrics.RowCount = 1;
            tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMetrics.Size = new Size(1144, 112);
            tlpMetrics.TabIndex = 1;
            // 
            // statCardCollected
            // 
            statCardCollected.BackgroundImage = Resources.Resources.RentCollected;
            statCardCollected.CardCaption = "Total Collected";
            statCardCollected.CardIcon = Resources.Resources.RentCollected;
            statCardCollected.CardNumber = "₱0";
            statCardCollected.Dock = DockStyle.Fill;
            statCardCollected.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardCollected.Location = new Point(13, 0);
            statCardCollected.Margin = new Padding(13, 0, 6, 0);
            statCardCollected.Name = "statCardCollected";
            statCardCollected.Size = new Size(267, 112);
            statCardCollected.TabIndex = 0;
            // 
            // statCardBills
            // 
            statCardBills.BackgroundImage = Resources.Resources.Payments;
            statCardBills.CardCaption = "Payments";
            statCardBills.CardIcon = Resources.Resources.Payments;
            statCardBills.CardNumber = "0";
            statCardBills.Dock = DockStyle.Fill;
            statCardBills.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardBills.Location = new Point(292, 0);
            statCardBills.Margin = new Padding(6, 0, 6, 0);
            statCardBills.Name = "statCardBills";
            statCardBills.Size = new Size(274, 112);
            statCardBills.TabIndex = 1;
            // 
            // statCardOutstanding
            // 
            statCardOutstanding.BackgroundImage = Resources.Resources.StillOwed;
            statCardOutstanding.CardCaption = "Still Owed";
            statCardOutstanding.CardIcon = Resources.Resources.StillOwed;
            statCardOutstanding.CardNumber = "₱0";
            statCardOutstanding.Dock = DockStyle.Fill;
            statCardOutstanding.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardOutstanding.Location = new Point(578, 0);
            statCardOutstanding.Margin = new Padding(6, 0, 6, 0);
            statCardOutstanding.Name = "statCardOutstanding";
            statCardOutstanding.Size = new Size(274, 112);
            statCardOutstanding.TabIndex = 2;
            // 
            // statCardAverage
            // 
            statCardAverage.BackgroundImage = Resources.Resources.AveragePay;
            statCardAverage.CardCaption = "Avg. Payment";
            statCardAverage.CardIcon = Resources.Resources.AveragePay;
            statCardAverage.CardNumber = "₱0";
            statCardAverage.Dock = DockStyle.Fill;
            statCardAverage.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardAverage.Location = new Point(864, 0);
            statCardAverage.Margin = new Padding(6, 0, 13, 0);
            statCardAverage.Name = "statCardAverage";
            statCardAverage.Size = new Size(267, 112);
            statCardAverage.TabIndex = 3;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(txtSearch);
            pnlActions.Controls.Add(cmbPeriod);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(13, 175);
            pnlActions.Margin = new Padding(13, 2, 13, 2);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(1124, 68);
            pnlActions.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.CueHint.Color1 = Color.FromArgb(125, 130, 134);
            txtSearch.CueHint.CueHintText = "⌕  Search reference, tenant or unit...";
            txtSearch.CueHint.Font = new Font("Century Gothic", 8.5F);
            txtSearch.Location = new Point(0, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(580, 31);
            txtSearch.StateCommon.Back.Color1 = Color.White;
            txtSearch.StateCommon.Border.Color1 = Color.FromArgb(222, 226, 230);
            txtSearch.StateCommon.Border.Rounding = 12F;
            txtSearch.TabIndex = 0;
            // 
            // cmbPeriod
            // 
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.Location = new Point(965, 18);
            cmbPeriod.Name = "cmbPeriod";
            cmbPeriod.Size = new Size(150, 30);
            cmbPeriod.StateCommon.ComboBox.Back.Color1 = Color.White;
            cmbPeriod.StateCommon.ComboBox.Border.Color1 = Color.FromArgb(222, 226, 230);
            cmbPeriod.StateCommon.ComboBox.Border.Rounding = 12F;
            cmbPeriod.TabIndex = 1;
            // 
            // roundedPanelTable
            // 
            roundedPanelTable.BackColor = Color.White;
            roundedPanelTable.BorderColor = Color.Transparent;
            roundedPanelTable.BorderRadius = 10;
            roundedPanelTable.Controls.Add(dgvReport);
            roundedPanelTable.Dock = DockStyle.Fill;
            roundedPanelTable.Location = new Point(13, 247);
            roundedPanelTable.Margin = new Padding(13, 2, 13, 2);
            roundedPanelTable.Name = "roundedPanelTable";
            roundedPanelTable.Padding = new Padding(5, 5, 5, 5);
            roundedPanelTable.ShadowColor = Color.Black;
            roundedPanelTable.ShadowOpacity = 28;
            roundedPanelTable.ShadowSize = 4;
            roundedPanelTable.Size = new Size(1124, 689);
            roundedPanelTable.TabIndex = 3;
            // 
            // dgvReport
            // 
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.ColumnHeadersHeight = 42;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.GridColor = Color.FromArgb(233, 236, 239);
            dgvReport.Location = new Point(9, 11);
            dgvReport.Margin = new Padding(0);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1106, 667);
            dgvReport.TabIndex = 0;
            // 
            // ReportsModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 240, 241);
            Controls.Add(tlpMain);
            Name = "ReportsModule";
            Size = new Size(1150, 938);
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpMetrics.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbPeriod).EndInit();
            roundedPanelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlHeader;
        private Label lblBreadcrumb;
        private Label lblTitle;
        private Label lblRange;
        private TableLayoutPanel tlpMetrics;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardCollected;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardBills;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardOutstanding;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardAverage;
        private Panel pnlActions;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private Krypton.Toolkit.KryptonComboBox cmbPeriod;
        private PMS_v1.RoundedPanel roundedPanelTable;
        private DataGridView dgvReport;
    }
}