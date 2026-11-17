using System;
using System.Windows;
using System.Windows.Controls;
using Interfaces.Services;

namespace Magic_carpet
{
    public partial class MainWindow : Window
    {
        private readonly IFlightService _flightService;
        private readonly IReportService _reportService;

        // Конструктор с поддержкой Ninject
        public MainWindow(IFlightService flightService, IReportService reportService)
        {
            InitializeComponent();
            _flightService = flightService;
            _reportService = reportService;

            LoadData();
        }

        private void LoadData()
        {

            dgUserFlights.ItemsSource = _flightService.GetAllFlights();

            comboAirportFilter.ItemsSource = _flightService.GetAirports();
            if (comboAirportFilter.Items.Count > 0)
                comboAirportFilter.SelectedIndex = 0;
        }

        private void comboUserRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (panelUser == null || panelAdmin == null) return;

            if (comboUserRole.SelectedIndex == 0)
            {
                panelUser.Visibility = Visibility.Visible;
                panelAdmin.Visibility = Visibility.Collapsed;
            }
            else
            {
                panelUser.Visibility = Visibility.Collapsed;
                panelAdmin.Visibility = Visibility.Visible;
            }
        }

        private void btnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (comboAirportFilter.SelectedValue == null) return;
            int airportId = Convert.ToInt32(comboAirportFilter.SelectedValue);
            dgAdminReport.ItemsSource = _reportService.GetAircraftSalesSummary(airportId);
        }
    }
}