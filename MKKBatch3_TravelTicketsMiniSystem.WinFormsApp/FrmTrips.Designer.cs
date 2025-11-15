using System.Windows.Forms;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    partial class FrmTrips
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
            colDelete = new DataGridViewButtonColumn();
            colTripId = new DataGridViewTextBoxColumn();
            colDeparture = new DataGridViewTextBoxColumn();
            colDestination = new DataGridViewTextBoxColumn();
            colTravelDate = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colTotalSeats = new DataGridViewTextBoxColumn();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDeparture = new TextBox();
            txtDestination = new TextBox();
            dtpTravelDate = new DateTimePicker();
            txtPrice = new TextBox();
            txtTotalSeats = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] { colEdit, colDelete, colTripId, colDeparture, colDestination, colTravelDate, colPrice, colTotalSeats });
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(0, 253);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(867, 250);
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
            // colDelete
            // 
            colDelete.HeaderText = "Delete";
            colDelete.MinimumWidth = 8;
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Text = "Delete";
            colDelete.UseColumnTextForButtonValue = true;
            // 
            // colTripId
            // 
            colTripId.DataPropertyName = "TripId";
            colTripId.HeaderText = "Trip Id";
            colTripId.MinimumWidth = 8;
            colTripId.Name = "colTripId";
            colTripId.ReadOnly = true;
            colTripId.Visible = false;
            colTripId.Width = 150;
            // 
            // colDeparture
            // 
            colDeparture.DataPropertyName = "Departure";
            colDeparture.HeaderText = "Departure";
            colDeparture.MinimumWidth = 8;
            colDeparture.Name = "colDeparture";
            colDeparture.ReadOnly = true;
            colDeparture.Width = 150;
            // 
            // colDestination
            // 
            colDestination.DataPropertyName = "Destination";
            colDestination.HeaderText = "Destination";
            colDestination.MinimumWidth = 8;
            colDestination.Name = "colDestination";
            colDestination.ReadOnly = true;
            colDestination.Width = 150;
            // 
            // colTravelDate
            // 
            colTravelDate.DataPropertyName = "TravelDate";
            colTravelDate.HeaderText = "Travel Date";
            colTravelDate.MinimumWidth = 8;
            colTravelDate.Name = "colTravelDate";
            colTravelDate.ReadOnly = true;
            colTravelDate.Width = 200;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 120;
            // 
            // colTotalSeats
            // 
            colTotalSeats.DataPropertyName = "TotalSeats";
            colTotalSeats.HeaderText = "Total Seats";
            colTotalSeats.MinimumWidth = 8;
            colTotalSeats.Name = "colTotalSeats";
            colTotalSeats.ReadOnly = true;
            colTotalSeats.Width = 120;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkSeaGreen;
            btnSave.Location = new Point(486, 201);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.AppWorkspace;
            btnCancel.Location = new Point(348, 201);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(210, 17);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 11;
            label1.Text = "Departure";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(199, 55);
            label2.Name = "label2";
            label2.Size = new Size(102, 25);
            label2.TabIndex = 10;
            label2.Text = "Destination";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 95);
            label3.Name = "label3";
            label3.Size = new Size(98, 25);
            label3.TabIndex = 9;
            label3.Text = "Travel Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(252, 130);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 8;
            label4.Text = "Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(205, 167);
            label5.Name = "label5";
            label5.Size = new Size(96, 25);
            label5.TabIndex = 7;
            label5.Text = "Total Seats";
            // 
            // txtDeparture
            // 
            txtDeparture.Location = new Point(348, 14);
            txtDeparture.Name = "txtDeparture";
            txtDeparture.Size = new Size(250, 31);
            txtDeparture.TabIndex = 6;
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(348, 52);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(250, 31);
            txtDestination.TabIndex = 5;
            // 
            // dtpTravelDate
            // 
            dtpTravelDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpTravelDate.Format = DateTimePickerFormat.Custom;
            dtpTravelDate.Location = new Point(348, 90);
            dtpTravelDate.Name = "dtpTravelDate";
            dtpTravelDate.Size = new Size(250, 31);
            dtpTravelDate.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(348, 127);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(250, 31);
            txtPrice.TabIndex = 3;
            // 
            // txtTotalSeats
            // 
            txtTotalSeats.Location = new Point(348, 164);
            txtTotalSeats.Name = "txtTotalSeats";
            txtTotalSeats.Size = new Size(250, 31);
            txtTotalSeats.TabIndex = 2;
            // 
            // FrmTrips
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 503);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtTotalSeats);
            Controls.Add(txtPrice);
            Controls.Add(dtpTravelDate);
            Controls.Add(txtDestination);
            Controls.Add(txtDeparture);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvData);
            Name = "FrmTrips";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trips";
            Load += FrmTrips_Load;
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
        private Label label4;
        private Label label5;
        private TextBox txtDeparture;
        private TextBox txtDestination;
        private DateTimePicker dtpTravelDate;
        private TextBox txtPrice;
        private TextBox txtTotalSeats;

        private DataGridViewButtonColumn colEdit;
        private DataGridViewButtonColumn colDelete;
        private DataGridViewTextBoxColumn colTripId;
        private DataGridViewTextBoxColumn colDeparture;
        private DataGridViewTextBoxColumn colDestination;
        private DataGridViewTextBoxColumn colTravelDate;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colTotalSeats;
    }
}
