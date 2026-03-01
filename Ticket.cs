using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP02_Part02
{
    internal class Ticket
    {
        #region Requirments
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

        #endregion

        #region Part 1

        private string _movieName;
        public string MovieName 
        {
            get { return _movieName; }
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Movie Name cannot be null or empty");
                    return;
                }
                _movieName = value;
            } 
        }


        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }


        private double _price;
        public double Price
        {
            get { return _price; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Price must be > 0");
                    return;
                }
                _price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return _price + _price * 0.14; }
        }

        #endregion

        #region Part 2

        private static int ticketCounter = 0;
        private int _ticketId;
        public int TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }
        public Ticket(string movieName) : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50)
        {
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
            TicketId = ++ticketCounter;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        #endregion


        public double CalcTotal(double taxPercent)
        {
            return Price + taxPercent*Price;
        }
        public void ApplyDiscount(ref double discountAmount)
        {
            if(discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
            else
            {
                Console.WriteLine("Invalid Discount");
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("\n===== Ticket Info =====");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type    : {Type}");
            Console.WriteLine($"Seat    : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(0.14):F2}");
        }

        public void PrintAfterDiscount(double discountBefore)
        {
            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine($"Discount Before : {discountBefore:F2}");
            Console.WriteLine($"Discount After   : 0.00");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type    : {Type}");
            Console.WriteLine($"Seat    : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(0.14):F2}");
        }
    }
}
