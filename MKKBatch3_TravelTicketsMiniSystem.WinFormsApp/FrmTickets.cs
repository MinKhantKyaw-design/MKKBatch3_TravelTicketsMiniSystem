using MKKBatch3_TravelTicketsMiniSystem.Database.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    public partial class FrmTickets : Form
    {
        private readonly TravelTicketsDbContext db = new TravelTicketsDbContext();
        private int editId = 0;

        public FrmTickets()
        {
            InitializeComponent();
            dgvData.AutoGenerateColumns = false;
        }

        private void FrmTickets_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(label7,
        "New inserts will be Auto Generate Price.\nBlank for Auto Generate Price in Updating the record");
            BindData();
        }

        private void BindData()
        {
            dgvData.DataSource = db.Tickets
                .OrderByDescending(x => x.TicketId)
                .ToList();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void ClearControls()
        {
            txtTripId.Clear();
            txtCustomerId.Clear();
            txtSeatNumbers.Clear();
            txtTotalPrice.Clear();
            chkBookingStatus.Checked = false;
            chkIsPaid.Checked = false;
            dtpBookingDate.Value = DateTime.Now;
            txtTripId.Focus();
            editId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editId == 0)
            {
                Save();
            }
            else
            {
                Edit();
            }

            ClearControls();
            BindData();
        }

        private void Save()
        {
            using var db = new TravelTicketsDbContext();

            int tripId = Convert.ToInt32(txtTripId.Text.Trim());
            int customerId = Convert.ToInt32(txtCustomerId.Text.Trim());
            int seatNumber = Convert.ToInt32(txtSeatNumbers.Text.Trim());
            bool isPaid = chkIsPaid.Checked;

            // Find trip and validate
            var trip = db.Trips.FirstOrDefault(t => t.TripId == tripId && !t.DeleteFlag);
            if (trip == null)
            {
                MessageBox.Show("Trip not found.");
                return;
            }

            if (trip.TotalSeats < seatNumber)
            {
                MessageBox.Show("Not enough available seats for this trip.");
                return;
            }

            // Calculate total price
            decimal totalPrice = (decimal)(trip.Price * seatNumber);

            // Reduce available seats
            trip.TotalSeats -= seatNumber;

            var ticket = new Ticket
            {
                TripId = tripId,
                CustomerId = customerId,
                SeatNumbers = seatNumber,
                BookingDate = dtpBookingDate.Value,   // keep form’s chosen date
                BookingStatus = chkBookingStatus.Checked, // true = active, false = cancelled
                IsPaid = isPaid,
                TotalPrice = totalPrice
            };

            db.Tickets.Add(ticket);
            int result = db.SaveChanges();

            MessageBox.Show(result > 0
                ? $"Saving Successful. Auto Generated Total Price: {totalPrice:n0}"
                : "Saving Failed.");
        }


        private void Edit()
        {
            var ticket = db.Tickets.FirstOrDefault(x => x.TicketId == editId);

            if (ticket == null)
            {
                MessageBox.Show("No data found.");
                return;
            }

            var trip = db.Trips.FirstOrDefault(t => t.TripId == ticket.TripId);
            if (trip == null)
            {
                MessageBox.Show("Trip not found.");
                return;
            }

            // If BookingStatus is unchecked → cancel ticket and restore seats
            if (!chkBookingStatus.Checked)
            {
                trip.TotalSeats += ticket.SeatNumbers;
                ticket.BookingStatus = false;

                int cancelResult = db.SaveChanges();
                MessageBox.Show(cancelResult > 0
                    ? "Ticket cancelled successfully and seats restored."
                    : "Ticket cancellation failed.");
                editId = 0;
                return;
            }

            // Otherwise, proceed with normal update
            int newSeatNumbers = Convert.ToInt32(txtSeatNumbers.Text.Trim());
            bool newPaid = chkIsPaid.Checked;

            // Adjust seats if changed
            int seatDifference = newSeatNumbers - ticket.SeatNumbers;
            if (seatDifference != 0)
            {
                if (trip.TotalSeats < seatDifference)
                {
                    MessageBox.Show("Not enough available seats to update.");
                    return;
                }
                trip.TotalSeats -= seatDifference;
            }

            // Decide price: use calculated or user input
            decimal newTotalPrice;
            if (string.IsNullOrWhiteSpace(txtTotalPrice.Text))
            {
                newTotalPrice = (decimal)(trip.Price * newSeatNumbers);
            }
            else if (!decimal.TryParse(txtTotalPrice.Text.Trim(), out newTotalPrice))
            {
                MessageBox.Show("Invalid price entered.");
                return;
            }

            // Update ticket fields
            ticket.TripId = Convert.ToInt32(txtTripId.Text.Trim());
            ticket.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
            ticket.SeatNumbers = newSeatNumbers;
            ticket.BookingDate = dtpBookingDate.Value;
            ticket.BookingStatus = true; // stays active
            ticket.IsPaid = newPaid;
            ticket.TotalPrice = newTotalPrice;

            int result = db.SaveChanges();
            MessageBox.Show(result > 0 ? "Updating Successful." : "Updating Failed.");
            editId = 0;
        }


        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == 0) // Edit
            {
                string value = dgvData.Rows[e.RowIndex].Cells["colTicketId"].Value.ToString();
                int id = Convert.ToInt32(value);
                var item = db.Tickets.FirstOrDefault(x => x.TicketId == id);

                if (item is null)
                {
                    MessageBox.Show("No data found.");
                    BindData();
                    return;
                }

                txtTripId.Text = item.TripId.ToString();
                txtCustomerId.Text = item.CustomerId.ToString();
                txtSeatNumbers.Text = item.SeatNumbers.ToString();
                dtpBookingDate.Value = item.BookingDate;
                chkBookingStatus.Checked = item.BookingStatus;
                chkIsPaid.Checked = item.IsPaid;
                txtTotalPrice.Text = item.TotalPrice.ToString();
                editId = item.TicketId;
            }
        }
    }
}
