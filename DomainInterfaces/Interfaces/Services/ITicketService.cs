using Interfaces.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Services
{
    public interface ITicketService
    {
        int GetUserTicketsCount(int userId);
        List<UserTicketDTO> GetUserTickets(int userId);
        decimal CalculateTicketPrice(int flightId, int userId, int? seatId, decimal tariffMultiplier);
        int PurchaseTicket(
            int flightId,
            int userId,
            int? seatId,
            string fullName,
            string passport,
            decimal tariffMultiplier);
        bool TryLockSeat(int flightId, int seatId, int userId, out string error);
        void UnlockSeat(int flightId, int seatId, int userId);
        bool IsSeatLockedByOther(int flightId, int seatId, int userId);
    }
}
