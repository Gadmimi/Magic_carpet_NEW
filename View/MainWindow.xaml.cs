using Interfaces.Services;
using Magic_carpet.Util;
using Magic_carpet.ViewModels;
using System.Windows;

namespace Magic_carpet.View
{
    public partial class MainWindow : Window
    {
        public MainWindow(
            IFlightService flightService,
            IReportService reportService,
            ITicketService ticketService,
            IDialogService dialogService)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(flightService, reportService, ticketService, dialogService);
        }
    }
}