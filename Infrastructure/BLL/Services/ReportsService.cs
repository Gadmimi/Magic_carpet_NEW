using Interfaces.Models;
using Interfaces.Repository;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ReportsService : IReportService
    {
        private readonly IDbRepository_UnitOfWork_ _db;
        public ReportsService(IDbRepository_UnitOfWork_ db)
        {
            _db = db;
        }

        public List<Report> GetAircraftSalesSummary(int airportId)
        {

            return _db.Reports.GetAircraftSalesByAirport(airportId);
        }
    }
}
