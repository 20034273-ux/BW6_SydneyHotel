using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SydneyHotel
{
    class Program
    {
        // Change 2: class now owns its data and calculates its own price
        class ReservationDetail
        {
            private const double RoomServiceRate = 0.10;

            public string CustomerName { get; }
            public int Nights { get; }
            public bool HasRoomService { get; }
            public double TotalPrice => CalculatePrice();

            public ReservationDetail(string name, int nights, bool hasRoomService)
            {
                CustomerName = name;
                Nights = nights;
                HasRoomService = hasRoomService;
            }
            // Tiered nightly rate, plus 10% if room service is chosen
            private double CalculatePrice()
            {
                double nightlyRate;
                if (Nights <= 3) nightlyRate = 100;
                else if (Nights <= 10) nightlyRate = 80.5;
                else nightlyRate = 75.3;

                double subtotal = nightlyRate * Nights;
                return HasRoomService ? subtotal * (1 + RoomServiceRate) : subtotal;
            }
        }
        static int ReadInt(string prompt, int min, int max) // Change 1: keeps asking until the user enters a whole number within the range
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value)
                    && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Please enter a whole number between {min} and {max}.");
            }
        }
        static void DisplaySummary(List<ReservationDetail> reservations,
                           ReservationDetail highest, ReservationDetail lowest) // Change 4: prints every reservation in aligned columns, then the highest and lowest spender
        {
    Console.WriteLine("\n\t\tSummary of reservations");
    Console.WriteLine("--------------------------------------------------------");
    Console.WriteLine("{0,-20}{1,-10}{2,-15}{3,10}", "Name", "Nights", "Room service", "Charge");

    foreach (var r in reservations)
    {
        Console.WriteLine("{0,-20}{1,-10}{2,-15}{3,10:C2}",
            r.CustomerName, r.Nights, r.HasRoomService ? "Yes" : "No", r.TotalPrice);
    }

    Console.WriteLine("--------------------------------------------------------");
    Console.WriteLine($"Highest spender: {highest.CustomerName} ({highest.TotalPrice:C2})");
    Console.WriteLine($"Lowest spender:  {lowest.CustomerName} ({lowest.TotalPrice:C2})");
}
        static void Main(string[] args)
        {
            Console.WriteLine(".................WELCOME TO SYDNEY HOTEL RESERVATION SYSTEM...............");
            Console.Write("\nEnter no. of Customer: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n--------------------------------------------------------------------\n");

            List<ReservationDetail> reservations = new List<ReservationDetail>(); // Change 3: List replaces the fixed-size array

            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter customer name: ");
                string name = Console.ReadLine();

                int nights = ReadInt("Enter the number of nights (1-20): ", 1, 20);

                Console.Write("Room service? (yes/no): ");
                bool roomService = Console.ReadLine().Trim().ToLower() == "yes";

                var reservation = new ReservationDetail(name, nights, roomService);
                reservations.Add(reservation);

                Console.WriteLine($"The total price for {reservation.CustomerName} is {reservation.TotalPrice:C2}"); ;
                Console.WriteLine("\n--------------------------------------------------------------------");
            }

            ReservationDetail lowest = reservations.OrderBy(r => r.TotalPrice).First(); // Change 3: OrderBy replaces the tuple Min/Max code
            ReservationDetail highest = reservations.OrderByDescending(r => r.TotalPrice).First();


            DisplaySummary(reservations, highest, lowest);
            Console.WriteLine("Press any key to continue....");
            Console.ReadLine();

        }
    }
}
