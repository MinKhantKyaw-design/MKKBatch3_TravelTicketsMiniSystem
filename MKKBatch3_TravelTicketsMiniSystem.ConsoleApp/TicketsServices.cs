using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TicketsServices
    {
        SqlConnectionStringBuilder sqlConnectionBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "TravelTicketsDB",
            UserID = "sa",
            Password = "P@ssw0rd",
            TrustServerCertificate = true
        };

        public string baseQuery;

        public void Read()
        {
            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            baseQuery = @"SELECT TicketId, TripId, CustomerId, SeatNumbers, BookingDate, BookingStatus, IsPaid, TotalPrice 
                          FROM Tickets";

            sqlConnection.Open();
            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            sqlConnection.Close();

            Console.WriteLine("=== Tickets ===");
            Console.WriteLine($"{"ID",-4} {"Trip",-6} {"Customer",-8} {"Seat",-6} {"Date",-20} {"Status",-10} {"Paid",-6} {"TotalPrice",-10}");

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["TicketId"]);
                int tripId = Convert.ToInt32(row["TripId"]);
                int customerId = Convert.ToInt32(row["CustomerId"]);
                int seat = Convert.ToInt32(row["SeatNumbers"]);
                DateTime bookingDate = Convert.ToDateTime(row["BookingDate"]);
                bool status = Convert.ToBoolean(row["BookingStatus"]);
                bool paid = Convert.ToBoolean(row["IsPaid"]);
                decimal totalPrice = row.Field<decimal?>("TotalPrice") ?? 0m;

                Console.WriteLine($"{id,-4} {tripId,-6} {customerId,-8} {seat,-6} {bookingDate,-20:MM/dd/yyyy HH:mm:ss} {(status ? "Active" : "Cancelled"),-10} {(paid ? "Yes" : "No"),-6} {totalPrice,-10:n0}");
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

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            // Step 1: Get trip price
            string tripQuery = @"SELECT Price FROM Trips WHERE TripId = @TripId AND DeleteFlag = 0";
            SqlCommand tripCmd = new SqlCommand(tripQuery, sqlConnection);
            tripCmd.Parameters.AddWithValue("@TripId", tripId);
            object tripPriceObj = tripCmd.ExecuteScalar();

            if (tripPriceObj == null)
            {
                Console.WriteLine("Trip not found.");
                sqlConnection.Close();
                return;
            }

            decimal tripPrice = Convert.ToDecimal(tripPriceObj);
            decimal totalPrice = tripPrice * seatNumber;

            // Step 2: Reduce available seats
            string updateSeatsQuery = @"UPDATE Trips 
                                        SET TotalSeats = TotalSeats - @SeatNumbers 
                                        WHERE TripId = @TripId AND TotalSeats >= @SeatNumbers";
            SqlCommand updateSeatsCmd = new SqlCommand(updateSeatsQuery, sqlConnection);
            updateSeatsCmd.Parameters.AddWithValue("@TripId", tripId);
            updateSeatsCmd.Parameters.AddWithValue("@SeatNumbers", seatNumber);
            int seatResult = updateSeatsCmd.ExecuteNonQuery();

            if (seatResult == 0)
            {
                Console.WriteLine("Not enough available seats for this trip.");
                sqlConnection.Close();
                return;
            }

            // Step 3: Insert ticket with TotalPrice
            baseQuery = @"INSERT INTO Tickets (TripId, CustomerId, SeatNumbers, BookingDate, BookingStatus, IsPaid, TotalPrice)
                          VALUES (@TripId, @CustomerId, @SeatNumbers, GETDATE(), 1, @IsPaid, @TotalPrice);";

            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@TripId", tripId);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            cmd.Parameters.AddWithValue("@SeatNumbers", seatNumber);
            cmd.Parameters.AddWithValue("@IsPaid", isPaid);
            cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

            int result = cmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? $"Ticket created successfully. Total Price: {totalPrice:n0}" : "Ticket creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Ticket ID to update: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            // Step 1: Get current ticket info
            string selectQuery = @"SELECT TripId, SeatNumbers, IsPaid, TotalPrice 
                       FROM Tickets 
                       WHERE TicketId = @TicketId AND BookingStatus = 1";

            SqlCommand selectCmd = new SqlCommand(selectQuery, sqlConnection);
            selectCmd.Parameters.AddWithValue("@TicketId", ticketId);
            SqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                sqlConnection.Close();
                return;
            }

            int tripId = Convert.ToInt32(reader["TripId"]);
            int oldSeatNumbers = Convert.ToInt32(reader["SeatNumbers"]);
            bool oldPaid = Convert.ToBoolean(reader["IsPaid"]);
            decimal oldTotalPrice = reader.IsDBNull(reader.GetOrdinal("TotalPrice"))
                                    ? 0m
                                    : reader.GetDecimal(reader.GetOrdinal("TotalPrice"));
            reader.Close();

            // Step 2: Get trip price
            string tripQuery = @"SELECT Price FROM Trips WHERE TripId = @TripId";
            SqlCommand tripCmd = new SqlCommand(tripQuery, sqlConnection);
            tripCmd.Parameters.AddWithValue("@TripId", tripId);
            decimal tripPrice = Convert.ToDecimal(tripCmd.ExecuteScalar());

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
                SqlCommand adjustCmd = new SqlCommand(adjustSeatsQuery, sqlConnection);
                adjustCmd.Parameters.AddWithValue("@TripId", tripId);
                adjustCmd.Parameters.AddWithValue("@Diff", seatDifference);
                int adjustResult = adjustCmd.ExecuteNonQuery();

                if (adjustResult == 0)
                {
                    Console.WriteLine("Not enough available seats to update.");
                    sqlConnection.Close();
                    return;
                }
            }

            // Step 4: Calculate new TotalPrice
            Console.Write("Do you want to use the calculated new price? [y/n]: ");
            string priceInput = Console.ReadLine();

            decimal newTotalPrice;
            if (string.IsNullOrWhiteSpace(priceInput) || priceInput.ToLower() == "y")
            {
                // User accepts recalculation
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

            SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection);
            updateCmd.Parameters.AddWithValue("@SeatNumbers", newSeatNumbers);
            updateCmd.Parameters.AddWithValue("@IsPaid", newPaid);
            updateCmd.Parameters.AddWithValue("@TotalPrice", newTotalPrice);
            updateCmd.Parameters.AddWithValue("@TicketId", ticketId);

            int result = updateCmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? "Ticket updated successfully." : "Ticket update failed.");
        }

        public void Cancel()
        {
            Console.Write("Enter Ticket ID to cancel: ");
            int ticketId = Convert.ToInt32(Console.ReadLine());

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            // Step 1: Get TripId and SeatNumbers for the ticket
            string selectQuery = @"SELECT TripId, SeatNumbers 
                           FROM Tickets 
                           WHERE TicketId = @TicketId AND BookingStatus = 1";

            SqlCommand selectCmd = new SqlCommand(selectQuery, sqlConnection);
            selectCmd.Parameters.AddWithValue("@TicketId", ticketId);
            SqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Ticket not found or already cancelled.");
                sqlConnection.Close();
                return;
            }

            int tripId = Convert.ToInt32(reader["TripId"]);
            int seatNumbers = Convert.ToInt32(reader["SeatNumbers"]);
            reader.Close();

            // Step 2: Cancel ticket
            string cancelQuery = @"UPDATE Tickets SET BookingStatus = 0 WHERE TicketId = @TicketId";
            SqlCommand cancelCmd = new SqlCommand(cancelQuery, sqlConnection);
            cancelCmd.Parameters.AddWithValue("@TicketId", ticketId);
            int cancelResult = cancelCmd.ExecuteNonQuery();

            // Step 3: Restore seats to Trips (add back the same SeatNumbers)
            string restoreSeatsQuery = @"UPDATE Trips SET TotalSeats = TotalSeats + @SeatNumbers WHERE TripId = @TripId";
            SqlCommand restoreCmd = new SqlCommand(restoreSeatsQuery, sqlConnection);
            restoreCmd.Parameters.AddWithValue("@TripId", tripId);
            restoreCmd.Parameters.AddWithValue("@SeatNumbers", seatNumbers);
            restoreCmd.ExecuteNonQuery();

            sqlConnection.Close();

            Console.WriteLine(cancelResult > 0 ? "Ticket cancelled successfully and seats restored." : "Ticket cancellation failed.");
        }
    }
}
