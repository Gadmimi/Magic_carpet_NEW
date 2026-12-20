using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Models
{
    public class SalesByClassReportDto
    {
        public string ClassType { get; set; }
        public long TicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
    }
}
