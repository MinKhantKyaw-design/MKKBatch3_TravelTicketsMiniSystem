using System;
using System.Linq;
using MKKBatch3_TravelTicketsMiniSystem.Database.Models;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TicketsServices
    {
        public void Read()
        {
            using var db = new TravelTicketsDbContext();
            var tickets = db.Tickets.ToList();

            Console.WriteLine("=== Tickets ===");
            Console.WriteLine($"{"ID",-4} {"Trip",-6} {"Customer",-8} {"Seat",-6} {"Date",-20} {"Status",-10} {"Paid",-6} {"TotalPrice",-10}");

            foreach (var ticket in tickets)
            {
                Console.WriteLine($"{ticket.TicketId,-4} {ticket.TripId,-6} {ticket.CustomerId,-8} {ticket.SeatNumbers,-6} {ticket.BookingDate,-20:MM/dd/yyyy HH:mm:ss} {(ticket.BookingStatus ? "Active" : "Cancelled"),-10} {(ticket.IsPaid ? "Yes" : "No"),-6} {ticket.TotalPrice,-10:n0}");
            }
        }

        public void Create()
        {
            Console.Write("Enter Trip ID: ");
            int tripId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Customer ID: ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Seat Numbers: ");
            int seatNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Is the ticket paid? (y/n): ");
            string paidInput = Console.ReadLine();
            bool isPaid = paidInput?.ToLower() == "y";

            using var db = new TravelTicketsDbContext();
            var trip = db.Trips.FirstOrDefault(t => t.TripId == tripId && !t.DeleteFlag);

            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            if (trip.TotalSeats < seatNumber)
            {
                Console.WriteLine("Not enough available seats for this trip.");
                return;
            }

            decimal totalPrice = (decimal)(trip.Price * seatNumber);

            // Reduce available seats
            trip.TotalSeats -= seatNumber;

            var ticket = new Ticket
            {
                TripId = tripId,
                CustomerId = customerId,
                SeatNumbers = seatNumber,
                BookingDate = DateTime.Now,
                BookingStatus = true,
                IsPaid = isPaid,
                TotalPrice = totalPrice
            };

            db.Tickets.Add(ticket);
            int result = db.SaveChanges();

            Console.WriteLine(result > 0 ? $"Ticket created successfully. Total Price: {totalPrice:n0}" : "Ticket creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Ticket ID to update: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using var db = new TravelTicketsDbContext();
            var ticket = db.Tickets.FirstOrDefault(t => t.TicketId == ticketId && t.BookingStatus);

            if (ticket == null)
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                return;
            }

            var trip = db.Trips.FirstOrDefault(t => t.TripId == ticket.TripId);
            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Seat Numbers (Old: {ticket.SeatNumbers}): ");
            string seatInput = Console.ReadLine();
            int newSeatNumbers = string.IsNullOrWhiteSpace(seatInput) ? ticket.SeatNumbers : Convert.ToInt32(seatInput);

            Console.Write($"Update Paid Status (Old: {(ticket.IsPaid ? "Yes" : "No")}) [y/n]: ");
            string paidInput = Console.ReadLine();
            bool newPaid = string.IsNullOrWhiteSpace(paidInput) ? ticket.IsPaid : (paidInput.ToLower() == "y");

            // Adjust seats if changed
            int seatDifference = newSeatNumbers - ticket.SeatNumbers;
            if (seatDifference != 0)
            {
                if (trip.TotalSeats < seatDifference)
                {
                    Console.WriteLine("Not enough available seats to update.");
                    return;
                }
                trip.TotalSeats -= seatDifference;
            }

            // Recalculate price
            Console.Write("Do you want to use the calculated new price? [y/n]: ");
            string priceInput = Console.ReadLine();

            decimal newTotalPrice;
            if (string.IsNullOrWhiteSpace(priceInput) || priceInput.ToLower() == "y")
            {
                newTotalPrice = (decimal)(trip.Price * newSeatNumbers);
            }
            else
            {
                Console.Write($"Update Total Price (Old: {ticket.TotalPrice}): ");
                string newPrice = Console.ReadLine();
                newTotalPrice = (decimal)(string.IsNullOrWhiteSpace(newPrice)
                    ? ticket.TotalPrice
                    : decimal.TryParse(newPrice, out var parsedPrice)
                        ? parsedPrice
                        : ticket.TotalPrice);
            }

            ticket.SeatNumbers = newSeatNumbers;
            ticket.IsPaid = newPaid;
            ticket.TotalPrice = newTotalPrice;

            int result = db.SaveChanges();
            Console.WriteLine(result > 0 ? "Ticket updated successfully." : "Ticket update failed.");
        }

        public void Cancel()
        {
            Console.Write("Enter Ticket ID to cancel: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using var db = new TravelTicketsDbContext();
            var ticket = db.Tickets.FirstOrDefault(t => t.TicketId == ticketId && t.BookingStatus);

            if (ticket == null)
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                return;
            }

            var trip = db.Trips.FirstOrDefault(t => t.TripId == ticket.TripId);
            if (trip != null)
            {
                trip.TotalSeats += ticket.SeatNumbers;
            }

            ticket.BookingStatus = false;

            int result = db.SaveChanges();
            Console.WriteLine(result > 0 ? "Ticket cancelled successfully and seats restored." : "Ticket cancellation failed.");
        }
    }
}
