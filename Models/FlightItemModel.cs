using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Magic_carpet.Models
{
    public class FlightItemModel : INotifyPropertyChanged
    {
        private int _idFlights;
        private string _departureCity;
        private string _arrivalCity;
        private DateTime _departureTime;
        private DateTime _arrivalTime;
        private decimal _basePrice;
        private string _economyPriceText;
        private string _comfortPriceText;
        private string _businessPriceText;

        public int IdFlights
        {
            get => _idFlights;
            set { _idFlights = value; OnPropertyChanged(); }
        }

        public string DepartureCity
        {
            get => _departureCity;
            set { _departureCity = value; OnPropertyChanged(); }
        }

        public string ArrivalCity
        {
            get => _arrivalCity;
            set { _arrivalCity = value; OnPropertyChanged(); }
        }

        public DateTime DepartureTime
        {
            get => _departureTime;
            set { _departureTime = value; OnPropertyChanged(); }
        }

        public DateTime ArrivalTime
        {
            get => _arrivalTime;
            set { _arrivalTime = value; OnPropertyChanged(); }
        }

        public decimal BasePrice
        {
            get => _basePrice;
            set { _basePrice = value; OnPropertyChanged(); }
        }

        public string EconomyPriceText
        {
            get => _economyPriceText;
            set { _economyPriceText = value; OnPropertyChanged(); }
        }

        public string ComfortPriceText
        {
            get => _comfortPriceText;
            set { _comfortPriceText = value; OnPropertyChanged(); }
        }

        public string BusinessPriceText
        {
            get => _businessPriceText;
            set { _businessPriceText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public bool IsEconomyAvailable { get; set; } = true;
        public bool IsComfortAvailable { get; set; } = true;
        public bool IsBusinessAvailable { get; set; } = true;
    }
}
