using DomainModel.EF;
using Interfaces.Repository;

namespace Interfaces.Repository
{
    public interface IDbRepository_UnitOfWork_
    {
        IRepository<flights> Flights { get; }
        IRepository<aircrafts> Aircrafts { get; }
        IRepository<airports> Airports { get; }
        IRepository<seats> Seats { get; }
        IRepository<passengers> Passengers { get; }
        IRepository<users> Users { get; }
        IRepository<tickets> Tickets { get; }
        IReportsRepository Reports { get; }
        IRepository<seat_locks> SeatLocks { get; }
        int Save();
    }
}