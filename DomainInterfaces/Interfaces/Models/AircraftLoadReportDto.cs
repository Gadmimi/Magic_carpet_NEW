using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class AircraftLoadReportDto
    {
        public string AircraftTypeName { get; set; }
        public long FlightsCount { get; set; }
        public long TotalCapacity { get; set; }
        public double AverageLoadPercent { get; set; }
    }
}