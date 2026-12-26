using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class AirportDTO
    {
        public int IdAirports { get; set; }
        public string AirportCode { get; set; }
        public string City { get; set; }
        public string DisplayName => $"{City} ({AirportCode})";
    }
}
