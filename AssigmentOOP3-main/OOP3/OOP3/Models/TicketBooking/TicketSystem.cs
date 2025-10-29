using MakennOOP3.Models.TicketBooking.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.TicketBooking
{
    internal class TicketSystem
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void AddTicket(Ticket tocket)
        {
            tickets.Add(tocket);
        }
        public Ticket this[string seatNumber]
        {
            get
            {
                foreach (var t in tickets)
                {
                    if (t.SeatNumber == seatNumber)
                        return t;
                }
                return null;
            }
        }
        public void CountTicketsByType()
        {
            int regular = 0, vip = 0, backstage = 0;

            foreach (var t in tickets)
            {
                if (t.Type == TicketType.Regular)
                    regular++;
                else if (t.Type == TicketType.VIP)
                    vip++;
                else if (t.Type == TicketType.Backstage)
                    backstage++;
            }

            Console.WriteLine("Ticket Summary:");
            Console.WriteLine($"Regular: {regular}");
            Console.WriteLine($"VIP: {vip}");
            Console.WriteLine($"Backstage: {backstage}");
        }

    }
}
