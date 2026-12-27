using BLL.Services;
using Interfaces.Models;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Magic_carpet.ViewModels
{
    public class BarcodeBar
    {
        public double Width { get; set; }
    }

    public class TicketCardViewModel : INotifyPropertyChanged
    {
        public int IdTickets { get; set; }
        public string FlightCode { get; set; }
        public string DepartureCity { get; set; }
        public string ArrivalCity { get; set; }
        public string DepartureAirportCode { get; set; }
        public string ArrivalAirportCode { get; set; }
        public string DepartureDateText { get; set; }
        public string DepartureTimeText { get; set; }
        public string SeatNumber { get; set; }
        public string ClassType { get; set; }
        public decimal FinalPrice { get; set; }
        public string PassengerName { get; set; }
        public string Gate { get; set; }
        public ObservableCollection<BarcodeBar> BarcodeBars { get; set; } = new ObservableCollection<BarcodeBar>();

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class UserTicketsViewModel : INotifyPropertyChanged
    {
        private readonly IFlightService _flightService;

        public UserDTO User { get; }

        public ObservableCollection<TicketCardViewModel> Tickets { get; }
            = new ObservableCollection<TicketCardViewModel>();

        private bool _hasNoTickets;
        public bool HasNoTickets
        {
            get => _hasNoTickets;
            set { _hasNoTickets = value; OnPropertyChanged(); }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public RelayCommand BackCommand { get; }

        private readonly ITicketService _ticketService;
        public UserTicketsViewModel(ITicketService ticketService, UserDTO user, Action closeAction)
        {
            _ticketService = ticketService ?? throw new ArgumentNullException(nameof(ticketService));
            User = user ?? throw new ArgumentNullException(nameof(user));
            Title = $"Мои билеты — {user.Login}";
            BackCommand = new RelayCommand(obj => closeAction?.Invoke());
            LoadTickets();
        }

        private void LoadTickets()
        {
            Tickets.Clear();

            var list = _ticketService.GetUserTickets(User.IdUsers);
            foreach (var t in list)
            {
                var card = new TicketCardViewModel
                {
                    IdTickets = t.IdTickets,
                    FlightCode = "MC-" + t.IdTickets.ToString("D3"),
                    DepartureCity = ExtractCity(t.RouteName, true),
                    ArrivalCity = ExtractCity(t.RouteName, false),
                    DepartureAirportCode = t.DepartureAirportCode,
                    ArrivalAirportCode = t.ArrivalAirportCode,
                    DepartureDateText = t.DepartureTime.ToString("dd.MM.yyyy"),
                    DepartureTimeText = t.DepartureTime.ToString("HH:mm"),
                    SeatNumber = t.SeatNumber,
                    ClassType = t.ClassType,
                    FinalPrice = t.FinalPrice,
                    PassengerName = t.PassengerName,
                    Gate = GetGate(t.SeatNumber)
                };

                var rnd = new Random(t.IdTickets * 997 + 13);
                for (int i = 0; i < 48; i++)
                {
                    card.BarcodeBars.Add(new BarcodeBar
                    {
                        Width = rnd.Next(1, 4)
                    });
                }

                Tickets.Add(card);
            }

            HasNoTickets = Tickets.Count == 0;
        }

        private string ExtractCity(string route, bool departure)
        {
            if (string.IsNullOrWhiteSpace(route)) return "";
            var parts = route.Split(new[] { '→', '-', '–', '—' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return (departure ? parts[0] : parts[parts.Length - 1]).Trim();
            return route.Trim();
        }

        private string GetGate(string seatNumber)
        {
            if (string.IsNullOrWhiteSpace(seatNumber)) return "—";
            char? letter = seatNumber.FirstOrDefault(char.IsLetter);
            char? digit = seatNumber.FirstOrDefault(char.IsDigit);
            if (letter.HasValue && digit.HasValue)
                return $"{letter.Value}{digit.Value}";
            return "A1";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}