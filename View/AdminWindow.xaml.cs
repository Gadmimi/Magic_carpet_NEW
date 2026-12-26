using System.Windows;
using Interfaces.Services;
using Magic_carpet.ViewModels;

namespace Magic_carpet.View
{
    public partial class AdminWindow : Window
    {
        public AdminWindow(IFlightService flightService, IReportService reportService)
        {
            InitializeComponent();
            DataContext = new AdminViewModel(flightService, reportService, () =>
            {
                Close();
            });
        }
    }
}