using MakennOOP3.Models.TicketBooking.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.TicketBooking
{
    internal class Ticket
    {
        public string EventName { get; set; }
        public string SeatNumber { get; set; }
        public TicketType Type { get; set; }

        public Ticket(string eventName, string seatNumber, TicketType type)
        {
            EventName = eventName;
            SeatNumber = seatNumber;
            Type = type;
        }
    }
}
