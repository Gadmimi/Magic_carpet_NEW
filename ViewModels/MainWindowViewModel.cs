using Interfaces.Services;
using Magic_carpet.Models;
using Magic_carpet.Util;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Magic_carpet.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly IFlightService _flightService;
        private readonly IReportService _reportService;
        private readonly ITicketService _ticketService;
        private readonly IDialogService _dialogService;

        private bool _isStartViewVisible = true;
        public bool IsStartViewVisible
        {
            get => _isStartViewVisible;
            set { _isStartViewVisible = value; OnPropertyChanged(); }
        }

        private bool _isUserViewVisible = false;
        public bool IsUserViewVisible
        {
            get => _isUserViewVisible;
            set { _isUserViewVisible = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Cities { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<int> PassengerCounts { get; set; } = new ObservableCollection<int> { 1, 2, 3, 4 };

        private string _selectedDepartureCity;
        public string SelectedDepartureCity
        {
            get => _selectedDepartureCity;
            set { _selectedDepartureCity = value; OnPropertyChanged(); }
        }

        private string _selectedArrivalCity;
        public string SelectedArrivalCity
        {
            get => _selectedArrivalCity;
            set { _selectedArrivalCity = value; OnPropertyChanged(); }
        }

        private DateTime? _selectedDepartureDate;
        public DateTime? SelectedDepartureDate
        {
            get => _selectedDepartureDate;
            set { _selectedDepartureDate = value; OnPropertyChanged(); }
        }

        private DateTime? _selectedReturnDate;
        public DateTime? SelectedReturnDate
        {
            get => _selectedReturnDate;
            set { _selectedReturnDate = value; OnPropertyChanged(); }
        }

        private int _selectedPassengersCount = 1;
        public int SelectedPassengersCount
        {
            get => _selectedPassengersCount;
            set { _selectedPassengersCount = value; OnPropertyChanged(); }
        }

        private string _flightsSectionTitle = "Популярные направления";
        public string FlightsSectionTitle
        {
            get => _flightsSectionTitle;
            set { _flightsSectionTitle = value; OnPropertyChanged(); }
        }

        private bool _isFilteredMode;
        public bool IsFilteredMode
        {
            get => _isFilteredMode;
            set { _isFilteredMode = value; OnPropertyChanged(); }
        }

        private bool _hasNoFlights;
        public bool HasNoFlights
        {
            get => _hasNoFlights;
            set { _hasNoFlights = value; OnPropertyChanged(); }
        }

        public ObservableCollection<FlightItemModel> Flights { get; set; } = new ObservableCollection<FlightItemModel>();

        private FlightItemModel _selectedFlight;
        public FlightItemModel SelectedFlight
        {
            get => _selectedFlight;
            set { _selectedFlight = value; OnPropertyChanged(); }
        }

        public RelayCommand EnterUserModeCommand { get; }
        public RelayCommand EnterAdminModeCommand { get; }
        public RelayCommand BackToStartCommand { get; }
        public RelayCommand SearchCommand { get; }
        public RelayCommand ResetFilterCommand { get; }
        public RelayCommand BuyEconomyCommand { get; }
        public RelayCommand BuyComfortCommand { get; }
        public RelayCommand BuyBusinessCommand { get; }
        public RelayCommand OpenMyTicketsCommand { get; }

        public MainWindowViewModel(
            IFlightService flightService,
            IReportService reportService,
            ITicketService ticketService,
            IDialogService dialogService)
        {
            _flightService = flightService ?? throw new ArgumentNullException(nameof(flightService));
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            _ticketService = ticketService ?? throw new ArgumentNullException(nameof(ticketService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            EnterUserModeCommand = new RelayCommand(obj => OpenUserMode());
            OpenMyTicketsCommand = new RelayCommand(obj => OpenMyTickets());
            EnterAdminModeCommand = new RelayCommand(obj => OpenAdminMode());

            BackToStartCommand = new RelayCommand(obj =>
            {
                IsUserViewVisible = false;
                IsStartViewVisible = true;
            });

            SearchCommand = new RelayCommand(obj => LoadFlights(isSearchTriggered: true));
            ResetFilterCommand = new RelayCommand(obj =>
            {
                SelectedDepartureCity = null;
                SelectedArrivalCity = null;
                SelectedDepartureDate = null;
                SelectedReturnDate = null;
                SelectedPassengersCount = 1;
                LoadFlights(isSearchTriggered: false);
            });

            BuyEconomyCommand = new RelayCommand(obj =>
            {
                if (obj is FlightItemModel flight && flight.IsEconomyAvailable)
                {
                    SelectedFlight = flight;
                    OpenBuyWindow(flight, "Эконом", 1.0m);
                }
            });

            BuyComfortCommand = new RelayCommand(obj =>
            {
                if (obj is FlightItemModel flight && flight.IsComfortAvailable)
                {
                    SelectedFlight = flight;
                    OpenBuyWindow(flight, "Комфорт", 1.3m);
                }
            });

            BuyBusinessCommand = new RelayCommand(obj =>
            {
                if (obj is FlightItemModel flight && flight.IsBusinessAvailable)
                {
                    SelectedFlight = flight;
                    OpenBuyWindow(flight, "Бизнес", 1.8m);
                }
            });
        }

        private void OpenBuyWindow(FlightItemModel flight, string tariffName, decimal multiplier)
        {
            var main = Application.Current?.MainWindow;
            var win = new View.BuyTicketWindow(
                _flightService,
                _ticketService,
                _dialogService,
                flight,
                SelectedPassengersCount,
                tariffName,
                multiplier);

            if (main != null && main != win)
            {
                win.Owner = main;
                main.Hide();
            }

            try
            {
                win.ShowDialog();
            }
            finally
            {
                if (main != null) main.Show();
            }

            LoadFlights(isSearchTriggered: IsFilteredMode);
        }

        private void OpenUserMode()
        {
            IsStartViewVisible = false;
            IsUserViewVisible = true;

            try
            {
                var airports = _flightService.GetAirports();
                var uniqueCities = airports
                    .Where(a => !string.IsNullOrWhiteSpace(a.City))
                    .Select(a => a.City)
                    .Distinct()
                    .ToList();

                Cities.Clear();
                foreach (var city in uniqueCities)
                {
                    Cities.Add(city);
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Ошибка при подключении к серверу: {ex.Message}");
            }

            LoadFlights(isSearchTriggered: false);
        }

        private void OpenAdminMode()
        {
            var main = Application.Current?.MainWindow;
            var win = new View.AdminWindow(_flightService, _reportService, _dialogService);
            if (main != null && main != win)
            {
                win.Owner = main;
                main.Hide();
            }
            win.ShowDialog();
            if (main != null) main.Show();
        }

        private void LoadFlights(bool isSearchTriggered)
        {
            try
            {
                var allFlights = _flightService.GetAllFlights()
                    .Where(f => f.Status != "Отменён"
                        && f.Status != "Регистрация закрыта")
                    .ToList();

                var outboundQuery = allFlights.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(SelectedDepartureCity))
                {
                    outboundQuery = outboundQuery.Where(f =>
                        string.Equals(f.DepartureAirpot, SelectedDepartureCity, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(SelectedArrivalCity))
                {
                    outboundQuery = outboundQuery.Where(f =>
                        string.Equals(f.ArrivalAirport, SelectedArrivalCity, StringComparison.OrdinalIgnoreCase));
                }

                if (SelectedDepartureDate.HasValue)
                {
                    outboundQuery = outboundQuery.Where(f =>
                        f.DepartureTime.Date == SelectedDepartureDate.Value.Date);
                }

                var combinedFlights = outboundQuery.ToList();

                if (SelectedReturnDate.HasValue)
                {
                    var returnQuery = allFlights.AsEnumerable()
                        .Where(f => f.DepartureTime.Date == SelectedReturnDate.Value.Date);

                    if (!string.IsNullOrWhiteSpace(SelectedArrivalCity))
                    {
                        returnQuery = returnQuery.Where(f =>
                            string.Equals(f.DepartureAirpot, SelectedArrivalCity, StringComparison.OrdinalIgnoreCase));
                    }

                    if (!string.IsNullOrWhiteSpace(SelectedDepartureCity))
                    {
                        returnQuery = returnQuery.Where(f =>
                            string.Equals(f.ArrivalAirport, SelectedDepartureCity, StringComparison.OrdinalIgnoreCase));
                    }

                    combinedFlights.AddRange(returnQuery);
                }

                var result = combinedFlights
                    .Distinct()
                    .Take(6)
                    .Select(f =>
                    {
                        var classes = _flightService.GetAvailableClassesForFlight(f.IdFlights)
                            .Select(c => c.Trim().ToLowerInvariant())
                            .ToList();

                        bool isEconomy = classes.Any(c => c.Contains("эконом") || c.Contains("economy"));
                        bool isComfort = classes.Any(c => c.Contains("комфорт") || c.Contains("comfort"));
                        bool isBusiness = classes.Any(c => c.Contains("бизнес") || c.Contains("business"));

                        decimal baseSum = f.BasePrice * SelectedPassengersCount;

                        return new FlightItemModel
                        {
                            IdFlights = f.IdFlights,
                            DepartureCity = f.DepartureAirpot,
                            ArrivalCity = f.ArrivalAirport,
                            DepartureTime = f.DepartureTime,
                            ArrivalTime = f.ArrivalTime,
                            BasePrice = f.BasePrice,
                            EconomyPriceText = $"{Math.Round(baseSum):N0} ₽",
                            ComfortPriceText = $"{Math.Round(baseSum * 1.3m):N0} ₽",
                            BusinessPriceText = $"{Math.Round(baseSum * 1.8m):N0} ₽",
                            IsEconomyAvailable = isEconomy,
                            IsComfortAvailable = isComfort,
                            IsBusinessAvailable = isBusiness
                        };
                    })
                    .ToList();

                Flights.Clear();
                foreach (var item in result)
                {
                    Flights.Add(item);
                }

                HasNoFlights = Flights.Count == 0;

                bool hasActiveFilters = !string.IsNullOrWhiteSpace(SelectedDepartureCity)
                                        || !string.IsNullOrWhiteSpace(SelectedArrivalCity)
                                        || SelectedDepartureDate.HasValue
                                        || SelectedReturnDate.HasValue
                                        || SelectedPassengersCount > 1;

                IsFilteredMode = isSearchTriggered && hasActiveFilters;

                if (IsFilteredMode)
                {
                    string fromText = string.IsNullOrWhiteSpace(SelectedDepartureCity) ? "Любой город" : SelectedDepartureCity;
                    string toText = string.IsNullOrWhiteSpace(SelectedArrivalCity) ? "Любой город" : SelectedArrivalCity;
                    string routeArrow = SelectedReturnDate.HasValue ? "⇄" : "→";
                    FlightsSectionTitle = $"Результаты поиска: {fromText} {routeArrow} {toText} (найдено: {Flights.Count})";
                }
                else
                {
                    FlightsSectionTitle = "Популярные направления";
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Не удалось загрузить рейсы: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        private void OpenMyTickets()
        {
            var users = _flightService.GetUsers();
            var user = users.FirstOrDefault();
            if (user == null)
            {
                _dialogService.ShowMessage("Нет пользователей для отображения билетов.");
                return;
            }

            var main = Application.Current?.MainWindow;
            var win = new View.UserTicketsWindow(_ticketService, user);
            if (main != null && main != win)
            {
                win.Owner = main;
                main.Hide();
            }
            win.ShowDialog();
            if (main != null) main.Show();
        }
    }
}