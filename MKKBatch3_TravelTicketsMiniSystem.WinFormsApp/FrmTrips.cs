using System;
using System.Linq;
using System.Windows.Forms;
using MKKBatch3_TravelTicketsMiniSystem.Database.Models;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    public partial class FrmTrips : Form
    {
        private readonly TravelTicketsDbContext db = new TravelTicketsDbContext();
        private int editId = 0;

        public FrmTrips()
        {
            InitializeComponent();
            dgvData.AutoGenerateColumns = false;
        }

        private void FrmTrips_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void BindData()
        {
            dgvData.DataSource = db.Trips
                .Where(x => x.DeleteFlag == false)
                .OrderByDescending(x => x.TripId)
                .ToList();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void ClearControls()
        {
            txtDeparture.Clear();
            txtDestination.Clear();
            txtPrice.Clear();
            txtTotalSeats.Clear();
            dtpTravelDate.Value = DateTime.Now;
            txtDeparture.Focus();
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
            string departure = txtDeparture.Text.Trim();
            string destination = txtDestination.Text.Trim();
            DateTime travelDate = dtpTravelDate.Value;
            decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
            int totalSeats = Convert.ToInt32(txtTotalSeats.Text.Trim());

            var trip = new Trip
            {
                Departure = departure,
                Destination = destination,
                TravelDate = travelDate,
                Price = price,
                TotalSeats = totalSeats,
                DeleteFlag = false
            };

            db.Trips.Add(trip);
            int result = db.SaveChanges();
            string message = result > 0 ? "Saving Successful." : "Saving Failed.";
            MessageBox.Show(message);
        }

        private void Edit()
        {
            string departure = txtDeparture.Text.Trim();
            string destination = txtDestination.Text.Trim();
            DateTime travelDate = dtpTravelDate.Value;
            decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
            int totalSeats = Convert.ToInt32(txtTotalSeats.Text.Trim());

            var item = db.Trips.FirstOrDefault(x => x.TripId == editId && x.DeleteFlag == false);

            if (item == null)
            {
                MessageBox.Show("No data found.");
                return;
            }

            item.Departure = departure;
            item.Destination = destination;
            item.TravelDate = travelDate;
            item.Price = price;
            item.TotalSeats = totalSeats;

            int result = db.SaveChanges();
            string message = result > 0 ? "Updating Successful." : "Updating Failed.";
            MessageBox.Show(message);

            editId = 0;
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (e.ColumnIndex == 0) // Edit
            {
                string value = dgvData.Rows[e.RowIndex].Cells["colTripId"].Value.ToString();
                int id = Convert.ToInt32(value);
                var item = db.Trips.FirstOrDefault(x => x.TripId == id && x.DeleteFlag == false);

                if (item is null)
                {
                    MessageBox.Show("No data found.");
                    BindData();
                    return;
                }

                txtDeparture.Text = item.Departure;
                txtDestination.Text = item.Destination;
                dtpTravelDate.Value = item.TravelDate ?? DateTime.Now;
                txtPrice.Text = item.Price.ToString();
                txtTotalSeats.Text = item.TotalSeats.ToString();
                editId = item.TripId;
            }
            else if (e.ColumnIndex == 1) // Delete
            {
                var confirm = MessageBox.Show("Are you sure want to delete?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No) return;

                // Delete Flag = true

                string value = dgvData.Rows[e.RowIndex].Cells["colTripId"].Value.ToString();
                int id = Convert.ToInt32(value);

                var item = db.Trips
                    .Where(x => x.DeleteFlag == false)
                    .FirstOrDefault(x => x.TripId == id);

                if (item is null)
                {
                    MessageBox.Show("No data found.");
                    BindData();
                    return;
                }

                item.DeleteFlag = true;

                int result = db.SaveChanges();
                string message = result > 0 ? "Deleting Successful." : "Deleting Failed.";
                MessageBox.Show(message);
                BindData();
            }

        }
    }
}
