// Layout of the MaintenanceRecordForm form. Edit it in the Visual Studio designer; the logic is in MaintenanceRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class MaintenanceRecordForm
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
            lblUnit = new Label();
            cboUnit = new PMS_v1.UserControls.SearchComboBox();
            lblResident = new Label();
            cboResident = new PMS_v1.UserControls.SearchComboBox();
            lblProblem = new Label();
            txtProblem = new TextBox();
            lblType = new Label();
            cboType = new PMS_v1.UserControls.SearchComboBox();
            lblPriority = new Label();
            cboPriority = new PMS_v1.UserControls.SearchComboBox();
            lblDateReported = new Label();
            dtpDateReported = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new PMS_v1.UserControls.SearchComboBox();
            lblTechnician = new Label();
            cboTechnician = new PMS_v1.UserControls.SearchComboBox();
            lblDateCompleted = new Label();
            dtpDateCompleted = new DateTimePicker();
            lblCost = new Label();
            numCost = new NumericUpDown();
            lblRepairDetails = new Label();
            txtRepairDetails = new TextBox();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tlpBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCost).BeginInit();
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
            lblHeader.Text = "New Request";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblUnit, 0, 0);
            tlpBody.Controls.Add(cboUnit, 1, 0);
            tlpBody.Controls.Add(lblResident, 0, 1);
            tlpBody.Controls.Add(cboResident, 1, 1);
            tlpBody.Controls.Add(lblProblem, 0, 2);
            tlpBody.Controls.Add(txtProblem, 1, 2);
            tlpBody.Controls.Add(lblType, 0, 3);
            tlpBody.Controls.Add(cboType, 1, 3);
            tlpBody.Controls.Add(lblPriority, 0, 4);
            tlpBody.Controls.Add(cboPriority, 1, 4);
            tlpBody.Controls.Add(lblDateReported, 0, 5);
            tlpBody.Controls.Add(dtpDateReported, 1, 5);
            tlpBody.Controls.Add(lblStatus, 0, 6);
            tlpBody.Controls.Add(cboStatus, 1, 6);
            tlpBody.Controls.Add(lblTechnician, 0, 7);
            tlpBody.Controls.Add(cboTechnician, 1, 7);
            tlpBody.Controls.Add(lblDateCompleted, 0, 8);
            tlpBody.Controls.Add(dtpDateCompleted, 1, 8);
            tlpBody.Controls.Add(lblCost, 0, 9);
            tlpBody.Controls.Add(numCost, 1, 9);
            tlpBody.Controls.Add(lblRepairDetails, 0, 10);
            tlpBody.Controls.Add(txtRepairDetails, 1, 10);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 56);
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(24, 12, 24, 0);
            tlpBody.RowCount = 11;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpBody.Size = new Size(440, 610);
            tlpBody.TabIndex = 0;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = false;
            lblUnit.Dock = DockStyle.Fill;
            lblUnit.ForeColor = Color.FromArgb(40, 40, 40);
            lblUnit.Location = new Point(27, 12);
            lblUnit.Margin = new Padding(3, 0, 3, 0);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(124, 46);
            lblUnit.TabIndex = 0;
            lblUnit.Text = "Unit";
            lblUnit.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboUnit
            // 
            cboUnit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboUnit.FormattingEnabled = true;
            cboUnit.Location = new Point(157, 21);
            cboUnit.Name = "cboUnit";
            cboUnit.Size = new Size(256, 27);
            cboUnit.TabIndex = 1;
            // 
            // lblResident
            // 
            lblResident.AutoSize = false;
            lblResident.Dock = DockStyle.Fill;
            lblResident.ForeColor = Color.FromArgb(40, 40, 40);
            lblResident.Location = new Point(27, 58);
            lblResident.Margin = new Padding(3, 0, 3, 0);
            lblResident.Name = "lblResident";
            lblResident.Size = new Size(124, 46);
            lblResident.TabIndex = 2;
            lblResident.Text = "Reported by (optional)";
            lblResident.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboResident
            // 
            cboResident.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboResident.FormattingEnabled = true;
            cboResident.Location = new Point(157, 67);
            cboResident.Name = "cboResident";
            cboResident.Size = new Size(256, 27);
            cboResident.TabIndex = 3;
            // 
            // lblProblem
            // 
            lblProblem.AutoSize = false;
            lblProblem.Dock = DockStyle.Top;
            lblProblem.ForeColor = Color.FromArgb(40, 40, 40);
            lblProblem.Location = new Point(27, 116);
            lblProblem.Margin = new Padding(3, 12, 3, 0);
            lblProblem.Name = "lblProblem";
            lblProblem.Size = new Size(124, 40);
            lblProblem.TabIndex = 4;
            lblProblem.Text = "Problem";
            lblProblem.TextAlign = ContentAlignment.TopLeft;
            // 
            // txtProblem
            // 
            txtProblem.Dock = DockStyle.Fill;
            txtProblem.Location = new Point(157, 110);
            txtProblem.Margin = new Padding(3, 6, 3, 6);
            txtProblem.MaxLength = 255;
            txtProblem.Multiline = true;
            txtProblem.Name = "txtProblem";
            txtProblem.ScrollBars = ScrollBars.Vertical;
            txtProblem.Size = new Size(256, 72);
            txtProblem.TabIndex = 5;
            // 
            // lblType
            // 
            lblType.AutoSize = false;
            lblType.Dock = DockStyle.Fill;
            lblType.ForeColor = Color.FromArgb(40, 40, 40);
            lblType.Location = new Point(27, 188);
            lblType.Margin = new Padding(3, 0, 3, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(124, 46);
            lblType.TabIndex = 6;
            lblType.Text = "Type";
            lblType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboType
            // 
            cboType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboType.FormattingEnabled = true;
            cboType.Items.AddRange(new object[] { "Plumbing", "Electrical", "Appliance", "Structural", "Other" });
            cboType.Location = new Point(157, 197);
            cboType.Name = "cboType";
            cboType.Size = new Size(256, 27);
            cboType.TabIndex = 7;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = false;
            lblPriority.Dock = DockStyle.Fill;
            lblPriority.ForeColor = Color.FromArgb(40, 40, 40);
            lblPriority.Location = new Point(27, 234);
            lblPriority.Margin = new Padding(3, 0, 3, 0);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(124, 46);
            lblPriority.TabIndex = 8;
            lblPriority.Text = "Priority";
            lblPriority.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboPriority
            // 
            cboPriority.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPriority.FormattingEnabled = true;
            cboPriority.Items.AddRange(new object[] { "Low", "Medium", "High", "Urgent" });
            cboPriority.Location = new Point(157, 243);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(256, 27);
            cboPriority.TabIndex = 9;
            // 
            // lblDateReported
            // 
            lblDateReported.AutoSize = false;
            lblDateReported.Dock = DockStyle.Fill;
            lblDateReported.ForeColor = Color.FromArgb(40, 40, 40);
            lblDateReported.Location = new Point(27, 280);
            lblDateReported.Margin = new Padding(3, 0, 3, 0);
            lblDateReported.Name = "lblDateReported";
            lblDateReported.Size = new Size(124, 46);
            lblDateReported.TabIndex = 10;
            lblDateReported.Text = "Date reported";
            lblDateReported.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDateReported
            // 
            dtpDateReported.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDateReported.CustomFormat = "MMM dd, yyyy";
            dtpDateReported.Format = DateTimePickerFormat.Custom;
            dtpDateReported.Location = new Point(157, 289);
            dtpDateReported.Name = "dtpDateReported";
            dtpDateReported.Size = new Size(256, 27);
            dtpDateReported.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = false;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(40, 40, 40);
            lblStatus.Location = new Point(27, 326);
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
            cboStatus.Items.AddRange(new object[] { "Open", "In Progress", "Resolved", "Closed" });
            cboStatus.Location = new Point(157, 335);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(256, 27);
            cboStatus.TabIndex = 13;
            // 
            // lblTechnician
            // 
            lblTechnician.AutoSize = false;
            lblTechnician.Dock = DockStyle.Fill;
            lblTechnician.ForeColor = Color.FromArgb(40, 40, 40);
            lblTechnician.Location = new Point(27, 372);
            lblTechnician.Margin = new Padding(3, 0, 3, 0);
            lblTechnician.Name = "lblTechnician";
            lblTechnician.Size = new Size(124, 46);
            lblTechnician.TabIndex = 14;
            lblTechnician.Text = "Assigned to (optional)";
            lblTechnician.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboTechnician
            // 
            cboTechnician.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTechnician.FormattingEnabled = true;
            cboTechnician.Location = new Point(157, 381);
            cboTechnician.Name = "cboTechnician";
            cboTechnician.Size = new Size(256, 27);
            cboTechnician.TabIndex = 15;
            // 
            // lblDateCompleted
            // 
            lblDateCompleted.AutoSize = false;
            lblDateCompleted.Dock = DockStyle.Fill;
            lblDateCompleted.ForeColor = Color.FromArgb(40, 40, 40);
            lblDateCompleted.Location = new Point(27, 418);
            lblDateCompleted.Margin = new Padding(3, 0, 3, 0);
            lblDateCompleted.Name = "lblDateCompleted";
            lblDateCompleted.Size = new Size(124, 46);
            lblDateCompleted.TabIndex = 16;
            lblDateCompleted.Text = "Date completed (optional)";
            lblDateCompleted.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDateCompleted
            // 
            dtpDateCompleted.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDateCompleted.Checked = false;
            dtpDateCompleted.CustomFormat = "MMM dd, yyyy";
            dtpDateCompleted.Format = DateTimePickerFormat.Custom;
            dtpDateCompleted.Location = new Point(157, 427);
            dtpDateCompleted.Name = "dtpDateCompleted";
            dtpDateCompleted.ShowCheckBox = true;
            dtpDateCompleted.Size = new Size(256, 27);
            dtpDateCompleted.TabIndex = 17;
            // 
            // lblCost
            // 
            lblCost.AutoSize = false;
            lblCost.Dock = DockStyle.Fill;
            lblCost.ForeColor = Color.FromArgb(40, 40, 40);
            lblCost.Location = new Point(27, 464);
            lblCost.Margin = new Padding(3, 0, 3, 0);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(124, 46);
            lblCost.TabIndex = 18;
            lblCost.Text = "Cost (optional)";
            lblCost.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numCost
            // 
            numCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numCost.DecimalPlaces = 2;
            numCost.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numCost.Location = new Point(157, 473);
            numCost.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numCost.Name = "numCost";
            numCost.Size = new Size(256, 27);
            numCost.TabIndex = 19;
            numCost.ThousandsSeparator = true;
            // 
            // lblRepairDetails
            // 
            lblRepairDetails.AutoSize = false;
            lblRepairDetails.Dock = DockStyle.Top;
            lblRepairDetails.ForeColor = Color.FromArgb(40, 40, 40);
            lblRepairDetails.Location = new Point(27, 522);
            lblRepairDetails.Margin = new Padding(3, 12, 3, 0);
            lblRepairDetails.Name = "lblRepairDetails";
            lblRepairDetails.Size = new Size(124, 40);
            lblRepairDetails.TabIndex = 20;
            lblRepairDetails.Text = "Repair details (optional)";
            lblRepairDetails.TextAlign = ContentAlignment.TopLeft;
            // 
            // txtRepairDetails
            // 
            txtRepairDetails.Dock = DockStyle.Fill;
            txtRepairDetails.Location = new Point(157, 516);
            txtRepairDetails.Margin = new Padding(3, 6, 3, 6);
            txtRepairDetails.MaxLength = 255;
            txtRepairDetails.Multiline = true;
            txtRepairDetails.Name = "txtRepairDetails";
            txtRepairDetails.ScrollBars = ScrollBars.Vertical;
            txtRepairDetails.Size = new Size(256, 72);
            txtRepairDetails.TabIndex = 21;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(244, 245, 246);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 666);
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
            // MaintenanceRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 730);
            Controls.Add(tlpBody);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new Font("Century Gothic", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MaintenanceRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Request";
            tlpBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numCost).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblUnit;
        private PMS_v1.UserControls.SearchComboBox cboUnit;
        private Label lblResident;
        private PMS_v1.UserControls.SearchComboBox cboResident;
        private Label lblProblem;
        private TextBox txtProblem;
        private Label lblType;
        private PMS_v1.UserControls.SearchComboBox cboType;
        private Label lblPriority;
        private PMS_v1.UserControls.SearchComboBox cboPriority;
        private Label lblDateReported;
        private DateTimePicker dtpDateReported;
        private Label lblStatus;
        private PMS_v1.UserControls.SearchComboBox cboStatus;
        private Label lblTechnician;
        private PMS_v1.UserControls.SearchComboBox cboTechnician;
        private Label lblDateCompleted;
        private DateTimePicker dtpDateCompleted;
        private Label lblCost;
        private NumericUpDown numCost;
        private Label lblRepairDetails;
        private TextBox txtRepairDetails;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
