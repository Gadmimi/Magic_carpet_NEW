using Interfaces.Models;
using System.Collections.Generic;

namespace Interfaces.Repository
{
    public interface IReportsRepository
    {
        List<PopularRouteReportDTO> GetPopularRoutesByMonth(int year, int month);
        List<SalesByClassReportDto> GetSalesByClassForMonth(int year, int month);
        List<AircraftLoadReportDto> GetAircraftLoadReport(int year, int month);

        // экспорт в Excel
        string ExportPopularRoutesToExcel(int year, int month, string filePath);
        string ExportSalesByClassToExcel(int year, int month, string filePath);
        string ExportAircraftLoadToExcel(int year, int month, string filePath);
    }
}