using System;
using System.Linq;
using MKKBatch3_TravelTicketsMiniSystem.Database.Models;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class TripsServices
    {
        public void Read()
        {
            using var db = new TravelTicketsDbContext();
            var trips = db.Trips.Where(t => !t.DeleteFlag).ToList();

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
            DateTime travelDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Total Seats: ");
            int totalSeats = Convert.ToInt32(Console.ReadLine());

            var trip = new Trip
            {
                Departure = departure,
                Destination = destination,
                TravelDate = travelDate,
                Price = price,
                TotalSeats = totalSeats,
                DeleteFlag = false
            };

            using var db = new TravelTicketsDbContext();
            db.Trips.Add(trip);
            int result = db.SaveChanges();

            Console.WriteLine(result > 0 ? "Trip created successfully." : "Trip creation failed.");
        }

        public void Update()
        {
            Console.Write("Enter Trip ID to update: ");
            int tripId = Convert.ToInt32(Console.ReadLine());

            using var db = new TravelTicketsDbContext();
            var trip = db.Trips.FirstOrDefault(t => t.TripId == tripId);

            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Departure (Old: '{trip.Departure}'): ");
            string departure = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(departure)) trip.Departure = departure;

            Console.Write($"Update Destination (Old: '{trip.Destination}'): ");
            string destination = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(destination)) trip.Destination = destination;

            Console.Write($"Update Travel Date (yyyy-MM-dd HH:mm:ss) (Old: '{trip.TravelDate:yyyy-MM-dd HH:mm:ss}'): ");
            string travelDateInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(travelDateInput)) trip.TravelDate = DateTime.Parse(travelDateInput);

            Console.Write($"Update Price (Old: '{trip.Price:n0}'): ");
            string priceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceInput)) trip.Price = Convert.ToDecimal(priceInput);

            Console.Write($"Update Total Seats (Old: '{trip.TotalSeats}'): ");
            string seatsInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(seatsInput)) trip.TotalSeats = Convert.ToInt32(seatsInput);

            int result = db.SaveChanges();
            Console.WriteLine(result > 0 ? "Trip updated successfully." : "Trip update failed.");
        }

        public void Delete()
        {
            Console.Write("Enter Trip ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int tripId))
            {
                Console.WriteLine("Invalid Trip ID.");
                return;
            }

            using var db = new TravelTicketsDbContext();
            var trip = db.Trips.FirstOrDefault(t => t.TripId == tripId);

            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            trip.DeleteFlag = true;
            int result = db.SaveChanges();

            Console.WriteLine(result > 0 ? "Trip deleted successfully." : "Trip delete failed.");
        }
    }
}
