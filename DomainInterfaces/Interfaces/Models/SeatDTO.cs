using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class SeatDTO
    {
        public int IdSeats { get; set; }
        public string SeatNumber { get; set; }
        public string ClassType { get; set; }
        public decimal ExtraFee { get; set; }
        public bool IsTaken { get; set; }
    }
}
