namespace PMS_v1.Pages
{
    partial class ResidentsModule
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpMain = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblBreadcrumb = new Label();
            tlpMetrics = new TableLayoutPanel();
            statCardTotal = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardWithLease = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardNoLease = new PMS_v1.UserControls.AppearanceIconStatcard();
            statCardNew = new PMS_v1.UserControls.AppearanceIconStatcard();
            pnlActions = new Panel();
            txtSearch = new Krypton.Toolkit.KryptonTextBox();
            cmbFilter = new Krypton.Toolkit.KryptonComboBox();
            btnNewResident = new Krypton.Toolkit.KryptonButton();
            btnEditResident = new Krypton.Toolkit.KryptonButton();
            btnDeleteResident = new Krypton.Toolkit.KryptonButton();
            btnViewHistory = new Krypton.Toolkit.KryptonButton();
            roundedPanelTable = new RoundedPanel();
            dgvResidents = new DataGridView();
            ctxRow = new ContextMenuStrip(components);
            mnuHistory = new ToolStripMenuItem();
            mnuEdit = new ToolStripMenuItem();
            mnuDelete = new ToolStripMenuItem();
            tlpMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpMetrics.SuspendLayout();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbFilter).BeginInit();
            roundedPanelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResidents).BeginInit();
            ctxRow.SuspendLayout();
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
            lblTitle.Size = new Size(121, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Residents";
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
            lblBreadcrumb.Size = new Size(113, 25);
            lblBreadcrumb.TabIndex = 0;
            lblBreadcrumb.Text = "Home / Residents";
            // 
            // tlpMetrics
            // 
            tlpMetrics.ColumnCount = 4;
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMetrics.Controls.Add(statCardTotal, 0, 0);
            tlpMetrics.Controls.Add(statCardWithLease, 1, 0);
            tlpMetrics.Controls.Add(statCardNoLease, 2, 0);
            tlpMetrics.Controls.Add(statCardNew, 3, 0);
            tlpMetrics.Dock = DockStyle.Fill;
            tlpMetrics.Location = new Point(3, 59);
            tlpMetrics.Margin = new Padding(3, 2, 3, 2);
            tlpMetrics.Name = "tlpMetrics";
            tlpMetrics.RowCount = 1;
            tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMetrics.Size = new Size(1144, 112);
            tlpMetrics.TabIndex = 1;
            // 
            // statCardTotal
            // 
            statCardTotal.BackgroundImage = Resources.Resources.TotalResidents;
            statCardTotal.CardCaption = "Total Residents";
            statCardTotal.CardIcon = Resources.Resources.TotalResidents;
            statCardTotal.CardNumber = "00";
            statCardTotal.Dock = DockStyle.Fill;
            statCardTotal.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardTotal.Location = new Point(13, 0);
            statCardTotal.Margin = new Padding(13, 0, 6, 0);
            statCardTotal.Name = "statCardTotal";
            statCardTotal.Size = new Size(267, 112);
            statCardTotal.TabIndex = 0;
            // 
            // statCardWithLease
            // 
            statCardWithLease.BackgroundImage = Resources.Resources.ActiveLease;
            statCardWithLease.CardCaption = "With Active Lease";
            statCardWithLease.CardIcon = Resources.Resources.ActiveLease;
            statCardWithLease.CardNumber = "00";
            statCardWithLease.Dock = DockStyle.Fill;
            statCardWithLease.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardWithLease.Location = new Point(292, 0);
            statCardWithLease.Margin = new Padding(6, 0, 6, 0);
            statCardWithLease.Name = "statCardWithLease";
            statCardWithLease.Size = new Size(274, 112);
            statCardWithLease.TabIndex = 1;
            // 
            // statCardNoLease
            // 
            statCardNoLease.BackgroundImage = Resources.Resources.NoActiveLease;
            statCardNoLease.CardCaption = "No Active Lease";
            statCardNoLease.CardIcon = Resources.Resources.NoActiveLease;
            statCardNoLease.CardNumber = "00";
            statCardNoLease.Dock = DockStyle.Fill;
            statCardNoLease.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardNoLease.Location = new Point(578, 0);
            statCardNoLease.Margin = new Padding(6, 0, 6, 0);
            statCardNoLease.Name = "statCardNoLease";
            statCardNoLease.Size = new Size(274, 112);
            statCardNoLease.TabIndex = 2;
            // 
            // statCardNew
            // 
            statCardNew.BackgroundImage = Resources.Resources.AddedResidents;
            statCardNew.CardCaption = "Added This Month";
            statCardNew.CardIcon = Resources.Resources.AddedResidents;
            statCardNew.CardNumber = "00";
            statCardNew.Dock = DockStyle.Fill;
            statCardNew.IconSlotPadding = new Padding(6, 16, 6, 16);
            statCardNew.Location = new Point(864, 0);
            statCardNew.Margin = new Padding(6, 0, 13, 0);
            statCardNew.Name = "statCardNew";
            statCardNew.Size = new Size(267, 112);
            statCardNew.TabIndex = 3;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(txtSearch);
            pnlActions.Controls.Add(cmbFilter);
            pnlActions.Controls.Add(btnNewResident);
            pnlActions.Controls.Add(btnEditResident);
            pnlActions.Controls.Add(btnDeleteResident);
            pnlActions.Controls.Add(btnViewHistory);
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
            txtSearch.CueHint.CueHintText = "⌕  Search resident, contact or email...";
            txtSearch.CueHint.Font = new Font("Century Gothic", 8.5F);
            txtSearch.Location = new Point(0, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(437, 31);
            txtSearch.StateCommon.Back.Color1 = Color.White;
            txtSearch.StateCommon.Border.Color1 = Color.FromArgb(222, 226, 230);
            txtSearch.StateCommon.Border.Rounding = 12F;
            txtSearch.TabIndex = 0;
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Location = new Point(445, 17);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(150, 30);
            cmbFilter.StateCommon.ComboBox.Back.Color1 = Color.White;
            cmbFilter.StateCommon.ComboBox.Border.Color1 = Color.FromArgb(222, 226, 230);
            cmbFilter.StateCommon.ComboBox.Border.Rounding = 12F;
            cmbFilter.TabIndex = 1;
            // 
            // btnNewResident
            // 
            btnNewResident.Location = new Point(948, 15);
            btnNewResident.Name = "btnNewResident";
            btnNewResident.Size = new Size(166, 40);
            btnNewResident.StateCommon.Back.Color1 = Color.FromArgb(141, 198, 63);
            btnNewResident.StateCommon.Back.Color2 = Color.FromArgb(91, 154, 42);
            btnNewResident.StateCommon.Back.ColorAngle = 90F;
            btnNewResident.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear;
            btnNewResident.StateCommon.Border.Rounding = 12F;
            btnNewResident.StateCommon.Content.ShortText.Color1 = Color.White;
            btnNewResident.StateCommon.Content.ShortText.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            btnNewResident.TabIndex = 2;
            btnNewResident.Values.DropDownArrowColor = Color.Empty;
            btnNewResident.Values.Text = "＋  New Resident";
            btnNewResident.Click += btnNewResident_Click;
            // 
            // btnEditResident
            // 
            btnEditResident.Location = new Point(740, 15);
            btnEditResident.Margin = new Padding(3, 2, 3, 2);
            btnEditResident.Name = "btnEditResident";
            btnEditResident.Size = new Size(96, 40);
            btnEditResident.StateCommon.Back.Color1 = Color.FromArgb(74, 151, 196);
            btnEditResident.StateCommon.Back.Color2 = Color.FromArgb(52, 120, 165);
            btnEditResident.StateCommon.Back.ColorAngle = 90F;
            btnEditResident.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear;
            btnEditResident.StateCommon.Border.Rounding = 12F;
            btnEditResident.StateCommon.Content.ShortText.Color1 = Color.White;
            btnEditResident.StateCommon.Content.ShortText.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            btnEditResident.TabIndex = 3;
            btnEditResident.Values.DropDownArrowColor = Color.Empty;
            btnEditResident.Values.Text = "Edit";
            btnEditResident.Click += btnEditResident_Click;
            // 
            // btnDeleteResident
            // 
            btnDeleteResident.Location = new Point(842, 15);
            btnDeleteResident.Margin = new Padding(3, 2, 3, 2);
            btnDeleteResident.Name = "btnDeleteResident";
            btnDeleteResident.Size = new Size(96, 40);
            btnDeleteResident.StateCommon.Back.Color1 = Color.FromArgb(226, 92, 88);
            btnDeleteResident.StateCommon.Back.Color2 = Color.FromArgb(192, 57, 53);
            btnDeleteResident.StateCommon.Back.ColorAngle = 90F;
            btnDeleteResident.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear;
            btnDeleteResident.StateCommon.Border.Rounding = 12F;
            btnDeleteResident.StateCommon.Content.ShortText.Color1 = Color.White;
            btnDeleteResident.StateCommon.Content.ShortText.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            btnDeleteResident.TabIndex = 4;
            btnDeleteResident.Values.DropDownArrowColor = Color.Empty;
            btnDeleteResident.Values.Text = "Delete";
            btnDeleteResident.Click += btnDeleteResident_Click;
            // 
            // btnViewHistory
            // 
            btnViewHistory.Location = new Point(604, 15);
            btnViewHistory.Margin = new Padding(3, 2, 3, 2);
            btnViewHistory.Name = "btnViewHistory";
            btnViewHistory.Size = new Size(131, 40);
            btnViewHistory.StateCommon.Back.Color1 = Color.FromArgb(74, 151, 196);
            btnViewHistory.StateCommon.Back.Color2 = Color.FromArgb(52, 120, 165);
            btnViewHistory.StateCommon.Back.ColorAngle = 90F;
            btnViewHistory.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear;
            btnViewHistory.StateCommon.Border.Rounding = 12F;
            btnViewHistory.StateCommon.Content.ShortText.Color1 = Color.White;
            btnViewHistory.StateCommon.Content.ShortText.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            btnViewHistory.TabIndex = 5;
            btnViewHistory.Values.DropDownArrowColor = Color.Empty;
            btnViewHistory.Values.Text = "View History";
            btnViewHistory.Click += btnViewHistory_Click;
            // 
            // roundedPanelTable
            // 
            roundedPanelTable.BackColor = Color.White;
            roundedPanelTable.BorderColor = Color.Transparent;
            roundedPanelTable.BorderRadius = 10;
            roundedPanelTable.Controls.Add(dgvResidents);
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
            // dgvResidents
            // 
            dgvResidents.BackgroundColor = Color.White;
            dgvResidents.BorderStyle = BorderStyle.None;
            dgvResidents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResidents.ColumnHeadersHeight = 42;
            dgvResidents.ContextMenuStrip = ctxRow;
            dgvResidents.Dock = DockStyle.Fill;
            dgvResidents.GridColor = Color.FromArgb(233, 236, 239);
            dgvResidents.Location = new Point(9, 11);
            dgvResidents.Margin = new Padding(0);
            dgvResidents.Name = "dgvResidents";
            dgvResidents.RowHeadersVisible = false;
            dgvResidents.RowHeadersWidth = 51;
            dgvResidents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResidents.Size = new Size(1106, 667);
            dgvResidents.TabIndex = 0;
            // 
            // ctxRow
            // 
            ctxRow.Font = new Font("Century Gothic", 9F);
            ctxRow.ImageScalingSize = new Size(20, 20);
            ctxRow.Items.AddRange(new ToolStripItem[] { mnuHistory, mnuEdit, mnuDelete });
            ctxRow.Name = "ctxRow";
            ctxRow.Size = new Size(149, 70);
            // 
            // mnuHistory
            // 
            mnuHistory.Name = "mnuHistory";
            mnuHistory.Size = new Size(148, 22);
            mnuHistory.Text = "View History";
            mnuHistory.Click += mnuHistory_Click;
            // 
            // mnuEdit
            // 
            mnuEdit.Name = "mnuEdit";
            mnuEdit.Size = new Size(148, 22);
            mnuEdit.Text = "Edit";
            mnuEdit.Click += mnuEdit_Click;
            // 
            // mnuDelete
            // 
            mnuDelete.Name = "mnuDelete";
            mnuDelete.Size = new Size(148, 22);
            mnuDelete.Text = "Delete";
            mnuDelete.Click += mnuDelete_Click;
            // 
            // ResidentsModule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 240, 241);
            Controls.Add(tlpMain);
            Name = "ResidentsModule";
            Size = new Size(1150, 938);
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpMetrics.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbFilter).EndInit();
            roundedPanelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResidents).EndInit();
            ctxRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlHeader;
        private Label lblBreadcrumb;
        private Label lblTitle;
        private TableLayoutPanel tlpMetrics;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardTotal;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardWithLease;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardNoLease;
        private PMS_v1.UserControls.AppearanceIconStatcard statCardNew;
        private Panel pnlActions;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private Krypton.Toolkit.KryptonComboBox cmbFilter;
        private Krypton.Toolkit.KryptonButton btnNewResident;
        private Krypton.Toolkit.KryptonButton btnEditResident;
        private Krypton.Toolkit.KryptonButton btnDeleteResident;
        private Krypton.Toolkit.KryptonButton btnViewHistory;
        private PMS_v1.RoundedPanel roundedPanelTable;
        private DataGridView dgvResidents;
        private ContextMenuStrip ctxRow;
        private ToolStripMenuItem mnuHistory;
        private ToolStripMenuItem mnuEdit;
        private ToolStripMenuItem mnuDelete;
    }
}