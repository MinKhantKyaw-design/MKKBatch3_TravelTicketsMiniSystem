using System.Windows.Forms;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    partial class FrmCustomer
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvData = new DataGridView();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPhoneNumber = new TextBox();

            colEdit = new DataGridViewButtonColumn();
            colCustomerId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPhoneNumber = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();

            // === DataGridView ===
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] {
                colEdit, colCustomerId, colFullName, colEmail, colPhoneNumber
            });
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(0, 180);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(800, 250);
            dgvData.TabIndex = 0;
            dgvData.CellContentClick += dgvData_CellContentClick;

            // === Buttons ===
            btnSave.BackColor = Color.DarkSeaGreen;
            btnSave.Location = new Point(350, 120);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            btnCancel.BackColor = SystemColors.AppWorkspace;
            btnCancel.Location = new Point(230, 120);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // === Labels & TextBoxes ===
            label1.AutoSize = true;
            label1.Location = new Point(80, 20);
            label1.Text = "Full Name";

            txtFullName.Location = new Point(200, 20);
            txtFullName.Size = new Size(250, 31);

            label2.AutoSize = true;
            label2.Location = new Point(80, 55);
            label2.Text = "Email";

            txtEmail.Location = new Point(200, 55);
            txtEmail.Size = new Size(250, 31);

            label3.AutoSize = true;
            label3.Location = new Point(80, 90);
            label3.Text = "Phone Number";

            txtPhoneNumber.Location = new Point(200, 90);
            txtPhoneNumber.Size = new Size(250, 31);

            // === DataGridView Columns ===
            colEdit.HeaderText = "Edit";
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.Width = 100;

            colCustomerId.DataPropertyName = "CustomerId";
            colCustomerId.HeaderText = "Customer Id";
            colCustomerId.Name = "colCustomerId";
            colCustomerId.ReadOnly = true;
            colCustomerId.Visible = false;

            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Full Name";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            colFullName.Width = 200;

            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            colEmail.Width = 200;

            colPhoneNumber.DataPropertyName = "PhoneNumber";
            colPhoneNumber.HeaderText = "Phone Number";
            colPhoneNumber.Name = "colPhoneNumber";
            colPhoneNumber.ReadOnly = true;
            colPhoneNumber.Width = 150;

            // === FrmCustomer ===
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 430);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtEmail);
            Controls.Add(txtFullName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvData);
            Name = "FrmCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer";
            Load += FrmCustomer_Load;

            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvData;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhoneNumber;

        private DataGridViewButtonColumn colEdit;
        private DataGridViewTextBoxColumn colCustomerId;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhoneNumber;
    }
}
