using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class UserTicketDTO
    {
        public int IdTickets { get; set; }
        public string RouteName { get; set; }
        public string DepartureAirportCode { get; set; }
        public string ArrivalAirportCode { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string SeatNumber { get; set; }
        public string ClassType { get; set; }
        public decimal FinalPrice { get; set; }
        public string PassengerName { get; set; }
        public string PassengerPassport { get; set; }
    }
}
