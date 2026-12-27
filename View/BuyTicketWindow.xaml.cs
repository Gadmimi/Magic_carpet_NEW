using System.Windows;
using Interfaces.Services;
using Magic_carpet.Models;
using Magic_carpet.Util;
using Magic_carpet.ViewModels;

namespace Magic_carpet.View
{
    public partial class BuyTicketWindow : Window
    {
        public BuyTicketWindow(
            IFlightService flightService,
            ITicketService ticketService,
            IDialogService dialogService,
            FlightItemModel flight,
            int passengersCount,
            string tariffName,
            decimal tariffMultiplier)
        {
            InitializeComponent();
            DataContext = new BuyTicketViewModel(
                flightService, ticketService, dialogService,
                flight, passengersCount, tariffName, tariffMultiplier,
                () => { DialogResult = true; Close(); });
        }
    }
}