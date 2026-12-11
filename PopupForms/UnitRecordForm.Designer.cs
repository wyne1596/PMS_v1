// Layout of the UnitRecordForm form. Edit it in the Visual Studio designer; the logic is in UnitRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class UnitRecordForm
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
            lblUnitNo = new Label();
            txtUnitNo = new TextBox();
            lblFloor = new Label();
            numFloor = new NumericUpDown();
            lblFurnishing = new Label();
            cboFurnishing = new PMS_v1.UserControls.SearchComboBox();
            lblBaseRent = new Label();
            numBaseRent = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new PMS_v1.UserControls.SearchComboBox();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tlpBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFloor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBaseRent).BeginInit();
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
            lblHeader.Text = "Edit Unit";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblUnitNo, 0, 0);
            tlpBody.Controls.Add(txtUnitNo, 1, 0);
            tlpBody.Controls.Add(lblFloor, 0, 1);
            tlpBody.Controls.Add(numFloor, 1, 1);
            tlpBody.Controls.Add(lblFurnishing, 0, 2);
            tlpBody.Controls.Add(cboFurnishing, 1, 2);
            tlpBody.Controls.Add(lblBaseRent, 0, 3);
            tlpBody.Controls.Add(numBaseRent, 1, 3);
            tlpBody.Controls.Add(lblStatus, 0, 4);
            tlpBody.Controls.Add(cboStatus, 1, 4);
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
            // lblUnitNo
            // 
            lblUnitNo.Dock = DockStyle.Fill;
            lblUnitNo.ForeColor = Color.FromArgb(40, 40, 40);
            lblUnitNo.Location = new Point(27, 12);
            lblUnitNo.Name = "lblUnitNo";
            lblUnitNo.Size = new Size(124, 46);
            lblUnitNo.TabIndex = 0;
            lblUnitNo.Text = "Unit no.";
            lblUnitNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtUnitNo
            // 
            txtUnitNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUnitNo.Location = new Point(157, 21);
            txtUnitNo.MaxLength = 10;
            txtUnitNo.Name = "txtUnitNo";
            txtUnitNo.Size = new Size(256, 28);
            txtUnitNo.TabIndex = 1;
            // 
            // lblFloor
            // 
            lblFloor.Dock = DockStyle.Fill;
            lblFloor.ForeColor = Color.FromArgb(40, 40, 40);
            lblFloor.Location = new Point(27, 58);
            lblFloor.Name = "lblFloor";
            lblFloor.Size = new Size(124, 46);
            lblFloor.TabIndex = 2;
            lblFloor.Text = "Floor";
            lblFloor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numFloor
            // 
            numFloor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numFloor.Location = new Point(157, 67);
            numFloor.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numFloor.Name = "numFloor";
            numFloor.Size = new Size(256, 28);
            numFloor.TabIndex = 3;
            numFloor.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblFurnishing
            // 
            lblFurnishing.Dock = DockStyle.Fill;
            lblFurnishing.ForeColor = Color.FromArgb(40, 40, 40);
            lblFurnishing.Location = new Point(27, 104);
            lblFurnishing.Name = "lblFurnishing";
            lblFurnishing.Size = new Size(124, 46);
            lblFurnishing.TabIndex = 4;
            lblFurnishing.Text = "Furnishing";
            lblFurnishing.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboFurnishing
            // 
            cboFurnishing.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboFurnishing.FormattingEnabled = true;
            cboFurnishing.Items.AddRange(new object[] { "Unfurnished", "Semi-Furnished", "Fully Furnished" });
            cboFurnishing.Location = new Point(157, 112);
            cboFurnishing.Name = "cboFurnishing";
            cboFurnishing.Size = new Size(256, 29);
            cboFurnishing.TabIndex = 5;
            // 
            // lblBaseRent
            // 
            lblBaseRent.Dock = DockStyle.Fill;
            lblBaseRent.ForeColor = Color.FromArgb(40, 40, 40);
            lblBaseRent.Location = new Point(27, 150);
            lblBaseRent.Name = "lblBaseRent";
            lblBaseRent.Size = new Size(124, 46);
            lblBaseRent.TabIndex = 6;
            lblBaseRent.Text = "Base rent";
            lblBaseRent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numBaseRent
            // 
            numBaseRent.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numBaseRent.DecimalPlaces = 2;
            numBaseRent.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numBaseRent.Location = new Point(157, 159);
            numBaseRent.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numBaseRent.Name = "numBaseRent";
            numBaseRent.Size = new Size(256, 28);
            numBaseRent.TabIndex = 7;
            numBaseRent.ThousandsSeparator = true;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(40, 40, 40);
            lblStatus.Location = new Point(27, 196);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(124, 62);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Vacant", "Under Maintenance" });
            cboStatus.Location = new Point(157, 213);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(256, 29);
            cboStatus.TabIndex = 9;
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
            // UnitRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(120F, 120F);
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
            Name = "UnitRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Unit";
            tlpBody.ResumeLayout(false);
            tlpBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFloor).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBaseRent).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblUnitNo;
        private TextBox txtUnitNo;
        private Label lblFloor;
        private NumericUpDown numFloor;
        private Label lblFurnishing;
        private PMS_v1.UserControls.SearchComboBox cboFurnishing;
        private Label lblBaseRent;
        private NumericUpDown numBaseRent;
        private Label lblStatus;
        private PMS_v1.UserControls.SearchComboBox cboStatus;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
