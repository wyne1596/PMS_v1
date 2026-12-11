// Layout of the BillRecordForm form. Edit it in the Visual Studio designer; the logic is in BillRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class BillRecordForm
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
            lblLease = new Label();
            cboLease = new PMS_v1.UserControls.SearchComboBox();
            lblBillType = new Label();
            cboBillType = new PMS_v1.UserControls.SearchComboBox();
            lblBillDate = new Label();
            dtpBillDate = new DateTimePicker();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblCancel = new Label();
            cboCancel = new PMS_v1.UserControls.SearchComboBox();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tlpBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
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
            lblHeader.Text = "New Bill";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblLease, 0, 0);
            tlpBody.Controls.Add(cboLease, 1, 0);
            tlpBody.Controls.Add(lblBillType, 0, 1);
            tlpBody.Controls.Add(cboBillType, 1, 1);
            tlpBody.Controls.Add(lblBillDate, 0, 2);
            tlpBody.Controls.Add(dtpBillDate, 1, 2);
            tlpBody.Controls.Add(lblDueDate, 0, 3);
            tlpBody.Controls.Add(dtpDueDate, 1, 3);
            tlpBody.Controls.Add(lblAmount, 0, 4);
            tlpBody.Controls.Add(numAmount, 1, 4);
            tlpBody.Controls.Add(lblCancel, 0, 5);
            tlpBody.Controls.Add(cboCancel, 1, 5);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 56);
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(24, 12, 24, 0);
            tlpBody.RowCount = 6;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.Size = new Size(440, 304);
            tlpBody.TabIndex = 0;
            // 
            // lblLease
            // 
            lblLease.Dock = DockStyle.Fill;
            lblLease.ForeColor = Color.FromArgb(40, 40, 40);
            lblLease.Location = new Point(27, 12);
            lblLease.Name = "lblLease";
            lblLease.Size = new Size(124, 46);
            lblLease.TabIndex = 0;
            lblLease.Text = "Tenant / unit";
            lblLease.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboLease
            // 
            cboLease.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLease.FormattingEnabled = true;
            cboLease.Location = new Point(157, 20);
            cboLease.Name = "cboLease";
            cboLease.Size = new Size(256, 29);
            cboLease.TabIndex = 1;
            // 
            // lblBillType
            // 
            lblBillType.Dock = DockStyle.Fill;
            lblBillType.ForeColor = Color.FromArgb(40, 40, 40);
            lblBillType.Location = new Point(27, 58);
            lblBillType.Name = "lblBillType";
            lblBillType.Size = new Size(124, 46);
            lblBillType.TabIndex = 2;
            lblBillType.Text = "Bill type";
            lblBillType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboBillType
            // 
            cboBillType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboBillType.FormattingEnabled = true;
            cboBillType.Items.AddRange(new object[] { "Rent", "Utilities", "Penalty", "Association Dues", "Other" });
            cboBillType.Location = new Point(157, 66);
            cboBillType.Name = "cboBillType";
            cboBillType.Size = new Size(256, 29);
            cboBillType.TabIndex = 3;
            // 
            // lblBillDate
            // 
            lblBillDate.Dock = DockStyle.Fill;
            lblBillDate.ForeColor = Color.FromArgb(40, 40, 40);
            lblBillDate.Location = new Point(27, 104);
            lblBillDate.Name = "lblBillDate";
            lblBillDate.Size = new Size(124, 46);
            lblBillDate.TabIndex = 4;
            lblBillDate.Text = "Bill date";
            lblBillDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpBillDate
            // 
            dtpBillDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpBillDate.CustomFormat = "MMM dd, yyyy";
            dtpBillDate.Format = DateTimePickerFormat.Custom;
            dtpBillDate.Location = new Point(157, 113);
            dtpBillDate.Name = "dtpBillDate";
            dtpBillDate.Size = new Size(256, 28);
            dtpBillDate.TabIndex = 5;
            // 
            // lblDueDate
            // 
            lblDueDate.Dock = DockStyle.Fill;
            lblDueDate.ForeColor = Color.FromArgb(40, 40, 40);
            lblDueDate.Location = new Point(27, 150);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(124, 46);
            lblDueDate.TabIndex = 6;
            lblDueDate.Text = "Due date";
            lblDueDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDueDate.CustomFormat = "MMM dd, yyyy";
            dtpDueDate.Format = DateTimePickerFormat.Custom;
            dtpDueDate.Location = new Point(157, 159);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(256, 28);
            dtpDueDate.TabIndex = 7;
            // 
            // lblAmount
            // 
            lblAmount.Dock = DockStyle.Fill;
            lblAmount.ForeColor = Color.FromArgb(40, 40, 40);
            lblAmount.Location = new Point(27, 196);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(124, 46);
            lblAmount.TabIndex = 8;
            lblAmount.Text = "Amount";
            lblAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numAmount
            // 
            numAmount.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numAmount.Location = new Point(157, 205);
            numAmount.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(256, 28);
            numAmount.TabIndex = 9;
            numAmount.ThousandsSeparator = true;
            // 
            // lblCancel
            // 
            lblCancel.Dock = DockStyle.Fill;
            lblCancel.ForeColor = Color.FromArgb(40, 40, 40);
            lblCancel.Location = new Point(27, 242);
            lblCancel.Name = "lblCancel";
            lblCancel.Size = new Size(124, 62);
            lblCancel.TabIndex = 10;
            lblCancel.Text = "Cancel bill";
            lblCancel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCancel
            // 
            cboCancel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCancel.FormattingEnabled = true;
            cboCancel.Items.AddRange(new object[] { "No", "Yes" });
            cboCancel.Location = new Point(157, 259);
            cboCancel.Name = "cboCancel";
            cboCancel.Size = new Size(256, 29);
            cboCancel.TabIndex = 11;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(244, 245, 246);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 360);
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
            // BillRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 424);
            Controls.Add(tlpBody);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new Font("Century Gothic", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BillRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Bill";
            tlpBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblLease;
        private PMS_v1.UserControls.SearchComboBox cboLease;
        private Label lblBillType;
        private PMS_v1.UserControls.SearchComboBox cboBillType;
        private Label lblBillDate;
        private DateTimePicker dtpBillDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Label lblCancel;
        private PMS_v1.UserControls.SearchComboBox cboCancel;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
