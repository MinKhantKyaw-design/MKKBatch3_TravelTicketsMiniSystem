using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class CustomerServices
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
            string query = @"SELECT CustomerId, FullName, Email, PhoneNumber FROM Customers";

            IEnumerable<Customer> customers = sqlConnection.Query<Customer>(query);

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

            string query = @"INSERT INTO Customers (FullName, Email, PhoneNumber)
                             VALUES (@FullName, @Email, @PhoneNumber);";

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            int result = sqlConnection.Execute(query, new { FullName = name, Email = email, PhoneNumber = phone });

            Console.WriteLine(result > 0 ? "Customer created successfully." : "Customer creation failed.");
            Console.WriteLine();
        }

        public void Update()
        {
            Console.Write("Enter Customer ID to update: ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            string selectQuery = @"SELECT FullName, Email, PhoneNumber FROM Customers WHERE CustomerId = @CustomerId";

            using var sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            var customer = sqlConnection.QueryFirstOrDefault<Customer>(selectQuery, new { CustomerId = customerId });

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Name (Old: '{customer.FullName}'): ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = customer.FullName;

            Console.Write($"Update Email (Old: '{customer.Email}'): ");
            string email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email)) email = customer.Email;

            Console.Write($"Update Phone (Old: '{customer.PhoneNumber}'): ");
            string phone = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(phone)) phone = customer.PhoneNumber;

            string updateQuery = @"UPDATE Customers
                                   SET FullName = @FullName,
                                       Email = @Email,
                                       PhoneNumber = @PhoneNumber
                                   WHERE CustomerId = @CustomerId";

            int result = sqlConnection.Execute(updateQuery, new { FullName = name, Email = email, PhoneNumber = phone, CustomerId = customerId });

            Console.WriteLine(result > 0 ? "Customer updated successfully." : "Customer update failed.");
            Console.WriteLine();
        }
    }

    // Dapper maps directly to this POCO
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}

