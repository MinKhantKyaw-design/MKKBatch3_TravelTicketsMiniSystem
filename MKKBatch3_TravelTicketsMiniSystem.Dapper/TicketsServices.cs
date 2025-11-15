using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TicketsServices
    {
        private readonly SqlConnectionStringBuilder sqlConnectionBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "TravelTicketsDB",
            UserID = "sa",
            Password = "P@ssw0rd",
            TrustServerCertificate = true
        };

        public void Read()
        {
            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            string query = @"SELECT TicketId, TripId, CustomerId, SeatNumbers, BookingDate, BookingStatus, IsPaid, TotalPrice 
                             FROM Tickets";

            IEnumerable<Ticket> tickets = sqlConnection.Query<Ticket>(query);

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

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);

            // Step 1: Get trip price
            string tripQuery = @"SELECT Price FROM Trips WHERE TripId = @TripId AND DeleteFlag = 0";
            decimal? tripPrice = sqlConnection.QueryFirstOrDefault<decimal?>(tripQuery, new { TripId = tripId });

            if (tripPrice == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            decimal totalPrice = tripPrice.Value * seatNumber;

            // Step 2: Reduce available seats
            string updateSeatsQuery = @"UPDATE Trips 
                                        SET TotalSeats = TotalSeats - @SeatNumbers 
                                        WHERE TripId = @TripId AND TotalSeats >= @SeatNumbers";
            int seatResult = sqlConnection.Execute(updateSeatsQuery, new { TripId = tripId, SeatNumbers = seatNumber });

            if (seatResult == 0)
            {
                Console.WriteLine("Not enough available seats for this trip.");
                return;
            }

            // Step 3: Insert ticket
            string insertQuery = @"INSERT INTO Tickets (TripId, CustomerId, SeatNumbers, BookingDate, BookingStatus, IsPaid, TotalPrice)
                                   VALUES (@TripId, @CustomerId, @SeatNumbers, GETDATE(), 1, @IsPaid, @TotalPrice);";

            int result = sqlConnection.Execute(insertQuery, new
            {
                TripId = tripId,
                CustomerId = customerId,
                SeatNumbers = seatNumber,
                IsPaid = isPaid,
                TotalPrice = totalPrice
            });

            Console.WriteLine(result > 0 ? $"Ticket created successfully. Total Price: {totalPrice:n0}" : "Ticket creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Ticket ID to update: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);

            // Step 1: Get current ticket info
            string selectQuery = @"SELECT TripId, SeatNumbers, IsPaid, TotalPrice 
                           FROM Tickets 
                           WHERE TicketId = @TicketId AND BookingStatus = 1";

            var ticket = sqlConnection.QueryFirstOrDefault<(int TripId, int SeatNumbers, bool IsPaid, decimal? TotalPrice)>(
                selectQuery, new { TicketId = ticketId });

            if (ticket.Equals(default((int, int, bool, decimal?))))
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                return;
            }

            int tripId = ticket.TripId;
            int oldSeatNumbers = ticket.SeatNumbers;
            bool oldPaid = ticket.IsPaid;
            decimal oldTotalPrice = ticket.TotalPrice ?? 0m;

            // Step 2: Get trip price
            string tripQuery = @"SELECT Price FROM Trips WHERE TripId = @TripId";
            decimal tripPrice = sqlConnection.QueryFirstOrDefault<decimal>(tripQuery, new { TripId = tripId });

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Seat Numbers (Old: {oldSeatNumbers}): ");
            string seatInput = Console.ReadLine();
            int newSeatNumbers = string.IsNullOrWhiteSpace(seatInput) ? oldSeatNumbers : Convert.ToInt32(seatInput);

            Console.Write($"Update Paid Status (Old: {(oldPaid ? "Yes" : "No")}) [y/n]: ");
            string paidInput = Console.ReadLine();
            bool newPaid = string.IsNullOrWhiteSpace(paidInput) ? oldPaid : (paidInput.ToLower() == "y");

            // Step 3: Adjust Trip TotalSeats if seat count changed
            int seatDifference = newSeatNumbers - oldSeatNumbers;
            if (seatDifference != 0)
            {
                string adjustSeatsQuery = @"UPDATE Trips SET TotalSeats = TotalSeats - @Diff 
                                    WHERE TripId = @TripId AND TotalSeats >= @Diff";

                int adjustResult = sqlConnection.Execute(adjustSeatsQuery, new { TripId = tripId, Diff = seatDifference });

                if (adjustResult == 0)
                {
                    Console.WriteLine("Not enough available seats to update.");
                    return;
                }
            }

            // Step 4: Calculate new TotalPrice
            Console.Write("Do you want to use the calculated new price? [y/n]: ");
            string priceInput = Console.ReadLine();

            decimal newTotalPrice;
            if (string.IsNullOrWhiteSpace(priceInput) || priceInput.ToLower() == "y")
            {
                newTotalPrice = tripPrice * newSeatNumbers;
            }
            else
            {
                Console.Write($"Update Total Price (Old: {oldTotalPrice}): ");
                string newPrice = Console.ReadLine();

                newTotalPrice = string.IsNullOrWhiteSpace(newPrice)
                    ? oldTotalPrice
                    : decimal.TryParse(newPrice, out var parsedPrice)
                        ? parsedPrice
                        : oldTotalPrice;
            }

            // Step 5: Update ticket
            string updateQuery = @"UPDATE Tickets
                           SET SeatNumbers = @SeatNumbers,
                               IsPaid = @IsPaid,
                               TotalPrice = @TotalPrice
                           WHERE TicketId = @TicketId";

            int result = sqlConnection.Execute(updateQuery, new
            {
                SeatNumbers = newSeatNumbers,
                IsPaid = newPaid,
                TotalPrice = newTotalPrice,
                TicketId = ticketId
            });

            Console.WriteLine(result > 0 ? "Ticket updated successfully." : "Ticket update failed.");
        }

        public void Cancel()
        {
            Console.Write("Enter Ticket ID to cancel: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);

            // Step 1: Get TripId and SeatNumbers
            string selectQuery = @"SELECT TripId, SeatNumbers 
                                   FROM Tickets 
                                   WHERE TicketId = @TicketId AND BookingStatus = 1";

            var ticketInfo = sqlConnection.QueryFirstOrDefault<(int TripId, int SeatNumbers)>(selectQuery, new { TicketId = ticketId });

            if (ticketInfo == default)
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                return;
            }

            // Step 2: Cancel ticket
            string cancelQuery = @"UPDATE Tickets SET BookingStatus = 0 WHERE TicketId = @TicketId";
            int cancelResult = sqlConnection.Execute(cancelQuery, new { TicketId = ticketId });

            // Step 3: Restore seats
            string restoreSeatsQuery = @"UPDATE Trips SET TotalSeats = TotalSeats + @SeatNumbers WHERE TripId = @TripId";
            sqlConnection.Execute(restoreSeatsQuery, new { TripId = ticketInfo.TripId, SeatNumbers = ticketInfo.SeatNumbers });

            Console.WriteLine(cancelResult > 0 ? "Ticket cancelled successfully and seats restored." : "Ticket cancellation failed.");
        }
    }

    // Dapper POCO mapping
    public class Ticket
    {
        public int TicketId { get; set; }
        public int TripId { get; set; }
        public int CustomerId { get; set; }
        public int SeatNumbers { get; set; }
        public DateTime BookingDate { get; set; }
        public bool BookingStatus { get; set; }
        public bool IsPaid { get; set; }
        public decimal TotalPrice { get; set; }
    }
}