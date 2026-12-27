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

        public List<PopularRouteReportDTO> GetPopularRoutes(int year, int month)
        {
            return _db.Reports.GetPopularRoutesByMonth(year, month);
        }

        public List<SalesByClassReportDto> GetSalesByClass(int year, int month)
        {
            return _db.Reports.GetSalesByClassForMonth(year, month);
        }

        public List<AircraftLoadReportDto> GetAircraftLoadReport(int year, int month)
        {
            return _db.Reports.GetAircraftLoadReport(year, month);
        }

        public string ExportPopularRoutes(int year, int month, string filePath)
        {
            return _db.Reports.ExportPopularRoutesToExcel(year, month, filePath);
        }

        public string ExportSalesByClass(int year, int month, string filePath)
        {
            return _db.Reports.ExportSalesByClassToExcel(year, month, filePath);
        }

        public string ExportAircraftLoad(int year, int month, string filePath)
        {
            return _db.Reports.ExportAircraftLoadToExcel(year, month, filePath);
        }
    }
}