using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Dapper;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TripsServices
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
            string query = @"SELECT TripId, Departure, Destination, TravelDate, Price, TotalSeats 
                             FROM Trips WHERE DeleteFlag = 0";

            IEnumerable<Trip> trips = sqlConnection.Query<Trip>(query);

            Console.WriteLine("=== Trips ===");
            Console.WriteLine($"{"ID",-4} {"Departure",-12} {"Destination",-12} {"Date",-20} {"Price",-10} {"Seats",-5}");

            foreach (var trip in trips)
            {
                Console.WriteLine($"{trip.TripId,-4} {trip.Departure,-12} {trip.Destination,-12} {trip.TravelDate,-20:MM/dd/yyyy hh:mm tt} {trip.Price,-10:n0} {trip.TotalSeats,-5}");
            }
        }

        public void Create()
        {
            Console.Write("Enter Departure: ");
            string departure = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Travel Date (yyyy-MM-dd HH:mm:ss): ");
            string travelDateInput = Console.ReadLine();
            DateTime travelDate = DateTime.Parse(travelDateInput);

            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Total Seats: ");
            int totalSeats = Convert.ToInt32(Console.ReadLine());

            string insertQuery = @"INSERT INTO Trips (Departure, Destination, TravelDate, Price, TotalSeats, DeleteFlag)
                                   VALUES (@Departure, @Destination, @TravelDate, @Price, @TotalSeats, 0);";

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            int result = sqlConnection.Execute(insertQuery, new
            {
                Departure = departure,
                Destination = destination,
                TravelDate = travelDate,
                Price = price,
                TotalSeats = totalSeats
            });

            Console.WriteLine(result > 0 ? "Trip created successfully." : "Trip creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Trip ID to update: ");
            int tripId = Convert.ToInt32(Console.ReadLine());

            string selectQuery = @"SELECT Departure, Destination, TravelDate, Price, TotalSeats 
                                   FROM Trips WHERE TripId = @TripId";

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            var trip = sqlConnection.QueryFirstOrDefault<Trip>(selectQuery, new { TripId = tripId });

            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Departure (Old: '{trip.Departure}'): ");
            string departure = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(departure)) departure = trip.Departure;

            Console.Write($"Update Destination (Old: '{trip.Destination}'): ");
            string destination = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(destination)) destination = trip.Destination;

            Console.Write($"Update Travel Date (yyyy-MM-dd HH:mm:ss) (Old: '{trip.TravelDate:yyyy-MM-dd HH:mm:ss}'): ");
            string travelDateInput = Console.ReadLine();
            DateTime travelDate = string.IsNullOrWhiteSpace(travelDateInput) ? trip.TravelDate : DateTime.Parse(travelDateInput);

            Console.Write($"Update Price (Old: '{trip.Price:n0}'): ");
            string priceInput = Console.ReadLine();
            decimal price = string.IsNullOrWhiteSpace(priceInput) ? trip.Price : Convert.ToDecimal(priceInput);

            Console.Write($"Update Total Seats (Old: '{trip.TotalSeats}'): ");
            string seatsInput = Console.ReadLine();
            int totalSeats = string.IsNullOrWhiteSpace(seatsInput) ? trip.TotalSeats : Convert.ToInt32(seatsInput);

            string updateQuery = @"UPDATE Trips
                                   SET Departure = @Departure,
                                       Destination = @Destination,
                                       TravelDate = @TravelDate,
                                       Price = @Price,
                                       TotalSeats = @TotalSeats
                                   WHERE TripId = @TripId";

            int result = sqlConnection.Execute(updateQuery, new
            {
                Departure = departure,
                Destination = destination,
                TravelDate = travelDate,
                Price = price,
                TotalSeats = totalSeats,
                TripId = tripId
            });

            Console.WriteLine(result > 0 ? "Trip updated successfully." : "Trip update failed.");
        }

        public void Delete()
        {
            Console.Write("Enter Trip ID to delete: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int tripId))
            {
                Console.WriteLine("Invalid Trip ID.");
                return;
            }

            string deleteQuery = @"UPDATE Trips SET DeleteFlag = 1 WHERE TripId = @TripId";

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            int result = sqlConnection.Execute(deleteQuery, new { TripId = tripId });

            Console.WriteLine(result > 0 ? "Trip deleted successfully." : "Trip delete failed.");
        }
    }

    // Dapper POCO mapping
    public class Trip
    {
        public int TripId { get; set; }
        public string Departure { get; set; }
        public string Destination { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal Price { get; set; }
        public int TotalSeats { get; set; }
    }
}
