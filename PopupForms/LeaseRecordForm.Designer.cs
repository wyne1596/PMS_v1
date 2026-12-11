// Layout of the LeaseRecordForm form. Edit it in the Visual Studio designer; the logic is in LeaseRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class LeaseRecordForm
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
            lblHeader = new Label();
            tlpBody = new TableLayoutPanel();
            lblTenant = new Label();
            cboTenant = new PMS_v1.UserControls.SearchComboBox();
            lblUnit = new Label();
            cboUnit = new PMS_v1.UserControls.SearchComboBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            lblMonthlyRent = new Label();
            numMonthlyRent = new NumericUpDown();
            lblDeposit = new Label();
            numDeposit = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new PMS_v1.UserControls.SearchComboBox();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tlpBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonthlyRent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDeposit).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.BackColor = Color.FromArgb(72, 149, 199);
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Century Gothic", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Margin = new Padding(0);
            lblHeader.Name = "lblHeader";
            lblHeader.Padding = new Padding(24, 0, 0, 0);
            lblHeader.Size = new Size(440, 56);
            lblHeader.TabIndex = 2;
            lblHeader.Text = "New Lease";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblTenant, 0, 0);
            tlpBody.Controls.Add(cboTenant, 1, 0);
            tlpBody.Controls.Add(lblUnit, 0, 1);
            tlpBody.Controls.Add(cboUnit, 1, 1);
            tlpBody.Controls.Add(lblStartDate, 0, 2);
            tlpBody.Controls.Add(dtpStartDate, 1, 2);
            tlpBody.Controls.Add(lblEndDate, 0, 3);
            tlpBody.Controls.Add(dtpEndDate, 1, 3);
            tlpBody.Controls.Add(lblMonthlyRent, 0, 4);
            tlpBody.Controls.Add(numMonthlyRent, 1, 4);
            tlpBody.Controls.Add(lblDeposit, 0, 5);
            tlpBody.Controls.Add(numDeposit, 1, 5);
            tlpBody.Controls.Add(lblStatus, 0, 6);
            tlpBody.Controls.Add(cboStatus, 1, 6);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 56);
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(24, 12, 24, 0);
            tlpBody.RowCount = 7;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.Size = new Size(440, 350);
            tlpBody.TabIndex = 0;
            // 
            // lblTenant
            // 
            lblTenant.AutoSize = false;
            lblTenant.Dock = DockStyle.Fill;
            lblTenant.ForeColor = Color.FromArgb(40, 40, 40);
            lblTenant.Location = new Point(27, 12);
            lblTenant.Margin = new Padding(3, 0, 3, 0);
            lblTenant.Name = "lblTenant";
            lblTenant.Size = new Size(124, 46);
            lblTenant.TabIndex = 0;
            lblTenant.Text = "Tenant";
            lblTenant.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboTenant
            // 
            cboTenant.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTenant.FormattingEnabled = true;
            cboTenant.Location = new Point(157, 21);
            cboTenant.Name = "cboTenant";
            cboTenant.Size = new Size(256, 27);
            cboTenant.TabIndex = 1;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = false;
            lblUnit.Dock = DockStyle.Fill;
            lblUnit.ForeColor = Color.FromArgb(40, 40, 40);
            lblUnit.Location = new Point(27, 58);
            lblUnit.Margin = new Padding(3, 0, 3, 0);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(124, 46);
            lblUnit.TabIndex = 2;
            lblUnit.Text = "Unit";
            lblUnit.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboUnit
            // 
            cboUnit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboUnit.FormattingEnabled = true;
            cboUnit.Location = new Point(157, 67);
            cboUnit.Name = "cboUnit";
            cboUnit.Size = new Size(256, 27);
            cboUnit.TabIndex = 3;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = false;
            lblStartDate.Dock = DockStyle.Fill;
            lblStartDate.ForeColor = Color.FromArgb(40, 40, 40);
            lblStartDate.Location = new Point(27, 104);
            lblStartDate.Margin = new Padding(3, 0, 3, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(124, 46);
            lblStartDate.TabIndex = 4;
            lblStartDate.Text = "Start date";
            lblStartDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpStartDate.CustomFormat = "MMM dd, yyyy";
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(157, 113);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(256, 27);
            dtpStartDate.TabIndex = 5;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = false;
            lblEndDate.Dock = DockStyle.Fill;
            lblEndDate.ForeColor = Color.FromArgb(40, 40, 40);
            lblEndDate.Location = new Point(27, 150);
            lblEndDate.Margin = new Padding(3, 0, 3, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(124, 46);
            lblEndDate.TabIndex = 6;
            lblEndDate.Text = "End date";
            lblEndDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpEndDate.CustomFormat = "MMM dd, yyyy";
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(157, 159);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(256, 27);
            dtpEndDate.TabIndex = 7;
            // 
            // lblMonthlyRent
            // 
            lblMonthlyRent.AutoSize = false;
            lblMonthlyRent.Dock = DockStyle.Fill;
            lblMonthlyRent.ForeColor = Color.FromArgb(40, 40, 40);
            lblMonthlyRent.Location = new Point(27, 196);
            lblMonthlyRent.Margin = new Padding(3, 0, 3, 0);
            lblMonthlyRent.Name = "lblMonthlyRent";
            lblMonthlyRent.Size = new Size(124, 46);
            lblMonthlyRent.TabIndex = 8;
            lblMonthlyRent.Text = "Monthly rent";
            lblMonthlyRent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numMonthlyRent
            // 
            numMonthlyRent.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numMonthlyRent.DecimalPlaces = 2;
            numMonthlyRent.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numMonthlyRent.Location = new Point(157, 205);
            numMonthlyRent.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numMonthlyRent.Name = "numMonthlyRent";
            numMonthlyRent.Size = new Size(256, 27);
            numMonthlyRent.TabIndex = 9;
            numMonthlyRent.ThousandsSeparator = true;
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = false;
            lblDeposit.Dock = DockStyle.Fill;
            lblDeposit.ForeColor = Color.FromArgb(40, 40, 40);
            lblDeposit.Location = new Point(27, 242);
            lblDeposit.Margin = new Padding(3, 0, 3, 0);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(124, 46);
            lblDeposit.TabIndex = 10;
            lblDeposit.Text = "Deposit (optional)";
            lblDeposit.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numDeposit
            // 
            numDeposit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numDeposit.DecimalPlaces = 2;
            numDeposit.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numDeposit.Location = new Point(157, 251);
            numDeposit.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numDeposit.Name = "numDeposit";
            numDeposit.Size = new Size(256, 27);
            numDeposit.TabIndex = 11;
            numDeposit.ThousandsSeparator = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = false;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(40, 40, 40);
            lblStatus.Location = new Point(27, 288);
            lblStatus.Margin = new Padding(3, 0, 3, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(124, 46);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(157, 297);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(256, 27);
            cboStatus.TabIndex = 13;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(244, 245, 246);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 406);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(440, 64);
            pnlFooter.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(106, 168, 35);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(306, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.Silver;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.FromArgb(40, 40, 40);
            btnCancel.Location = new Point(188, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // LeaseRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 470);
            Controls.Add(tlpBody);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new Font("Century Gothic", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LeaseRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Lease";
            tlpBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numMonthlyRent).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDeposit).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblTenant;
        private PMS_v1.UserControls.SearchComboBox cboTenant;
        private Label lblUnit;
        private PMS_v1.UserControls.SearchComboBox cboUnit;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblMonthlyRent;
        private NumericUpDown numMonthlyRent;
        private Label lblDeposit;
        private NumericUpDown numDeposit;
        private Label lblStatus;
        private PMS_v1.UserControls.SearchComboBox cboStatus;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
