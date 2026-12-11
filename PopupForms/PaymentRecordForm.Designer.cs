// Layout of the PaymentRecordForm form. Edit it in the Visual Studio designer; the logic is in PaymentRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class PaymentRecordForm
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
            lblBill = new Label();
            cboBill = new PMS_v1.UserControls.SearchComboBox();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblMode = new Label();
            cboMode = new PMS_v1.UserControls.SearchComboBox();
            lblPaymentDate = new Label();
            dtpPaymentDate = new DateTimePicker();
            lblRefNo = new Label();
            txtRefNo = new TextBox();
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
            lblHeader.Text = "New Payment";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblBill, 0, 0);
            tlpBody.Controls.Add(cboBill, 1, 0);
            tlpBody.Controls.Add(lblAmount, 0, 1);
            tlpBody.Controls.Add(numAmount, 1, 1);
            tlpBody.Controls.Add(lblMode, 0, 2);
            tlpBody.Controls.Add(cboMode, 1, 2);
            tlpBody.Controls.Add(lblPaymentDate, 0, 3);
            tlpBody.Controls.Add(dtpPaymentDate, 1, 3);
            tlpBody.Controls.Add(lblRefNo, 0, 4);
            tlpBody.Controls.Add(txtRefNo, 1, 4);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 56);
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(24, 12, 24, 0);
            tlpBody.RowCount = 5;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.Size = new Size(440, 258);
            tlpBody.TabIndex = 0;
            // 
            // lblBill
            // 
            lblBill.AutoSize = false;
            lblBill.Dock = DockStyle.Fill;
            lblBill.ForeColor = Color.FromArgb(40, 40, 40);
            lblBill.Location = new Point(27, 12);
            lblBill.Margin = new Padding(3, 0, 3, 0);
            lblBill.Name = "lblBill";
            lblBill.Size = new Size(124, 46);
            lblBill.TabIndex = 0;
            lblBill.Text = "Bill";
            lblBill.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboBill
            // 
            cboBill.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboBill.FormattingEnabled = true;
            cboBill.Location = new Point(157, 21);
            cboBill.Name = "cboBill";
            cboBill.Size = new Size(256, 27);
            cboBill.TabIndex = 1;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = false;
            lblAmount.Dock = DockStyle.Fill;
            lblAmount.ForeColor = Color.FromArgb(40, 40, 40);
            lblAmount.Location = new Point(27, 58);
            lblAmount.Margin = new Padding(3, 0, 3, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(124, 46);
            lblAmount.TabIndex = 2;
            lblAmount.Text = "Amount";
            lblAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numAmount
            // 
            numAmount.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numAmount.Location = new Point(157, 67);
            numAmount.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(256, 27);
            numAmount.TabIndex = 3;
            numAmount.ThousandsSeparator = true;
            // 
            // lblMode
            // 
            lblMode.AutoSize = false;
            lblMode.Dock = DockStyle.Fill;
            lblMode.ForeColor = Color.FromArgb(40, 40, 40);
            lblMode.Location = new Point(27, 104);
            lblMode.Margin = new Padding(3, 0, 3, 0);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(124, 46);
            lblMode.TabIndex = 4;
            lblMode.Text = "Payment mode";
            lblMode.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboMode
            // 
            cboMode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboMode.FormattingEnabled = true;
            cboMode.Items.AddRange(new object[] { "Cash", "Bank Transfer", "E-Wallet", "Check", "Credit Card", "Debit Card" });
            cboMode.Location = new Point(157, 113);
            cboMode.Name = "cboMode";
            cboMode.Size = new Size(256, 27);
            cboMode.TabIndex = 5;
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.AutoSize = false;
            lblPaymentDate.Dock = DockStyle.Fill;
            lblPaymentDate.ForeColor = Color.FromArgb(40, 40, 40);
            lblPaymentDate.Location = new Point(27, 150);
            lblPaymentDate.Margin = new Padding(3, 0, 3, 0);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Size = new Size(124, 46);
            lblPaymentDate.TabIndex = 6;
            lblPaymentDate.Text = "Payment date";
            lblPaymentDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpPaymentDate
            // 
            dtpPaymentDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpPaymentDate.CustomFormat = "MMM dd, yyyy";
            dtpPaymentDate.Format = DateTimePickerFormat.Custom;
            dtpPaymentDate.Location = new Point(157, 159);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.Size = new Size(256, 27);
            dtpPaymentDate.TabIndex = 7;
            // 
            // lblRefNo
            // 
            lblRefNo.AutoSize = false;
            lblRefNo.Dock = DockStyle.Fill;
            lblRefNo.ForeColor = Color.FromArgb(40, 40, 40);
            lblRefNo.Location = new Point(27, 196);
            lblRefNo.Margin = new Padding(3, 0, 3, 0);
            lblRefNo.Name = "lblRefNo";
            lblRefNo.Size = new Size(124, 46);
            lblRefNo.TabIndex = 8;
            lblRefNo.Text = "Reference no. (optional)";
            lblRefNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtRefNo
            // 
            txtRefNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRefNo.Location = new Point(157, 205);
            txtRefNo.MaxLength = 45;
            txtRefNo.Name = "txtRefNo";
            txtRefNo.Size = new Size(256, 27);
            txtRefNo.TabIndex = 9;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(244, 245, 246);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 314);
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
            // PaymentRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 378);
            Controls.Add(tlpBody);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new Font("Century Gothic", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaymentRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Payment";
            tlpBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblBill;
        private PMS_v1.UserControls.SearchComboBox cboBill;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Label lblMode;
        private PMS_v1.UserControls.SearchComboBox cboMode;
        private Label lblPaymentDate;
        private DateTimePicker dtpPaymentDate;
        private Label lblRefNo;
        private TextBox txtRefNo;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
