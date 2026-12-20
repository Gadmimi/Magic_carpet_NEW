using ClosedXML.Excel;
using Interfaces.Models;
using Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repository
{
    public class ReportRepositorySQL : IReportsRepository
    {
        private readonly AirDB _db;

        public ReportRepositorySQL(AirDB db)
        {
            _db = db;
        }

        public List<PopularRouteReport> GetPopularRoutesByMonth(int year, int month)
        {
            return _db.tickets
                .Where(t => t.purchase_date.HasValue
                    && t.purchase_date.Value.Year == year
                    && t.purchase_date.Value.Month == month)
                .Select(t => new
                {
                    DepartureCity = t.flights.airports.city,
                    ArrivalCity = t.flights.airports1.city,
                    Price = t.final_price
                })
                .GroupBy(x => new { x.DepartureCity, x.ArrivalCity })
                .Select(g => new PopularRouteReport
                {
                    RouteName = g.Key.DepartureCity + " - " + g.Key.ArrivalCity,
                    TicketsSold = g.LongCount(),
                    TotalRevenue = g.Sum(x => x.Price),
                    AverageTicketPrice = g.Average(x => x.Price)
                })
                .OrderByDescending(r => r.TicketsSold)
                .ThenByDescending(r => r.TotalRevenue)
                .ToList();
        }

        public List<SalesByClassReportDto> GetSalesByClassForMonth(int year, int month)
        {
            return _db.tickets
                .Where(t => t.purchase_date.HasValue
                    && t.purchase_date.Value.Year == year
                    && t.purchase_date.Value.Month == month)
                .Select(t => new
                {
                    ClassType = t.seats.class_type,
                    Price = t.final_price
                })
                .GroupBy(x => x.ClassType)
                .Select(g => new SalesByClassReportDto
                {
                    ClassType = g.Key,
                    TicketsSold = g.LongCount(),
                    TotalRevenue = g.Sum(x => x.Price),
                    MinPrice = g.Min(x => x.Price),
                    MaxPrice = g.Max(x => x.Price)
                })
                .OrderByDescending(r => r.TotalRevenue)
                .ToList();
        }

        //второй отчет

        public List<AircraftLoadReportDto> GetAircraftLoadReport(int year, int month)
        {
            var flightsInPeriod = _db.flights
                .Where(f => f.departure_time.Year == year
                         && f.departure_time.Month == month)
                .Select(f => new
                {
                    TypeName = f.aircrafts.aircraft_types.name_of_aircraft_types,
                    Capacity = f.aircrafts.aircraft_types.count_of_seats,
                    FlightId = f.id_flights
                })
                .ToList();

            if (flightsInPeriod.Count == 0)
                return new List<AircraftLoadReportDto>();

            var flightIds = flightsInPeriod.Select(f => f.FlightId).ToList();

            var ticketsPerFlight = _db.tickets
                .Where(t => flightIds.Contains(t.id_flights))
                .GroupBy(t => t.id_flights)
                .Select(g => new { FlightId = g.Key, Sold = g.LongCount() })
                .ToDictionary(x => x.FlightId, x => x.Sold);

            return flightsInPeriod
                .GroupBy(f => f.TypeName)
                .Select(g =>
                {
                    long capacityTotal = g.Sum(x => (long)x.Capacity);
                    long soldTotal = g.Sum(x => ticketsPerFlight.ContainsKey(x.FlightId)
                        ? ticketsPerFlight[x.FlightId]
                        : 0);
                    double loadPercent = capacityTotal == 0
                        ? 0
                        : Math.Round((double)soldTotal * 100.0 / capacityTotal, 2);

                    return new AircraftLoadReportDto
                    {
                        AircraftTypeName = g.Key,
                        FlightsCount = g.LongCount(),
                        TotalCapacity = capacityTotal,
                        AverageLoadPercent = loadPercent
                    };
                })
                .OrderByDescending(r => r.AverageLoadPercent)
                .ThenByDescending(r => r.FlightsCount)
                .ToList();
        }

        //экспорт в excel
        public string ExportPopularRoutesToExcel(int year, int month, string filePath)
        {
            var data = GetPopularRoutesByMonth(year, month);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Популярные направления");
                ws.Cell(1, 1).Value = "Направление";
                ws.Cell(1, 2).Value = "Продано билетов";
                ws.Cell(1, 3).Value = "Выручка";
                ws.Cell(1, 4).Value = "Средняя цена билета";

                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.RouteName;
                    ws.Cell(row, 2).Value = item.TicketsSold;
                    ws.Cell(row, 3).Value = item.TotalRevenue;
                    ws.Cell(row, 4).Value = item.AverageTicketPrice;
                    row++;
                }

                ws.Range(1, 1, 1, 4).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            }

            return filePath;
        }

        public string ExportSalesByClassToExcel(int year, int month, string filePath)
        {
            var data = GetSalesByClassForMonth(year, month);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Продажи по классам");
                ws.Cell(1, 1).Value = "Класс";
                ws.Cell(1, 2).Value = "Продано билетов";
                ws.Cell(1, 3).Value = "Выручка";
                ws.Cell(1, 4).Value = "Мин. цена";
                ws.Cell(1, 5).Value = "Макс. цена";

                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.ClassType;
                    ws.Cell(row, 2).Value = item.TicketsSold;
                    ws.Cell(row, 3).Value = item.TotalRevenue;
                    ws.Cell(row, 4).Value = item.MinPrice;
                    ws.Cell(row, 5).Value = item.MaxPrice;
                    row++;
                }

                ws.Range(1, 1, 1, 5).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            }

            return filePath;
        }

        public string ExportAircraftLoadToExcel(int year, int month, string filePath)
        {
            var data = GetAircraftLoadReport(year, month);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Загрузка по типам ВС");
                ws.Cell(1, 1).Value = "Тип воздушного судна";
                ws.Cell(1, 2).Value = "Количество рейсов";
                ws.Cell(1, 3).Value = "Суммарная вместимость";
                ws.Cell(1, 4).Value = "Средняя загрузка, %";

                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.AircraftTypeName;
                    ws.Cell(row, 2).Value = item.FlightsCount;
                    ws.Cell(row, 3).Value = item.TotalCapacity;
                    ws.Cell(row, 4).Value = item.AverageLoadPercent;
                    row++;
                }

                ws.Range(1, 1, 1, 4).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            }

            return filePath;
        }
    }
}