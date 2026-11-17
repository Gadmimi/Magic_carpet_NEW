using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Services
{
    public interface ITicketService
    {
        bool BuyTicketWithDiscountAndFee(int flightId, int passengerId, int userId, int seatId, out string message);
    }
}
