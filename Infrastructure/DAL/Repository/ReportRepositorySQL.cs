using Interfaces.Models;
using Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class ReportRepositorySQL : IReportsRepository
    {
        private readonly AirDB _db;
        public ReportRepositorySQL(AirDB db) { _db = db; }

        public List<Report> GetAircraftSalesByAirport(int airportId)
        {
            return _db.flights
                .Where(f => f.id_departure_airport == airportId)
                .Select(f => new
                {
                    TypeName = f.aircrafts.aircraft_types.name_of_aircraft_types,
                    Board = f.aircrafts.board_number,
                    f.base_price
                })
                .GroupBy(x => new { x.TypeName, x.Board })
                .Select(g => new Report
                {
                    AircraftName = g.Key.TypeName + " (" + g.Key.Board + ")",
                    FlightCount = g.Count(),
                    AveragePrice = g.Average(x => x.base_price),
                    TotalRevenue = g.Sum(x => x.base_price),
                    MinPrice = g.Min(x => x.base_price),
                    MaxPrice = g.Max(x => x.base_price)
                })
                .OrderByDescending(r => r.TotalRevenue)
                .ToList();
        }
    }
}
