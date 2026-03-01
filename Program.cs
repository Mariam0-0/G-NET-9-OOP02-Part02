using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Threading;
using System;
using static System.Net.Mime.MediaTypeNames;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using System.Xml.Linq;
using System.Xml;

namespace G_NET_9_OOP02_Part02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART 02
            //Part 02 : Practical (Extending the Movie Ticket Booking System)
            //In Assignment 01, you built a basic Movie Ticket Booking System with a Ticket class, a SeatLocation struct, and a TicketType enum. Now you will improve and extend that system using encapsulation, properties, indexers, and static members.
            //What you need to build :

            //1. Refactor the Ticket class to use proper encapsulation:
            //a.Create public properties for each field with the following validation rules:
            //• MovieName : cannot be null or empty.If an invalid value is set, keep the previous value.
            //• Type : use the TicketType enum from Assignment 01 (no special validation needed).
            //• Seat : use the SeatLocation struct from Assignment 01 (no special validation needed).
            //• Price : must be greater than 0. If an invalid value is set, keep the previous value.
            //b.Add property `PriceAfterTax` that returns the price with 14% tax included (calculated, not stored).

            //2. Add a static field and a static method to the Ticket class:
            //a.Add a ’ticketCounter’ field that starts at 0.
            //b.Add a ‘TicketId’ property.Each ticket gets a unique ID automatically when created (increment `ticketCounter` in the constructor and assign it to the ID).
            //c.Add a ‘GetTotalTicketsSold()’  method that returns the current value of `ticketCounter`.


            //3. Create a `Cinema` class that holds up to 20 tickets using a private array.Add the following:
            //Allow User To get and set tickets by index if the index is out of range, the getter returns null and the setter does nothing.
            //    Allow User To Get Movie By movieName that returns the first ticket found matching the given movie name, or null if not found.
            //A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot.Returns true if added, false if the cinema is full.

            //4. Create a static utility class called `BookingHelper` with the following static methods:
            //a. ` double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)` That returns total price with a 10% discount if the group has 5 or more tickets, otherwise returns the full total.
            //b. ` string GenerateBookingReference()` That returns a unique string each time it is called(e.g., "BK-1", "BK-2", "BK-3", ...). Use a private static counter internally.

            //5. In your `Main` method, build a Console Application that does the following:
            //a.Ask the user to enter data for 3 tickets (movie name, ticket type, seat row, seat number, price). Create each Ticket and add it to the Cinema.
            //b.Print all 3 tickets (access by index 0, 1, 2) showing: TicketId, MovieName, Type, Seat, Price, and PriceAfterTax.
            //c.Ask the user for a movie name and search for it.Print the result or a "not found" message.
            //d.Print the total tickets sold using the method.
            //e.Generate and print 2 booking references.
            //f.Calculate and print the group discount for a group of 5 tickets at 80 EGP each of them.

            #endregion

            #region Main

            Cinema cinema = new Cinema();
            Console.WriteLine("========= Ticket Booking =========");
            for (int i = 0; i < 3; i++)
            {
                string name;
                TicketType type;
                char seatRow;
                int seatNum;
                double price, discount;
                Console.WriteLine($"Enter data for Ticket {i+1}:");
                Console.Write("Movie name: ");
                name = Console.ReadLine();

                Console.Write("Ticket type (0 = Standard, 1 = VIP, 2 = IMAX): ");
                Enum.TryParse(Console.ReadLine(), out type);

                Console.Write("Seat row (A-Z): ");
                seatRow = Console.ReadKey().KeyChar;
                Console.WriteLine();

                Console.Write("Seat number: ");
                int.TryParse(Console.ReadLine(), out seatNum);

                Console.Write("Price: ");
                double.TryParse(Console.ReadLine(), out price);

                SeatLocation seat = new SeatLocation(seatRow, seatNum);
                Ticket ticket = new Ticket(name, type, seat, price);
                cinema.AddTicket(ticket);

                Console.WriteLine();
            }

            cinema.PrintAllTickets();
            Console.WriteLine();


            string name2;
            Console.WriteLine("========= Search by Movie =========");
            Console.Write("Enter movie name to search: ");
            name2 = Console.ReadLine();

            Ticket ticketSearch = cinema[name2];
            if(ticketSearch != null)
                Console.WriteLine($"Found: Ticket #{ticketSearch.TicketId} | {ticketSearch.MovieName} | {ticketSearch.Type} | Seat: {ticketSearch.Seat} | Price: {ticketSearch.Price} EGP ");
            else
                Console.WriteLine("Not Found ...");
            Console.WriteLine();
            Console.WriteLine("========= Statistics =========");
            Console.WriteLine($"Total tickets sold: {Ticket.GetTotalTicketsSold()}");
            Console.WriteLine();
            for(int i = 0; i < 2; i ++)
            {
                Console.WriteLine($"Booking Reference {i + 1}: {BookingHelper.GenerateBookingReference()}");
            }

            Console.WriteLine();
            Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {BookingHelper.CalcGroupDiscount(5,80)} EGP (10% off applied)");

            #endregion
        }
    }
}
