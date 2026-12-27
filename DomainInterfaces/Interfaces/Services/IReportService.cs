using Interfaces.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Services
{
    public interface IReportService
    {
        List<PopularRouteReportDTO> GetPopularRoutes(int year, int month);
        List<SalesByClassReportDto> GetSalesByClass(int year, int month);

        List<AircraftLoadReportDto> GetAircraftLoadReport(int year, int month);

        string ExportPopularRoutes(int year, int month, string filePath);
        string ExportSalesByClass(int year, int month, string filePath);
        string ExportAircraftLoad(int year, int month, string filePath);
    }
}