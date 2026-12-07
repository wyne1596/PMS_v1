namespace PMS_v1.Pages
{
    partial class ResidentHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle29 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle30 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle31 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle32 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle33 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle34 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            tlpRoot = new TableLayoutPanel();
            lblHeader = new Label();
            tabHistory = new TabControl();
            tabAll = new TabPage();
            dgvAll = new DataGridView();
            colAllDate = new DataGridViewTextBoxColumn();
            colAllType = new DataGridViewTextBoxColumn();
            colAllDetails = new DataGridViewTextBoxColumn();
            colAllAmount = new DataGridViewTextBoxColumn();
            colAllStatus = new DataGridViewTextBoxColumn();
            tabLeases = new TabPage();
            dgvLeases = new DataGridView();
            colLeasesUnit = new DataGridViewTextBoxColumn();
            colLeasesStart = new DataGridViewTextBoxColumn();
            colLeasesEnd = new DataGridViewTextBoxColumn();
            colLeasesRent = new DataGridViewTextBoxColumn();
            colLeasesDeposit = new DataGridViewTextBoxColumn();
            colLeasesStatus = new DataGridViewTextBoxColumn();
            tabBills = new TabPage();
            dgvBills = new DataGridView();
            tabPayments = new TabPage();
            dgvPayments = new DataGridView();
            colPaymentsReference = new DataGridViewTextBoxColumn();
            colPaymentsBill = new DataGridViewTextBoxColumn();
            colPaymentsPaidOn = new DataGridViewTextBoxColumn();
            colPaymentsMode = new DataGridViewTextBoxColumn();
            colPaymentsAmount = new DataGridViewTextBoxColumn();
            colPaymentsStatus = new DataGridViewTextBoxColumn();
            tabMaintenance = new TabPage();
            dgvMaintenance = new DataGridView();
            colMaintenanceReported = new DataGridViewTextBoxColumn();
            colMaintenanceUnit = new DataGridViewTextBoxColumn();
            colMaintenanceType = new DataGridViewTextBoxColumn();
            colMaintenanceProblem = new DataGridViewTextBoxColumn();
            colMaintenancePriority = new DataGridViewTextBoxColumn();
            colMaintenanceStatus = new DataGridViewTextBoxColumn();
            colMaintenanceCompleted = new DataGridViewTextBoxColumn();
            colMaintenanceCost = new DataGridViewTextBoxColumn();
            pnlFooter = new FlowLayoutPanel();
            btnClose = new Button();
            colBillsStatus = new DataGridViewTextBoxColumn();
            colBillsBalance = new DataGridViewTextBoxColumn();
            colBillsPaid = new DataGridViewTextBoxColumn();
            colBillsAmount = new DataGridViewTextBoxColumn();
            colBillsDueDate = new DataGridViewTextBoxColumn();
            colBillsBillDate = new DataGridViewTextBoxColumn();
            colBillsType = new DataGridViewTextBoxColumn();
            colBillsUnit = new DataGridViewTextBoxColumn();
            colBillsBill = new DataGridViewTextBoxColumn();
            tlpRoot.SuspendLayout();
            tabHistory.SuspendLayout();
            tabAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAll).BeginInit();
            tabLeases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeases).BeginInit();
            tabBills.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBills).BeginInit();
            tabPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            tabMaintenance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaintenance).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(lblHeader, 0, 0);
            tlpRoot.Controls.Add(tabHistory, 0, 1);
            tlpRoot.Controls.Add(pnlFooter, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpRoot.Size = new Size(1040, 600);
            tlpRoot.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.BackColor = Color.FromArgb(72, 149, 199);
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Century Gothic", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Margin = new Padding(0);
            lblHeader.Name = "lblHeader";
            lblHeader.Padding = new Padding(24, 0, 0, 0);
            lblHeader.Size = new Size(1040, 56);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Resident History";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabHistory
            // 
            tabHistory.Controls.Add(tabAll);
            tabHistory.Controls.Add(tabLeases);
            tabHistory.Controls.Add(tabBills);
            tabHistory.Controls.Add(tabPayments);
            tabHistory.Controls.Add(tabMaintenance);
            tabHistory.Dock = DockStyle.Fill;
            tabHistory.Location = new Point(16, 68);
            tabHistory.Margin = new Padding(16, 12, 16, 8);
            tabHistory.Name = "tabHistory";
            tabHistory.SelectedIndex = 0;
            tabHistory.Size = new Size(1008, 460);
            tabHistory.TabIndex = 1;
            // 
            // tabAll
            // 
            tabAll.BackColor = Color.White;
            tabAll.Controls.Add(dgvAll);
            tabAll.Location = new Point(4, 30);
            tabAll.Margin = new Padding(0);
            tabAll.Name = "tabAll";
            tabAll.Size = new Size(1000, 426);
            tabAll.TabIndex = 0;
            tabAll.Text = "All";
            // 
            // dgvAll
            // 
            dgvAll.AllowUserToAddRows = false;
            dgvAll.AllowUserToDeleteRows = false;
            dgvAll.AllowUserToResizeRows = false;
            dgvAll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAll.BackgroundColor = Color.White;
            dgvAll.BorderStyle = BorderStyle.None;
            dgvAll.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAll.ColumnHeadersHeight = 42;
            dgvAll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAll.Columns.AddRange(new DataGridViewColumn[] { colAllDate, colAllType, colAllDetails, colAllAmount, colAllStatus });
            dgvAll.Dock = DockStyle.Fill;
            dgvAll.GridColor = Color.FromArgb(233, 236, 239);
            dgvAll.Location = new Point(0, 0);
            dgvAll.Margin = new Padding(0);
            dgvAll.MultiSelect = false;
            dgvAll.Name = "dgvAll";
            dgvAll.ReadOnly = true;
            dgvAll.RowHeadersVisible = false;
            dgvAll.RowHeadersWidth = 51;
            dgvAll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAll.Size = new Size(1000, 426);
            dgvAll.TabIndex = 0;
            // 
            // colAllDate
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Padding = new Padding(4, 0, 4, 0);
            colAllDate.DefaultCellStyle = dataGridViewCellStyle1;
            colAllDate.FillWeight = 16F;
            colAllDate.HeaderText = "DATE";
            colAllDate.MinimumWidth = 6;
            colAllDate.Name = "colAllDate";
            colAllDate.ReadOnly = true;
            colAllDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAllType
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Padding = new Padding(4, 0, 4, 0);
            colAllType.DefaultCellStyle = dataGridViewCellStyle2;
            colAllType.FillWeight = 14F;
            colAllType.HeaderText = "TYPE";
            colAllType.MinimumWidth = 6;
            colAllType.Name = "colAllType";
            colAllType.ReadOnly = true;
            colAllType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAllDetails
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Padding = new Padding(12, 0, 8, 0);
            colAllDetails.DefaultCellStyle = dataGridViewCellStyle3;
            colAllDetails.FillWeight = 40F;
            colAllDetails.HeaderText = "DETAILS";
            colAllDetails.MinimumWidth = 6;
            colAllDetails.Name = "colAllDetails";
            colAllDetails.ReadOnly = true;
            colAllDetails.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAllAmount
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 14, 0);
            colAllAmount.DefaultCellStyle = dataGridViewCellStyle4;
            colAllAmount.FillWeight = 16F;
            colAllAmount.HeaderText = "AMOUNT";
            colAllAmount.MinimumWidth = 6;
            colAllAmount.Name = "colAllAmount";
            colAllAmount.ReadOnly = true;
            colAllAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAllStatus
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Padding = new Padding(4, 0, 4, 0);
            colAllStatus.DefaultCellStyle = dataGridViewCellStyle5;
            colAllStatus.FillWeight = 14F;
            colAllStatus.HeaderText = "STATUS";
            colAllStatus.MinimumWidth = 6;
            colAllStatus.Name = "colAllStatus";
            colAllStatus.ReadOnly = true;
            colAllStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabLeases
            // 
            tabLeases.BackColor = Color.White;
            tabLeases.Controls.Add(dgvLeases);
            tabLeases.Location = new Point(4, 30);
            tabLeases.Margin = new Padding(0);
            tabLeases.Name = "tabLeases";
            tabLeases.Size = new Size(1000, 426);
            tabLeases.TabIndex = 1;
            tabLeases.Text = "Leases";
            // 
            // dgvLeases
            // 
            dgvLeases.AllowUserToAddRows = false;
            dgvLeases.AllowUserToDeleteRows = false;
            dgvLeases.AllowUserToResizeRows = false;
            dgvLeases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLeases.BackgroundColor = Color.White;
            dgvLeases.BorderStyle = BorderStyle.None;
            dgvLeases.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLeases.ColumnHeadersHeight = 42;
            dgvLeases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLeases.Columns.AddRange(new DataGridViewColumn[] { colLeasesUnit, colLeasesStart, colLeasesEnd, colLeasesRent, colLeasesDeposit, colLeasesStatus });
            dgvLeases.Dock = DockStyle.Fill;
            dgvLeases.GridColor = Color.FromArgb(233, 236, 239);
            dgvLeases.Location = new Point(0, 0);
            dgvLeases.Margin = new Padding(0);
            dgvLeases.MultiSelect = false;
            dgvLeases.Name = "dgvLeases";
            dgvLeases.ReadOnly = true;
            dgvLeases.RowHeadersVisible = false;
            dgvLeases.RowHeadersWidth = 51;
            dgvLeases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeases.Size = new Size(1000, 426);
            dgvLeases.TabIndex = 0;
            // 
            // colLeasesUnit
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 4, 0);
            colLeasesUnit.DefaultCellStyle = dataGridViewCellStyle6;
            colLeasesUnit.FillWeight = 14F;
            colLeasesUnit.HeaderText = "UNIT";
            colLeasesUnit.MinimumWidth = 6;
            colLeasesUnit.Name = "colLeasesUnit";
            colLeasesUnit.ReadOnly = true;
            colLeasesUnit.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLeasesStart
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Padding = new Padding(4, 0, 4, 0);
            colLeasesStart.DefaultCellStyle = dataGridViewCellStyle7;
            colLeasesStart.FillWeight = 20F;
            colLeasesStart.HeaderText = "START DATE";
            colLeasesStart.MinimumWidth = 6;
            colLeasesStart.Name = "colLeasesStart";
            colLeasesStart.ReadOnly = true;
            colLeasesStart.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLeasesEnd
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.Padding = new Padding(4, 0, 4, 0);
            colLeasesEnd.DefaultCellStyle = dataGridViewCellStyle8;
            colLeasesEnd.FillWeight = 20F;
            colLeasesEnd.HeaderText = "END DATE";
            colLeasesEnd.MinimumWidth = 6;
            colLeasesEnd.Name = "colLeasesEnd";
            colLeasesEnd.ReadOnly = true;
            colLeasesEnd.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLeasesRent
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Padding = new Padding(8, 0, 14, 0);
            colLeasesRent.DefaultCellStyle = dataGridViewCellStyle9;
            colLeasesRent.FillWeight = 18F;
            colLeasesRent.HeaderText = "MONTHLY RENT";
            colLeasesRent.MinimumWidth = 6;
            colLeasesRent.Name = "colLeasesRent";
            colLeasesRent.ReadOnly = true;
            colLeasesRent.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLeasesDeposit
            // 
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Padding = new Padding(8, 0, 14, 0);
            colLeasesDeposit.DefaultCellStyle = dataGridViewCellStyle10;
            colLeasesDeposit.FillWeight = 16F;
            colLeasesDeposit.HeaderText = "DEPOSIT";
            colLeasesDeposit.MinimumWidth = 6;
            colLeasesDeposit.Name = "colLeasesDeposit";
            colLeasesDeposit.ReadOnly = true;
            colLeasesDeposit.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLeasesStatus
            // 
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.Padding = new Padding(4, 0, 4, 0);
            colLeasesStatus.DefaultCellStyle = dataGridViewCellStyle11;
            colLeasesStatus.FillWeight = 16F;
            colLeasesStatus.HeaderText = "STATUS";
            colLeasesStatus.MinimumWidth = 6;
            colLeasesStatus.Name = "colLeasesStatus";
            colLeasesStatus.ReadOnly = true;
            colLeasesStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabBills
            // 
            tabBills.BackColor = Color.White;
            tabBills.Controls.Add(dgvBills);
            tabBills.Location = new Point(4, 30);
            tabBills.Margin = new Padding(0);
            tabBills.Name = "tabBills";
            tabBills.Size = new Size(1000, 426);
            tabBills.TabIndex = 2;
            tabBills.Text = "Bills";
            // 
            // dgvBills
            // 
            dgvBills.AllowUserToAddRows = false;
            dgvBills.AllowUserToDeleteRows = false;
            dgvBills.AllowUserToResizeRows = false;
            dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBills.BackgroundColor = Color.White;
            dgvBills.BorderStyle = BorderStyle.None;
            dgvBills.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBills.ColumnHeadersHeight = 42;
            dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBills.Columns.AddRange(new DataGridViewColumn[] { colBillsBill, colBillsUnit, colBillsType, colBillsBillDate, colBillsDueDate, colBillsAmount, colBillsPaid, colBillsBalance, colBillsStatus });
            dgvBills.Dock = DockStyle.Fill;
            dgvBills.GridColor = Color.FromArgb(233, 236, 239);
            dgvBills.Location = new Point(0, 0);
            dgvBills.Margin = new Padding(0);
            dgvBills.MultiSelect = false;
            dgvBills.Name = "dgvBills";
            dgvBills.ReadOnly = true;
            dgvBills.RowHeadersVisible = false;
            dgvBills.RowHeadersWidth = 51;
            dgvBills.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBills.Size = new Size(1000, 426);
            dgvBills.TabIndex = 0;
            // 
            // tabPayments
            // 
            tabPayments.BackColor = Color.White;
            tabPayments.Controls.Add(dgvPayments);
            tabPayments.Location = new Point(4, 30);
            tabPayments.Margin = new Padding(0);
            tabPayments.Name = "tabPayments";
            tabPayments.Size = new Size(1000, 426);
            tabPayments.TabIndex = 3;
            tabPayments.Text = "Payments";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.AllowUserToResizeRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPayments.ColumnHeadersHeight = 42;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPayments.Columns.AddRange(new DataGridViewColumn[] { colPaymentsReference, colPaymentsBill, colPaymentsPaidOn, colPaymentsMode, colPaymentsAmount, colPaymentsStatus });
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.GridColor = Color.FromArgb(233, 236, 239);
            dgvPayments.Location = new Point(0, 0);
            dgvPayments.Margin = new Padding(0);
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(1000, 426);
            dgvPayments.TabIndex = 0;
            // 
            // colPaymentsReference
            // 
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.Padding = new Padding(12, 0, 8, 0);
            colPaymentsReference.DefaultCellStyle = dataGridViewCellStyle21;
            colPaymentsReference.FillWeight = 24F;
            colPaymentsReference.HeaderText = "REFERENCE";
            colPaymentsReference.MinimumWidth = 6;
            colPaymentsReference.Name = "colPaymentsReference";
            colPaymentsReference.ReadOnly = true;
            colPaymentsReference.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentsBill
            // 
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.Padding = new Padding(4, 0, 4, 0);
            colPaymentsBill.DefaultCellStyle = dataGridViewCellStyle22;
            colPaymentsBill.FillWeight = 12F;
            colPaymentsBill.HeaderText = "BILL";
            colPaymentsBill.MinimumWidth = 6;
            colPaymentsBill.Name = "colPaymentsBill";
            colPaymentsBill.ReadOnly = true;
            colPaymentsBill.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentsPaidOn
            // 
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.Padding = new Padding(4, 0, 4, 0);
            colPaymentsPaidOn.DefaultCellStyle = dataGridViewCellStyle23;
            colPaymentsPaidOn.FillWeight = 16F;
            colPaymentsPaidOn.HeaderText = "PAID ON";
            colPaymentsPaidOn.MinimumWidth = 6;
            colPaymentsPaidOn.Name = "colPaymentsPaidOn";
            colPaymentsPaidOn.ReadOnly = true;
            colPaymentsPaidOn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentsMode
            // 
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.Padding = new Padding(12, 0, 8, 0);
            colPaymentsMode.DefaultCellStyle = dataGridViewCellStyle24;
            colPaymentsMode.FillWeight = 18F;
            colPaymentsMode.HeaderText = "MODE";
            colPaymentsMode.MinimumWidth = 6;
            colPaymentsMode.Name = "colPaymentsMode";
            colPaymentsMode.ReadOnly = true;
            colPaymentsMode.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentsAmount
            // 
            dataGridViewCellStyle25.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle25.Padding = new Padding(8, 0, 14, 0);
            colPaymentsAmount.DefaultCellStyle = dataGridViewCellStyle25;
            colPaymentsAmount.FillWeight = 16F;
            colPaymentsAmount.HeaderText = "AMOUNT";
            colPaymentsAmount.MinimumWidth = 6;
            colPaymentsAmount.Name = "colPaymentsAmount";
            colPaymentsAmount.ReadOnly = true;
            colPaymentsAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentsStatus
            // 
            dataGridViewCellStyle26.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle26.Padding = new Padding(4, 0, 4, 0);
            colPaymentsStatus.DefaultCellStyle = dataGridViewCellStyle26;
            colPaymentsStatus.FillWeight = 14F;
            colPaymentsStatus.HeaderText = "STATUS";
            colPaymentsStatus.MinimumWidth = 6;
            colPaymentsStatus.Name = "colPaymentsStatus";
            colPaymentsStatus.ReadOnly = true;
            colPaymentsStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabMaintenance
            // 
            tabMaintenance.BackColor = Color.White;
            tabMaintenance.Controls.Add(dgvMaintenance);
            tabMaintenance.Location = new Point(4, 29);
            tabMaintenance.Margin = new Padding(0);
            tabMaintenance.Name = "tabMaintenance";
            tabMaintenance.Size = new Size(1000, 427);
            tabMaintenance.TabIndex = 4;
            tabMaintenance.Text = "Maintenance";
            // 
            // dgvMaintenance
            // 
            dgvMaintenance.AllowUserToAddRows = false;
            dgvMaintenance.AllowUserToDeleteRows = false;
            dgvMaintenance.AllowUserToResizeRows = false;
            dgvMaintenance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaintenance.BackgroundColor = Color.White;
            dgvMaintenance.BorderStyle = BorderStyle.None;
            dgvMaintenance.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMaintenance.ColumnHeadersHeight = 42;
            dgvMaintenance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMaintenance.Columns.AddRange(new DataGridViewColumn[] { colMaintenanceReported, colMaintenanceUnit, colMaintenanceType, colMaintenanceProblem, colMaintenancePriority, colMaintenanceStatus, colMaintenanceCompleted, colMaintenanceCost });
            dgvMaintenance.Dock = DockStyle.Fill;
            dgvMaintenance.GridColor = Color.FromArgb(233, 236, 239);
            dgvMaintenance.Location = new Point(0, 0);
            dgvMaintenance.Margin = new Padding(0);
            dgvMaintenance.MultiSelect = false;
            dgvMaintenance.Name = "dgvMaintenance";
            dgvMaintenance.ReadOnly = true;
            dgvMaintenance.RowHeadersVisible = false;
            dgvMaintenance.RowHeadersWidth = 51;
            dgvMaintenance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaintenance.Size = new Size(1000, 427);
            dgvMaintenance.TabIndex = 0;
            // 
            // colMaintenanceReported
            // 
            dataGridViewCellStyle27.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle27.Padding = new Padding(4, 0, 4, 0);
            colMaintenanceReported.DefaultCellStyle = dataGridViewCellStyle27;
            colMaintenanceReported.FillWeight = 11F;
            colMaintenanceReported.HeaderText = "REPORTED";
            colMaintenanceReported.MinimumWidth = 6;
            colMaintenanceReported.Name = "colMaintenanceReported";
            colMaintenanceReported.ReadOnly = true;
            colMaintenanceReported.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceUnit
            // 
            dataGridViewCellStyle28.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle28.Padding = new Padding(4, 0, 4, 0);
            colMaintenanceUnit.DefaultCellStyle = dataGridViewCellStyle28;
            colMaintenanceUnit.FillWeight = 11F;
            colMaintenanceUnit.HeaderText = "UNIT";
            colMaintenanceUnit.MinimumWidth = 6;
            colMaintenanceUnit.Name = "colMaintenanceUnit";
            colMaintenanceUnit.ReadOnly = true;
            colMaintenanceUnit.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceType
            // 
            dataGridViewCellStyle29.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle29.Padding = new Padding(12, 0, 8, 0);
            colMaintenanceType.DefaultCellStyle = dataGridViewCellStyle29;
            colMaintenanceType.FillWeight = 11F;
            colMaintenanceType.HeaderText = "TYPE";
            colMaintenanceType.MinimumWidth = 6;
            colMaintenanceType.Name = "colMaintenanceType";
            colMaintenanceType.ReadOnly = true;
            colMaintenanceType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceProblem
            // 
            dataGridViewCellStyle30.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle30.Padding = new Padding(12, 0, 8, 0);
            colMaintenanceProblem.DefaultCellStyle = dataGridViewCellStyle30;
            colMaintenanceProblem.FillWeight = 24F;
            colMaintenanceProblem.HeaderText = "PROBLEM";
            colMaintenanceProblem.MinimumWidth = 6;
            colMaintenanceProblem.Name = "colMaintenanceProblem";
            colMaintenanceProblem.ReadOnly = true;
            colMaintenanceProblem.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenancePriority
            // 
            dataGridViewCellStyle31.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle31.Padding = new Padding(4, 0, 4, 0);
            colMaintenancePriority.DefaultCellStyle = dataGridViewCellStyle31;
            colMaintenancePriority.FillWeight = 9F;
            colMaintenancePriority.HeaderText = "PRIORITY";
            colMaintenancePriority.MinimumWidth = 6;
            colMaintenancePriority.Name = "colMaintenancePriority";
            colMaintenancePriority.ReadOnly = true;
            colMaintenancePriority.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceStatus
            // 
            dataGridViewCellStyle32.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle32.Padding = new Padding(4, 0, 4, 0);
            colMaintenanceStatus.DefaultCellStyle = dataGridViewCellStyle32;
            colMaintenanceStatus.FillWeight = 11F;
            colMaintenanceStatus.HeaderText = "STATUS";
            colMaintenanceStatus.MinimumWidth = 6;
            colMaintenanceStatus.Name = "colMaintenanceStatus";
            colMaintenanceStatus.ReadOnly = true;
            colMaintenanceStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceCompleted
            // 
            dataGridViewCellStyle33.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle33.Padding = new Padding(4, 0, 4, 0);
            colMaintenanceCompleted.DefaultCellStyle = dataGridViewCellStyle33;
            colMaintenanceCompleted.FillWeight = 11F;
            colMaintenanceCompleted.HeaderText = "COMPLETED";
            colMaintenanceCompleted.MinimumWidth = 6;
            colMaintenanceCompleted.Name = "colMaintenanceCompleted";
            colMaintenanceCompleted.ReadOnly = true;
            colMaintenanceCompleted.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaintenanceCost
            // 
            dataGridViewCellStyle34.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle34.Padding = new Padding(8, 0, 14, 0);
            colMaintenanceCost.DefaultCellStyle = dataGridViewCellStyle34;
            colMaintenanceCost.FillWeight = 10F;
            colMaintenanceCost.HeaderText = "COST";
            colMaintenanceCost.MinimumWidth = 6;
            colMaintenanceCost.Name = "colMaintenanceCost";
            colMaintenanceCost.ReadOnly = true;
            colMaintenanceCost.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(244, 245, 246);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.FlowDirection = FlowDirection.RightToLeft;
            pnlFooter.Location = new Point(0, 536);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(24, 13, 24, 0);
            pnlFooter.Size = new Size(1040, 64);
            pnlFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.Silver;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.FromArgb(40, 40, 40);
            btnClose.Location = new Point(882, 13);
            btnClose.Margin = new Padding(8, 0, 0, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 38);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // colBillsStatus
            // 
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle20.Padding = new Padding(4, 0, 4, 0);
            colBillsStatus.DefaultCellStyle = dataGridViewCellStyle20;
            colBillsStatus.FillWeight = 13F;
            colBillsStatus.HeaderText = "STATUS";
            colBillsStatus.MinimumWidth = 6;
            colBillsStatus.Name = "colBillsStatus";
            colBillsStatus.ReadOnly = true;
            colBillsStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsBalance
            // 
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle19.Padding = new Padding(8, 0, 14, 0);
            colBillsBalance.DefaultCellStyle = dataGridViewCellStyle19;
            colBillsBalance.FillWeight = 12F;
            colBillsBalance.HeaderText = "BALANCE";
            colBillsBalance.MinimumWidth = 6;
            colBillsBalance.Name = "colBillsBalance";
            colBillsBalance.ReadOnly = true;
            colBillsBalance.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsPaid
            // 
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle18.Padding = new Padding(8, 0, 14, 0);
            colBillsPaid.DefaultCellStyle = dataGridViewCellStyle18;
            colBillsPaid.FillWeight = 12F;
            colBillsPaid.HeaderText = "PAID";
            colBillsPaid.MinimumWidth = 6;
            colBillsPaid.Name = "colBillsPaid";
            colBillsPaid.ReadOnly = true;
            colBillsPaid.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsAmount
            // 
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle17.Padding = new Padding(8, 0, 14, 0);
            colBillsAmount.DefaultCellStyle = dataGridViewCellStyle17;
            colBillsAmount.FillWeight = 12F;
            colBillsAmount.HeaderText = "AMOUNT";
            colBillsAmount.MinimumWidth = 6;
            colBillsAmount.Name = "colBillsAmount";
            colBillsAmount.ReadOnly = true;
            colBillsAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsDueDate
            // 
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.Padding = new Padding(4, 0, 4, 0);
            colBillsDueDate.DefaultCellStyle = dataGridViewCellStyle16;
            colBillsDueDate.FillWeight = 12F;
            colBillsDueDate.HeaderText = "DUE DATE";
            colBillsDueDate.MinimumWidth = 6;
            colBillsDueDate.Name = "colBillsDueDate";
            colBillsDueDate.ReadOnly = true;
            colBillsDueDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsBillDate
            // 
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.Padding = new Padding(4, 0, 4, 0);
            colBillsBillDate.DefaultCellStyle = dataGridViewCellStyle15;
            colBillsBillDate.FillWeight = 12F;
            colBillsBillDate.HeaderText = "BILL DATE";
            colBillsBillDate.MinimumWidth = 6;
            colBillsBillDate.Name = "colBillsBillDate";
            colBillsBillDate.ReadOnly = true;
            colBillsBillDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsType
            // 
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.Padding = new Padding(12, 0, 8, 0);
            colBillsType.DefaultCellStyle = dataGridViewCellStyle14;
            colBillsType.FillWeight = 14F;
            colBillsType.HeaderText = "TYPE";
            colBillsType.MinimumWidth = 6;
            colBillsType.Name = "colBillsType";
            colBillsType.ReadOnly = true;
            colBillsType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsUnit
            // 
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.Padding = new Padding(4, 0, 4, 0);
            colBillsUnit.DefaultCellStyle = dataGridViewCellStyle13;
            colBillsUnit.FillWeight = 8F;
            colBillsUnit.HeaderText = "UNIT";
            colBillsUnit.MinimumWidth = 6;
            colBillsUnit.Name = "colBillsUnit";
            colBillsUnit.ReadOnly = true;
            colBillsUnit.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBillsBill
            // 
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.Padding = new Padding(4, 0, 4, 0);
            colBillsBill.DefaultCellStyle = dataGridViewCellStyle12;
            colBillsBill.FillWeight = 9F;
            colBillsBill.HeaderText = "BILL";
            colBillsBill.MinimumWidth = 6;
            colBillsBill.Name = "colBillsBill";
            colBillsBill.ReadOnly = true;
            colBillsBill.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ResidentHistoryForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1040, 600);
            Controls.Add(tlpRoot);
            Font = new Font("Century Gothic", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResidentHistoryForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Resident History";
            tlpRoot.ResumeLayout(false);
            tabHistory.ResumeLayout(false);
            tabAll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAll).EndInit();
            tabLeases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeases).EndInit();
            tabBills.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBills).EndInit();
            tabPayments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            tabMaintenance.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMaintenance).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Label lblHeader;
        private TabControl tabHistory;
        private TabPage tabAll;
        private DataGridView dgvAll;
        private TabPage tabLeases;
        private DataGridView dgvLeases;
        private TabPage tabBills;
        private DataGridView dgvBills;
        private TabPage tabPayments;
        private DataGridView dgvPayments;
        private TabPage tabMaintenance;
        private DataGridView dgvMaintenance;
        private DataGridViewTextBoxColumn colAllDate;
        private DataGridViewTextBoxColumn colAllType;
        private DataGridViewTextBoxColumn colAllDetails;
        private DataGridViewTextBoxColumn colAllAmount;
        private DataGridViewTextBoxColumn colAllStatus;
        private DataGridViewTextBoxColumn colLeasesUnit;
        private DataGridViewTextBoxColumn colLeasesStart;
        private DataGridViewTextBoxColumn colLeasesEnd;
        private DataGridViewTextBoxColumn colLeasesRent;
        private DataGridViewTextBoxColumn colLeasesDeposit;
        private DataGridViewTextBoxColumn colLeasesStatus;
        private DataGridViewTextBoxColumn colPaymentsReference;
        private DataGridViewTextBoxColumn colPaymentsBill;
        private DataGridViewTextBoxColumn colPaymentsPaidOn;
        private DataGridViewTextBoxColumn colPaymentsMode;
        private DataGridViewTextBoxColumn colPaymentsAmount;
        private DataGridViewTextBoxColumn colPaymentsStatus;
        private DataGridViewTextBoxColumn colMaintenanceReported;
        private DataGridViewTextBoxColumn colMaintenanceUnit;
        private DataGridViewTextBoxColumn colMaintenanceType;
        private DataGridViewTextBoxColumn colMaintenanceProblem;
        private DataGridViewTextBoxColumn colMaintenancePriority;
        private DataGridViewTextBoxColumn colMaintenanceStatus;
        private DataGridViewTextBoxColumn colMaintenanceCompleted;
        private DataGridViewTextBoxColumn colMaintenanceCost;
        private FlowLayoutPanel pnlFooter;
        private Button btnClose;
        private DataGridViewTextBoxColumn colBillsBill;
        private DataGridViewTextBoxColumn colBillsUnit;
        private DataGridViewTextBoxColumn colBillsType;
        private DataGridViewTextBoxColumn colBillsBillDate;
        private DataGridViewTextBoxColumn colBillsDueDate;
        private DataGridViewTextBoxColumn colBillsAmount;
        private DataGridViewTextBoxColumn colBillsPaid;
        private DataGridViewTextBoxColumn colBillsBalance;
        private DataGridViewTextBoxColumn colBillsStatus;
    }
}
