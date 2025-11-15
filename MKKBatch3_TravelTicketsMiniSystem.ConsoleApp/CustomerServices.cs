using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace MKKDotNetTrainingBatch3.ConsoleApp1
{
    public class CustomerServices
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
            baseQuery = @"SELECT CustomerId, FullName, Email, PhoneNumber FROM Customers";

            sqlConnection.Open();
            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            sqlConnection.Close();

            Console.WriteLine("=== Customers ===");
            Console.WriteLine($"{"ID",-4} {"Name",-20} {"Email",-25} {"Phone",-15}");

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["CustomerId"]);
                string name = row["FullName"].ToString();
                string email = row["Email"].ToString();
                string phone = row["PhoneNumber"].ToString();

                Console.WriteLine($"{id,-4} {name,-20} {email,-25} {phone,-15}");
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

            baseQuery = @"INSERT INTO Customers (FullName, Email, PhoneNumber)
                          VALUES (@FullName, @Email, @PhoneNumber);";

            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            SqlCommand cmd = new SqlCommand(baseQuery, sqlConnection);
            cmd.Parameters.AddWithValue("@FullName", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PhoneNumber", phone);

            int result = cmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? "Customer created successfully." : "Customer creation failed.");
            Console.WriteLine();
        }

        public void Update()
        {
            Console.Write("Enter Customer ID to update: ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            string selectQuery = @"SELECT FullName, Email, PhoneNumber FROM Customers WHERE CustomerId = @CustomerId";
            using SqlConnection sqlConnection = new SqlConnection(sqlConnectionBuilder.ConnectionString);
            sqlConnection.Open();

            SqlCommand selectCmd = new SqlCommand(selectQuery, sqlConnection);
            selectCmd.Parameters.AddWithValue("@CustomerId", customerId);
            SqlDataReader reader = selectCmd.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Customer not found.");
                sqlConnection.Close();
                return;
            }

            string oldName = reader["FullName"].ToString();
            string oldEmail = reader["Email"].ToString();
            string oldPhone = reader["PhoneNumber"].ToString();
            reader.Close();

            Console.WriteLine("Leave blank to keep old data.");

            Console.Write($"Update Name (Old: '{oldName}'): ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = oldName;

            Console.Write($"Update Email (Old: '{oldEmail}'): ");
            string email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email)) email = oldEmail;

            Console.Write($"Update Phone (Old: '{oldPhone}'): ");
            string phone = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(phone)) phone = oldPhone;

            string updateQuery = @"UPDATE Customers
                                   SET FullName = @FullName,
                                       Email = @Email,
                                       PhoneNumber = @PhoneNumber
                                   WHERE CustomerId = @CustomerId";

            SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection);
            updateCmd.Parameters.AddWithValue("@FullName", name);
            updateCmd.Parameters.AddWithValue("@Email", email);
            updateCmd.Parameters.AddWithValue("@PhoneNumber", phone);
            updateCmd.Parameters.AddWithValue("@CustomerId", customerId);

            int result = updateCmd.ExecuteNonQuery();
            sqlConnection.Close();

            Console.WriteLine(result > 0 ? "Customer updated successfully." : "Customer update failed.");
            Console.WriteLine();
        }
    }
}
