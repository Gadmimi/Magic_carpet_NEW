using System.Windows;
using Interfaces.Services;
using Magic_carpet.Util;
using Magic_carpet.ViewModels;

namespace Magic_carpet.View
{
    public partial class AdminWindow : Window
    {
        public AdminWindow(IFlightService flightService, IReportService reportService, IDialogService dialogService)
        {
            InitializeComponent();
            DataContext = new AdminViewModel(flightService, reportService, dialogService, () => Close());
        }
    }
}