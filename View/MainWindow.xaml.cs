using Interfaces.Services;
using Magic_carpet.ViewModels;
using System.Windows;

namespace Magic_carpet.View
{
    public partial class MainWindow : Window
    {
        public MainWindow(IFlightService flightService, IReportService reportService)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(flightService, reportService);
        }
    }
}