using Interfaces.Models;
using Interfaces.Services;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Magic_carpet.ViewModels
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly IReportService _reportService;
        private readonly IFlightService _flightService;
        private readonly Action _closeAction;

        public ObservableCollection<FlightDTO> Flights { get; set; }
            = new ObservableCollection<FlightDTO>();

        public ObservableCollection<AirportDTO> Airports { get; set; }
            = new ObservableCollection<AirportDTO>();

        public ObservableCollection<AircraftDTO> Aircrafts { get; set; }
            = new ObservableCollection<AircraftDTO>();

        public ObservableCollection<string> Statuses { get; set; }
            = new ObservableCollection<string>
            {
                "Регистрация открыта",
                "Регистрация закрыта",
                "Отменён"
            };

        public RelayCommand AddFlightCommand { get; }
        public RelayCommand EditFlightCommand { get; }
        public RelayCommand CancelFlightCommand { get; }
        public RelayCommand DeleteFlightCommand { get; }

        private FlightDTO _selectedFlight;
        public FlightDTO SelectedFlight
        {
            get => _selectedFlight;
            set
            {
                _selectedFlight = value;
                OnPropertyChanged();
                FillEditFieldsFromSelected();
            }
        }

        private int _editDepartureAirportId;
        public int EditDepartureAirportId
        {
            get => _editDepartureAirportId;
            set { _editDepartureAirportId = value; OnPropertyChanged(); }
        }

        private int _editArrivalAirportId;
        public int EditArrivalAirportId
        {
            get => _editArrivalAirportId;
            set { _editArrivalAirportId = value; OnPropertyChanged(); }
        }

        private DateTime _editDepartureTime = DateTime.Now.AddDays(1);
        public DateTime EditDepartureTime
        {
            get => _editDepartureTime;
            set { _editDepartureTime = value; OnPropertyChanged(); }
        }

        private DateTime _editArrivalTime = DateTime.Now.AddDays(1).AddHours(2);
        public DateTime EditArrivalTime
        {
            get => _editArrivalTime;
            set { _editArrivalTime = value; OnPropertyChanged(); }
        }

        private decimal _editBasePrice = 5000m;
        public decimal EditBasePrice
        {
            get => _editBasePrice;
            set { _editBasePrice = value; OnPropertyChanged(); }
        }

        private string _editStatus = "Регистрация открыта";
        public string EditStatus
        {
            get => _editStatus;
            set { _editStatus = value; OnPropertyChanged(); }
        }

        private int _editAircraftId;
        public int EditAircraftId
        {
            get => _editAircraftId;
            set { _editAircraftId = value; OnPropertyChanged(); }
        }

        public ObservableCollection<int> Years { get; set; } = new ObservableCollection<int>();
        public ObservableCollection<int> Months { get; set; } = new ObservableCollection<int>();

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set { _selectedYear = value; OnPropertyChanged(); }
        }

        private int _selectedMonth;
        public int SelectedMonth
        {
            get => _selectedMonth;
            set { _selectedMonth = value; OnPropertyChanged(); }
        }

        public ObservableCollection<PopularRouteReport> PopularRoutes { get; set; }
            = new ObservableCollection<PopularRouteReport>();

        public ObservableCollection<AircraftLoadReportDto> AircraftLoad { get; set; }
            = new ObservableCollection<AircraftLoadReportDto>();

        public RelayCommand BuildReportsCommand { get; }
        public RelayCommand ExportPopularRoutesCommand { get; }
        public RelayCommand ExportAircraftLoadCommand { get; }
        public RelayCommand BackCommand { get; }

        public ObservableCollection<ChartBarModel> ChartBars { get; set; }
            = new ObservableCollection<ChartBarModel>();

        private const double ChartMaxHeight = 160;

        public AdminViewModel(IFlightService flightService, IReportService reportService, Action closeAction)
        {
            _flightService = flightService ?? throw new ArgumentNullException(nameof(flightService));
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            _closeAction = closeAction;

            AddFlightCommand = new RelayCommand(obj => AddFlight());
            EditFlightCommand = new RelayCommand(obj => EditFlight());
            CancelFlightCommand = new RelayCommand(obj => CancelFlight());
            DeleteFlightCommand = new RelayCommand(obj => DeleteFlight());

            for (int y = DateTime.Now.Year - 3; y <= DateTime.Now.Year + 1; y++)
                Years.Add(y);
            for (int m = 1; m <= 12; m++)
                Months.Add(m);

            SelectedYear = DateTime.Now.Year;
            SelectedMonth = DateTime.Now.Month;

            BuildReportsCommand = new RelayCommand(obj => BuildReports());
            ExportPopularRoutesCommand = new RelayCommand(obj => ExportPopularRoutes());
            ExportAircraftLoadCommand = new RelayCommand(obj => ExportAircraftLoad());
            BackCommand = new RelayCommand(obj => _closeAction?.Invoke());

            LoadAirports();
            LoadAircrafts();
            LoadFlights();
            BuildReports();
        }

        private void LoadAirports()
        {
            Airports.Clear();
            var list = _flightService.GetAirports();
            foreach (var a in list) Airports.Add(a);
        }

        private void LoadAircrafts()
        {
            Aircrafts.Clear();
            var list = _flightService.GetAircrafts();
            foreach (var a in list) Aircrafts.Add(a);

            if (Aircrafts.Count > 0 && EditAircraftId == 0)
                EditAircraftId = Aircrafts[0].IdAircrafts;
        }

        private void LoadFlights()
        {
            Flights.Clear();
            var list = _flightService.GetAllFlights();
            foreach (var f in list) Flights.Add(f);
        }

        private void FillEditFieldsFromSelected()
        {
            if (SelectedFlight == null) return;

            EditDepartureAirportId = SelectedFlight.DepartureAirportId;
            EditArrivalAirportId = SelectedFlight.ArrivalAirportId;
            EditDepartureTime = SelectedFlight.DepartureTime;
            EditArrivalTime = SelectedFlight.ArrivalTime;
            EditBasePrice = SelectedFlight.BasePrice;
            EditAircraftId = SelectedFlight.IdAircrafts;
            EditStatus = string.IsNullOrWhiteSpace(SelectedFlight.Status)
                ? "Регистрация открыта"
                : SelectedFlight.Status;
        }

        private void AddFlight()
        {
            try
            {
                var dep = Airports.FirstOrDefault(a => a.IdAirports == EditDepartureAirportId);
                var arr = Airports.FirstOrDefault(a => a.IdAirports == EditArrivalAirportId);

                if (dep == null || arr == null)
                {
                    MessageBox.Show("Выберите аэропорты отправления и прибытия из списка.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dep.IdAirports == arr.IdAirports)
                {
                    MessageBox.Show("Аэропорты отправления и прибытия не должны совпадать.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int aircraftId = EditAircraftId;
                if (aircraftId <= 0 && Aircrafts.Count > 0)
                    aircraftId = Aircrafts[0].IdAircrafts;

                if (aircraftId <= 0)
                {
                    MessageBox.Show("Выберите воздушное судно.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dto = new FlightCreateDTO
                {
                    IdDepartureAirport = dep.IdAirports,
                    IdArrivalAirport = arr.IdAirports,
                    IdAircrafts = aircraftId,
                    DepartureTime = EditDepartureTime,
                    ArrivalTime = EditArrivalTime,
                    BasePrice = EditBasePrice,
                    Status = string.IsNullOrWhiteSpace(EditStatus) ? "Регистрация открыта" : EditStatus
                };

                _flightService.CreateFlight(dto);
                LoadFlights();
                MessageBox.Show("Рейс добавлен.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось добавить рейс: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditFlight()
        {
            if (SelectedFlight == null)
            {
                MessageBox.Show("Выберите рейс в таблице.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var dep = Airports.FirstOrDefault(a => a.IdAirports == EditDepartureAirportId);
                var arr = Airports.FirstOrDefault(a => a.IdAirports == EditArrivalAirportId);

                if (dep == null || arr == null)
                {
                    MessageBox.Show("Выберите города отправления и прибытия из списка.",
                        "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dto = _flightService.GetFlightById(SelectedFlight.IdFlights);
                if (dto == null)
                {
                    MessageBox.Show("Рейс не найден.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                dto.IdDepartureAirport = dep.IdAirports;
                dto.IdArrivalAirport = arr.IdAirports;
                dto.DepartureTime = EditDepartureTime;
                dto.ArrivalTime = EditArrivalTime;
                dto.BasePrice = EditBasePrice;
                dto.Status = string.IsNullOrWhiteSpace(EditStatus) ? "Регистрация открыта" : EditStatus;

                if (EditAircraftId > 0)
                    dto.IdAircrafts = EditAircraftId;

                _flightService.UpdateFlight(dto);
                LoadFlights();
                MessageBox.Show("Рейс обновлён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось обновить рейс: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelFlight()
        {
            if (SelectedFlight == null) return;
            var result = MessageBox.Show(
                $"Отменить рейс {SelectedFlight.DepartureAirpot} → {SelectedFlight.ArrivalAirport} ({SelectedFlight.DepartureTime:dd.MM.yyyy HH:mm})?",
                "Отмена рейса", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _flightService.CancelFlight(SelectedFlight.IdFlights);
                LoadFlights();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось отменить рейс: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteFlight()
        {
            if (SelectedFlight == null) return;
            var result = MessageBox.Show(
                "Удалить рейс? Если на него есть билеты — удаление может быть невозможно.",
                "Удаление рейса", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _flightService.DeleteFlight(SelectedFlight.IdFlights);
                LoadFlights();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить рейс: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BuildReports()
        {
            try
            {
                var routes = _reportService.GetPopularRoutes(SelectedYear, SelectedMonth);
                PopularRoutes.Clear();
                foreach (var r in routes)
                    PopularRoutes.Add(r);

                var load = _reportService.GetAircraftLoadReport(SelectedYear, SelectedMonth);
                AircraftLoad.Clear();
                foreach (var l in load)
                    AircraftLoad.Add(l);

                BuildChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчётов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BuildChart()
        {
            ChartBars.Clear();

            var top = PopularRoutes
                .OrderByDescending(r => r.TicketsSold)
                .Take(6)
                .ToList();

            if (top.Count == 0)
                return;

            double max = top.Max(r => (double)r.TicketsSold);
            if (max <= 0) max = 1;

            foreach (var r in top)
            {
                double h = Math.Round((double)r.TicketsSold / max * ChartMaxHeight, 1);

                ChartBars.Add(new ChartBarModel
                {
                    Label = ShortenRoute(r.RouteName),
                    Value = (double)r.TicketsSold,
                    Height = h,
                    ValueText = r.TicketsSold.ToString(),
                    Tooltip = $"{r.RouteName}\nБилетов: {r.TicketsSold}\nВыручка: {r.TotalRevenue:N0} ₽"
                });
            }
        }

        private string ShortenRoute(string route)
        {
            if (string.IsNullOrWhiteSpace(route)) return "";
            var parts = route.Split(new[] { '-', '–', '—' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2)
            {
                string a = parts[0].Trim();
                string b = parts[1].Trim();
                if (b.Length > 8) b = b.Substring(0, 6) + ".";
                return $"{a} - {b}";
            }
            return route.Length > 16 ? route.Substring(0, 15) + "…" : route;
        }

        private void ExportPopularRoutes()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Популярные_направления_{SelectedYear}_{SelectedMonth:D2}.xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _reportService.ExportPopularRoutes(SelectedYear, SelectedMonth, dlg.FileName);
                MessageBox.Show("Отчёт сохранён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить отчёт: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportAircraftLoad()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Загрузка_ВС_{SelectedYear}_{SelectedMonth:D2}.xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _reportService.ExportAircraftLoad(SelectedYear, SelectedMonth, dlg.FileName);
                MessageBox.Show("Отчёт сохранён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить отчёт: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}