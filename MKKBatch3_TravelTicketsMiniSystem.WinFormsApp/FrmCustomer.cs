using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MKKBatch3_TravelTicketsMiniSystem.Database.Models;

namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    public partial class FrmCustomer : Form
    {
        private readonly TravelTicketsDbContext db = new TravelTicketsDbContext();
        private int editId = 0;

        public FrmCustomer()
        {
            InitializeComponent();
            dgvData.AutoGenerateColumns = false;
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void BindData()
        {
            dgvData.DataSource = db.Customers
                .OrderByDescending(x => x.CustomerId)
                .ToList();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void ClearControls()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhoneNumber.Clear();
            txtFullName.Focus();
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
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            var customer = new Customer
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = phone
            };

            db.Customers.Add(customer);
            int result = db.SaveChanges();
            string message = result > 0 ? "Saving Successful." : "Saving Failed.";
            MessageBox.Show(message);
        }

        private void Edit()
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            var item = db.Customers.FirstOrDefault(x => x.CustomerId == editId);

            if (item == null)
            {
                MessageBox.Show("No data found.");
                return;
            }

            item.FullName = fullName;
            item.Email = email;
            item.PhoneNumber = phone;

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
                string value = dgvData.Rows[e.RowIndex].Cells["colCustomerId"].Value.ToString();
                int id = Convert.ToInt32(value);
                var item = db.Customers.FirstOrDefault(x => x.CustomerId == id);

                if (item is null)
                {
                    MessageBox.Show("No data found.");
                    BindData();
                    return;
                }

                txtFullName.Text = item.FullName;
                txtEmail.Text = item.Email;
                txtPhoneNumber.Text = item.PhoneNumber;
                editId = item.CustomerId;
            }
        }
    }
}
