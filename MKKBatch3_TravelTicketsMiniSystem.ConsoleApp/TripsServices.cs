using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TripsServices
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
            baseQuery = @"SELECT TripId, Departure, Destination, TravelDate, Price, TotalSeats 
                  FROM Trips WHERE DeleteFlag = 0";

            sqlConnection.Open();
            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            sqlConnection.Close();

            // Print header
            Console.WriteLine("=== Trips ===");
            Console.WriteLine($"{"ID",-4} {"Departure",-12} {"Destination",-12} {"Date",-20} {"Price",-10} {"Seats",-5}");

            foreach (DataRow row in dt.Rows)
            {
                int tripId = Convert.ToInt32(row["TripId"]);
                string departure = row["Departure"].ToString();
                string destination = row["Destination"].ToString();
                DateTime travelDate = Convert.ToDateTime(row["TravelDate"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                int seats = Convert.ToInt32(row["TotalSeats"]);

                Console.WriteLine($"{tripId,-4} {departure,-12} {destination,-12} {travelDate,-20:MM/dd/yyyy hh:mm tt} {price,-10:n0} {seats,-5}");
            }
        }

        public void Create()
        {
            Console.Write("Enter Departure: ");
            string departure = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Travel Date (yyyy-MM-dd 00:00:00): ");
            string travelDateInput = Console.ReadLine();
            DateTime travelDate = DateTime.Parse(travelDateInput);

            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Total Seats: ");
            int totalSeats = Convert.ToInt32(Console.ReadLine());

            baseQuery = @"INSERT INTO Trips (Departure, Destination, TravelDate, Price, TotalSeats, DeleteFlag)
                  VALUES (@Departure, @Destination, @TravelDate, @Price, @TotalSeats, 0);";

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@Departure", departure);
            cmd.Parameters.AddWithValue("@Destination", destination);
            cmd.Parameters.AddWithValue("@TravelDate", travelDate);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@TotalSeats", totalSeats);

            int result = cmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? "Trip created successfully." : "Trip creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Trip ID to update: ");
            int tripId = Convert.ToInt32(Console.ReadLine());

            string selectQuery = @"SELECT Departure, Destination, TravelDate, Price, TotalSeats FROM Trips WHERE TripId = @TripId";
            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            SqlCommand selectCmd = new SqlCommand(selectQuery, sqlConnection);
            selectCmd.Parameters.AddWithValue("@TripId", tripId);
            SqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Trip not found.");
                sqlConnection.Close();
                return;
            }

            string oldDeparture = reader["Departure"].ToString();
            string oldDestination = reader["Destination"].ToString();
            DateTime oldTravelDate = Convert.ToDateTime(reader["TravelDate"]);
            decimal oldPrice = Convert.ToDecimal(reader["Price"]);
            int oldTotalSeats = Convert.ToInt32(reader["TotalSeats"]);
            reader.Close();

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Departure (Old: '{oldDeparture}'): ");
            string departure = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(departure)) departure = oldDeparture;

            Console.Write($"Update Destination (Old: '{oldDestination}'): ");
            string destination = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(destination)) destination = oldDestination;

            Console.Write($"Update Travel Date (yyyy-MM-dd HH:mm:ss) (Old: '{oldTravelDate:yyyy-MM-dd HH:mm:ss}'): ");
            string travelDateInput = Console.ReadLine();
            DateTime travelDate = string.IsNullOrWhiteSpace(travelDateInput) ? oldTravelDate : DateTime.Parse(travelDateInput);

            Console.Write($"Update Price (Old: '{oldPrice:n0}'): ");
            string priceInput = Console.ReadLine();
            decimal price = string.IsNullOrWhiteSpace(priceInput) ? oldPrice : Convert.ToDecimal(priceInput);

            Console.Write($"Update Total Seats (Old: '{oldTotalSeats}'): ");
            string seatsInput = Console.ReadLine();
            int totalSeats = string.IsNullOrWhiteSpace(seatsInput) ? oldTotalSeats : Convert.ToInt32(seatsInput);

            string updateQuery = @"UPDATE Trips
                           SET Departure = @Departure,
                               Destination = @Destination,
                               TravelDate = @TravelDate,
                               Price = @Price,
                               TotalSeats = @TotalSeats
                           WHERE TripId = @TripId";

            SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection);
            updateCmd.Parameters.AddWithValue("@Departure", departure);
            updateCmd.Parameters.AddWithValue("@Destination", destination);
            updateCmd.Parameters.AddWithValue("@TravelDate", travelDate);
            updateCmd.Parameters.AddWithValue("@Price", price);
            updateCmd.Parameters.AddWithValue("@TotalSeats", totalSeats);
            updateCmd.Parameters.AddWithValue("@TripId", tripId);

            int result = updateCmd.ExecuteNonQuery();
            sqlConnection.Close();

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

            // Soft delete by setting DeleteFlag = 1
            string deleteQuery = @"UPDATE Trips SET DeleteFlag = 1 WHERE TripId = @TripId";

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            SqlCommand cmd = new SqlCommand(deleteQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@TripId", tripId);

            int result = cmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? "Trip deleted successfully." : "Trip delete failed.");
        }
    }
}