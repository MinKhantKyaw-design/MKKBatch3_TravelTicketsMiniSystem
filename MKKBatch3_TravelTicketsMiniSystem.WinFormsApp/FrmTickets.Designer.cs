using System.Windows.Forms;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    partial class FrmTickets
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
            colEdit = new DataGridViewButtonColumn();
            colTicketId = new DataGridViewTextBoxColumn();
            colTripId = new DataGridViewTextBoxColumn();
            colCustomerId = new DataGridViewTextBoxColumn();
            colSeatNumbers = new DataGridViewTextBoxColumn();
            colBookingStatus = new DataGridViewCheckBoxColumn();
            colIsPaid = new DataGridViewCheckBoxColumn();
            colTotalPrice = new DataGridViewTextBoxColumn();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtTripId = new TextBox();
            txtCustomerId = new TextBox();
            txtSeatNumbers = new TextBox();
            dtpBookingDate = new DateTimePicker();
            chkBookingStatus = new CheckBox();
            chkIsPaid = new CheckBox();
            txtTotalPrice = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] { colEdit, colTicketId, colTripId, colCustomerId, colSeatNumbers, colBookingStatus, colIsPaid, colTotalPrice });
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(0, 274);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(1012, 287);
            dgvData.TabIndex = 0;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.MinimumWidth = 8;
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            // 
            // colTicketId
            // 
            colTicketId.DataPropertyName = "TicketId";
            colTicketId.HeaderText = "Ticket Id";
            colTicketId.MinimumWidth = 8;
            colTicketId.Name = "colTicketId";
            colTicketId.ReadOnly = true;
            colTicketId.Visible = false;
            colTicketId.Width = 150;
            // 
            // colTripId
            // 
            colTripId.DataPropertyName = "TripId";
            colTripId.HeaderText = "Trip Id";
            colTripId.MinimumWidth = 8;
            colTripId.Name = "colTripId";
            colTripId.ReadOnly = true;
            colTripId.Width = 150;
            // 
            // colCustomerId
            // 
            colCustomerId.DataPropertyName = "CustomerId";
            colCustomerId.HeaderText = "Customer Id";
            colCustomerId.MinimumWidth = 8;
            colCustomerId.Name = "colCustomerId";
            colCustomerId.ReadOnly = true;
            colCustomerId.Width = 150;
            // 
            // colSeatNumbers
            // 
            colSeatNumbers.DataPropertyName = "SeatNumbers";
            colSeatNumbers.HeaderText = "Seats";
            colSeatNumbers.MinimumWidth = 8;
            colSeatNumbers.Name = "colSeatNumbers";
            colSeatNumbers.ReadOnly = true;
            colSeatNumbers.Width = 150;
            // 
            // colBookingStatus
            // 
            colBookingStatus.DataPropertyName = "BookingStatus";
            colBookingStatus.HeaderText = "Status";
            colBookingStatus.MinimumWidth = 8;
            colBookingStatus.Name = "colBookingStatus";
            colBookingStatus.ReadOnly = true;
            colBookingStatus.Width = 150;
            // 
            // colIsPaid
            // 
            colIsPaid.DataPropertyName = "IsPaid";
            colIsPaid.HeaderText = "Paid";
            colIsPaid.MinimumWidth = 8;
            colIsPaid.Name = "colIsPaid";
            colIsPaid.ReadOnly = true;
            colIsPaid.Width = 150;
            // 
            // colTotalPrice
            // 
            colTotalPrice.DataPropertyName = "TotalPrice";
            colTotalPrice.HeaderText = "Total Price";
            colTotalPrice.MinimumWidth = 8;
            colTotalPrice.Name = "colTotalPrice";
            colTotalPrice.ReadOnly = true;
            colTotalPrice.Width = 150;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkSeaGreen;
            btnSave.Location = new Point(780, 157);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.AppWorkspace;
            btnCancel.Location = new Point(662, 158);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 23);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 13;
            label1.Text = "Trip ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 69);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 12;
            label2.Text = "Customer ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 116);
            label3.Name = "label3";
            label3.Size = new Size(124, 25);
            label3.TabIndex = 11;
            label3.Text = "Seat Numbers";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 166);
            label4.Name = "label4";
            label4.Size = new Size(120, 25);
            label4.TabIndex = 10;
            label4.Text = "Booking Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(498, 66);
            label5.Name = "label5";
            label5.Size = new Size(131, 25);
            label5.TabIndex = 9;
            label5.Text = "Booking Status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(498, 119);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 8;
            label6.Text = "Is Paid";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(498, 23);
            label7.Name = "label7";
            label7.Size = new Size(91, 25);
            label7.TabIndex = 0;
            label7.Text = "Total Price";

            // 
            // txtTripId
            // 
            txtTripId.Location = new Point(200, 20);
            txtTripId.Name = "txtTripId";
            txtTripId.Size = new Size(252, 31);
            txtTripId.TabIndex = 7;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(200, 66);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(252, 31);
            txtCustomerId.TabIndex = 6;
            // 
            // txtSeatNumbers
            // 
            txtSeatNumbers.Location = new Point(200, 113);
            txtSeatNumbers.Name = "txtSeatNumbers";
            txtSeatNumbers.Size = new Size(252, 31);
            txtSeatNumbers.TabIndex = 5;
            // 
            // dtpBookingDate
            // 
            dtpBookingDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpBookingDate.Format = DateTimePickerFormat.Custom;
            dtpBookingDate.Location = new Point(200, 161);
            dtpBookingDate.Name = "dtpBookingDate";
            dtpBookingDate.Size = new Size(252, 31);
            dtpBookingDate.TabIndex = 4;
            // 
            // chkBookingStatus
            // 
            chkBookingStatus.Location = new Point(669, 66);
            chkBookingStatus.Name = "chkBookingStatus";
            chkBookingStatus.Size = new Size(104, 24);
            chkBookingStatus.TabIndex = 3;
            chkBookingStatus.Text = "Active";
            // 
            // chkIsPaid
            // 
            chkIsPaid.Location = new Point(669, 120);
            chkIsPaid.Name = "chkIsPaid";
            chkIsPaid.Size = new Size(104, 24);
            chkIsPaid.TabIndex = 2;
            chkIsPaid.Text = "Paid";
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(661, 20);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.Size = new Size(231, 31);
            txtTotalPrice.TabIndex = 1;
            // 
            // FrmTickets
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1012, 561);
            Controls.Add(label7);
            Controls.Add(txtTotalPrice);
            Controls.Add(chkIsPaid);
            Controls.Add(chkBookingStatus);
            Controls.Add(dtpBookingDate);
            Controls.Add(txtSeatNumbers);
            Controls.Add(txtCustomerId);
            Controls.Add(txtTripId);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dgvData);
            Name = "FrmTickets";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tickets";
            Load += FrmTickets_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvData;
        private Button btnSave;
        private Button btnCancel;
        private Label label1, label2, label3, label4, label5, label6, label7;
        private TextBox txtTripId;
        private TextBox txtCustomerId;
        private TextBox txtSeatNumbers;
        private DateTimePicker dtpBookingDate;
        private CheckBox chkBookingStatus;
        private CheckBox chkIsPaid;
        private TextBox txtTotalPrice;

        private DataGridViewButtonColumn colEdit;
        private DataGridViewTextBoxColumn colTicketId;
        private DataGridViewTextBoxColumn colTripId;
        private DataGridViewTextBoxColumn colCustomerId;
        private DataGridViewTextBoxColumn colSeatNumbers;
        private DataGridViewCheckBoxColumn colBookingStatus;
        private DataGridViewCheckBoxColumn colIsPaid;
        private DataGridViewTextBoxColumn colTotalPrice;
    }
}