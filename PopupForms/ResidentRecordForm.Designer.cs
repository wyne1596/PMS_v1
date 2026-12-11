// Layout of the ResidentRecordForm form. Edit it in the Visual Studio designer; the logic is in ResidentRecordForm.cs.

#nullable disable

namespace PMS_v1
{
    partial class ResidentRecordForm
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblContact = new Label();
            txtContact = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblBirthdate = new Label();
            dtpBirthdate = new DateTimePicker();
            lblEmergency = new Label();
            txtEmergency = new TextBox();
            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tlpBody.SuspendLayout();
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
            lblHeader.Text = "New Resident";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Controls.Add(lblFirstName, 0, 0);
            tlpBody.Controls.Add(txtFirstName, 1, 0);
            tlpBody.Controls.Add(lblLastName, 0, 1);
            tlpBody.Controls.Add(txtLastName, 1, 1);
            tlpBody.Controls.Add(lblContact, 0, 2);
            tlpBody.Controls.Add(txtContact, 1, 2);
            tlpBody.Controls.Add(lblEmail, 0, 3);
            tlpBody.Controls.Add(txtEmail, 1, 3);
            tlpBody.Controls.Add(lblBirthdate, 0, 4);
            tlpBody.Controls.Add(dtpBirthdate, 1, 4);
            tlpBody.Controls.Add(lblEmergency, 0, 5);
            tlpBody.Controls.Add(txtEmergency, 1, 5);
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
            // lblFirstName
            // 
            lblFirstName.AutoSize = false;
            lblFirstName.Dock = DockStyle.Fill;
            lblFirstName.ForeColor = Color.FromArgb(40, 40, 40);
            lblFirstName.Location = new Point(27, 12);
            lblFirstName.Margin = new Padding(3, 0, 3, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(124, 46);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First name";
            lblFirstName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFirstName
            // 
            txtFirstName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFirstName.Location = new Point(157, 21);
            txtFirstName.MaxLength = 45;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(256, 27);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = false;
            lblLastName.Dock = DockStyle.Fill;
            lblLastName.ForeColor = Color.FromArgb(40, 40, 40);
            lblLastName.Location = new Point(27, 58);
            lblLastName.Margin = new Padding(3, 0, 3, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(124, 46);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last name";
            lblLastName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtLastName
            // 
            txtLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLastName.Location = new Point(157, 67);
            txtLastName.MaxLength = 45;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(256, 27);
            txtLastName.TabIndex = 3;
            // 
            // lblContact
            // 
            lblContact.AutoSize = false;
            lblContact.Dock = DockStyle.Fill;
            lblContact.ForeColor = Color.FromArgb(40, 40, 40);
            lblContact.Location = new Point(27, 104);
            lblContact.Margin = new Padding(3, 0, 3, 0);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(124, 46);
            lblContact.TabIndex = 4;
            lblContact.Text = "Contact no. (optional)";
            lblContact.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtContact
            // 
            txtContact.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtContact.Location = new Point(157, 113);
            txtContact.MaxLength = 11;
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(256, 27);
            txtContact.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = false;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.ForeColor = Color.FromArgb(40, 40, 40);
            lblEmail.Location = new Point(27, 150);
            lblEmail.Margin = new Padding(3, 0, 3, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(124, 46);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email (optional)";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(157, 159);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(256, 27);
            txtEmail.TabIndex = 7;
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = false;
            lblBirthdate.Dock = DockStyle.Fill;
            lblBirthdate.ForeColor = Color.FromArgb(40, 40, 40);
            lblBirthdate.Location = new Point(27, 196);
            lblBirthdate.Margin = new Padding(3, 0, 3, 0);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(124, 46);
            lblBirthdate.TabIndex = 8;
            lblBirthdate.Text = "Birthdate (optional)";
            lblBirthdate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpBirthdate
            // 
            dtpBirthdate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpBirthdate.Checked = false;
            dtpBirthdate.CustomFormat = "MMM dd, yyyy";
            dtpBirthdate.Format = DateTimePickerFormat.Custom;
            dtpBirthdate.Location = new Point(157, 205);
            dtpBirthdate.Name = "dtpBirthdate";
            dtpBirthdate.ShowCheckBox = true;
            dtpBirthdate.Size = new Size(256, 27);
            dtpBirthdate.TabIndex = 9;
            // 
            // lblEmergency
            // 
            lblEmergency.AutoSize = false;
            lblEmergency.Dock = DockStyle.Fill;
            lblEmergency.ForeColor = Color.FromArgb(40, 40, 40);
            lblEmergency.Location = new Point(27, 242);
            lblEmergency.Margin = new Padding(3, 0, 3, 0);
            lblEmergency.Name = "lblEmergency";
            lblEmergency.Size = new Size(124, 46);
            lblEmergency.TabIndex = 10;
            lblEmergency.Text = "Emergency no. (optional)";
            lblEmergency.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmergency
            // 
            txtEmergency.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmergency.Location = new Point(157, 251);
            txtEmergency.MaxLength = 11;
            txtEmergency.Name = "txtEmergency";
            txtEmergency.Size = new Size(256, 27);
            txtEmergency.TabIndex = 11;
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
            // ResidentRecordForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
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
            Name = "ResidentRecordForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Resident";
            tlpBody.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private TableLayoutPanel tlpBody;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblBirthdate;
        private DateTimePicker dtpBirthdate;
        private Label lblEmergency;
        private TextBox txtEmergency;
        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}
