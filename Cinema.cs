using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP02_Part02
{
    internal class Cinema
    {

        #region Requirments
        //3. Create a `Cinema` class that holds up to 20 tickets using a private array.Add the following:
        //Allow User To get and set tickets by index if the index is out of range, the getter returns null and the setter does nothing.
        //    Allow User To Get Movie By movieName that returns the first ticket found matching the given movie name, or null if not found.
        //A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot.Returns true if added, false if the cinema is full.

        #endregion

        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < 20)
                    tickets[index] = value;
                else
                    return;
            }
        }

        public Ticket this[string movieName]
        {
            get
            {
                if (string.IsNullOrEmpty(movieName))
                {
                    return null;
                }
                foreach (Ticket ticket in tickets)
                {
                    if (ticket != null && ticket.MovieName == movieName )
                        return ticket;
                }
                return null;
            }


        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < 20; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllTickets()
        {
            Console.WriteLine("======= All Tickets =======");
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    Console.WriteLine($"Ticket #{tickets[i].TicketId} | {tickets[i].MovieName} | {tickets[i].Type} | Seat: {tickets[i].Seat} | Price: {tickets[i].Price} EGP | After Tax: {tickets[i].PriceAfterTax} EGP");
                }
                else
                    continue;
            }

        }
        
    }
}

