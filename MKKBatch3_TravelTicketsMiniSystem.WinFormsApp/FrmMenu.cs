namespace MKKBatch3_TravelTicketsMiniSystem.WinFormsApp
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCustomer frm = new FrmCustomer();
            frm.ShowDialog();
        }

        private void tripsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTrips frm = new FrmTrips();
            frm.ShowDialog();
        }

        private void ticketsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTickets frm = new FrmTickets();
            frm.ShowDialog();
        }

        private void tripReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Trip Report form will go here.");
        }

        private void ticketReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ticket Report form will go here.");
        }
    }
}
