using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class FlightCreateDTO
    {
        public int IdFlights { get; set; }
        public int IdDepartureAirport { get; set; }
        public int IdArrivalAirport { get; set; }
        public int IdAircrafts { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string Status { get; set; }
        public decimal BasePrice { get; set; }
    }
}
