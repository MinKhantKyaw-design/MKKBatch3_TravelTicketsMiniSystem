using System;
using System.Linq;

using MKKBatch3_TravelTicketsMiniSystem.Database.Models;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class CustomerServices
    {
        public void Read()
        {
            using var db = new TravelTicketsDbContext();
            var customers = db.Customers.ToList();

            Console.WriteLine("=== Customers ===");
            Console.WriteLine($"{"ID",-4} {"Name",-20} {"Email",-25} {"Phone",-15}");

            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.CustomerId,-4} {customer.FullName,-20} {customer.Email,-25} {customer.PhoneNumber,-15}");
            }
            Console.WriteLine();
        }

        public void Create()
        {
            Console.Write("Enter Full Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            var customer = new Customer
            {
                FullName = name,
                Email = email,
                PhoneNumber = phone
            };

            using var db = new TravelTicketsDbContext();
            db.Customers.Add(customer);
            int result = db.SaveChanges();

            Console.WriteLine(result > 0 ? "Customer created successfully." : "Customer creation failed.");
            Console.WriteLine();
        }

        public void Update()
        {
            Console.Write("Enter Customer ID to update: ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            using var db = new TravelTicketsDbContext();
            var customer = db.Customers.FirstOrDefault(c => c.CustomerId == customerId);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Name (Old: '{customer.FullName}'): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) customer.FullName = name;

            Console.Write($"Update Email (Old: '{customer.Email}'): ");
            string email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) customer.Email = email;

            Console.Write($"Update Phone (Old: '{customer.PhoneNumber}'): ");
            string phone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(phone)) customer.PhoneNumber = phone;

            int result = db.SaveChanges();
            Console.WriteLine(result > 0 ? "Customer updated successfully." : "Customer update failed.");
            Console.WriteLine();
        }
    }
}
