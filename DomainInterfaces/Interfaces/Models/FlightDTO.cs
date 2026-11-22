using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class FlightDTO
    {
        //public int IdFlights { get; set; }
        //public string RouteInfo { get; set; }
        //public decimal BasePrice { get; set; }
        //public System.DateTime DepartureTime { get; set; }
        //public System.DateTime ArrivalTime { get; set; }
        //public string Status { get; set; }
        //public string AircraftName { get; set; }

        public int IdFlights { get; set; } 
        public string DepartureAirpot { get; set; }
        public string ArrivalAirport { get; set; }
        public System.DateTime DepartureTime { get; set; }
        public System.DateTime ArrivalTime { get; set; }
        public decimal BasePrice { get; set; }

    }
}
