using DomainModel.EF;
using Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class DbRepositorySQL : IDbRepository_UnitOfWork_
    {
        private readonly AirDB _db;

        private RepositorySQL<flights> _flights;
        private RepositorySQL<aircrafts> _aircrafts;
        private RepositorySQL<airports> _airports;
        private RepositorySQL<seats> _seats;
        private RepositorySQL<passengers> _passengers;
        private RepositorySQL<users> _users;
        private RepositorySQL<tickets> _tickets;
        private ReportRepositorySQL _reports;
        private RepositorySQL<seat_locks> _seatLocks;
        public DbRepositorySQL(AirDB db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public IRepository<flights> Flights =>
            _flights ?? (_flights = new RepositorySQL<flights>(_db));
        public IRepository<aircrafts> Aircrafts =>
            _aircrafts ?? (_aircrafts = new RepositorySQL<aircrafts>(_db));
        public IRepository<airports> Airports =>
            _airports ?? (_airports = new RepositorySQL<airports>(_db));
        public IRepository<seats> Seats =>
            _seats ?? (_seats = new RepositorySQL<seats>(_db));
        public IRepository<passengers> Passengers =>
            _passengers ?? (_passengers = new RepositorySQL<passengers>(_db));
        public IRepository<users> Users =>
            _users ?? (_users = new RepositorySQL<users>(_db));
        public IRepository<tickets> Tickets =>
            _tickets ?? (_tickets = new RepositorySQL<tickets>(_db));
        public IReportsRepository Reports =>
            _reports ?? (_reports = new ReportRepositorySQL(_db));
        public IRepository<seat_locks> SeatLocks =>
            _seatLocks ?? (_seatLocks = new RepositorySQL<seat_locks>(_db));

        public int Save() => _db.SaveChanges();
    }
}
