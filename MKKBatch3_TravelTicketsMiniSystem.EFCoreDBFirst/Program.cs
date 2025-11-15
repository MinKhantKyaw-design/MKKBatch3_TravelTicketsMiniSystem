using MKKDotNetTrainingBatch3.ConsoleApp1;

CustomerServices customerServices = new CustomerServices();
TripsServices tripsServices = new TripsServices();
TicketsServices ticketsServices = new TicketsServices();

while (true)
{
    Console.WriteLine("=== Ticket Sales System ===");
    Console.WriteLine("1. Manage Customers");
    Console.WriteLine("2. Manage Trips");
    Console.WriteLine("3. Manage Tickets");
    Console.WriteLine("0. Exit");
    Console.Write("Choose option: ");
    string choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            while (true)
            {
                Console.WriteLine("=== Customer Menu ===");
                Console.WriteLine("1. Read Customers");
                Console.WriteLine("2. Create Customer");
                Console.WriteLine("3. Update Customer");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");
                string custChoice = Console.ReadLine();
                Console.WriteLine();

                if (custChoice == "1") customerServices.Read();
                else if (custChoice == "2") customerServices.Create();
                else if (custChoice == "3") customerServices.Update();
                else if (custChoice == "0") break; // back to main menu
                else Console.WriteLine("Invalid choice.");
            }
            break;

        case "2":
            while (true)
            {
                Console.WriteLine("=== Trips Menu ===");
                Console.WriteLine("1. Read Trips");
                Console.WriteLine("2. Create Trip");
                Console.WriteLine("3. Update Trip");
                Console.WriteLine("4. Delete Trip");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");
                string tripChoice = Console.ReadLine();
                Console.WriteLine();

                if (tripChoice == "1") tripsServices.Read();
                else if (tripChoice == "2") tripsServices.Create();
                else if (tripChoice == "3") tripsServices.Update();
                else if (tripChoice == "4") tripsServices.Delete();
                else if (tripChoice == "0") break; // back to main menu
                else Console.WriteLine("Invalid choice.");
                Console.WriteLine();
            }
            break;

        case "3":
            while (true)
            {
                Console.WriteLine("=== Tickets Menu ===");
                Console.WriteLine("1. Read Tickets");
                Console.WriteLine("2. Create Ticket");
                Console.WriteLine("3. Update Ticket");
                Console.WriteLine("4. Cancel Ticket");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");
                string ticketChoice = Console.ReadLine();
                Console.WriteLine();

                if (ticketChoice == "1") ticketsServices.Read();
                else if (ticketChoice == "2") ticketsServices.Create();
                else if (ticketChoice == "3") ticketsServices.Update();
                else if (ticketChoice == "4") ticketsServices.Cancel();
                else if (ticketChoice == "0") break; // back to main menu
                else Console.WriteLine("Invalid choice.");
                Console.WriteLine();
            }
            break;

        case "0":
            Console.WriteLine("Exiting...");
            return;

        default:
            Console.WriteLine("Invalid choice, try again.");
            Console.WriteLine();
            break;
    }

    Console.WriteLine();
}

