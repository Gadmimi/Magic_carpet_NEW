using BLL.Services;
using Interfaces.Models;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Magic_carpet
{
    public partial class MainWindow : Window
    {
        private readonly IFlightService _flightService;
        private readonly IReportService _reportService;

        public MainWindow(IFlightService flightService, IReportService reportService)
        {
            InitializeComponent();
            _flightService = flightService ?? throw new ArgumentNullException(nameof(flightService));
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        }

        private void btnAsUser_Click(object sender, RoutedEventArgs e)
        {
            StartView.Visibility = Visibility.Collapsed;
            UserView.Visibility = Visibility.Visible;

            try {

                var b = _flightService.GetAirports()

                .GroupBy(s => s.City)
                .Select(g => new
                { 
                    AN = g.Key
                })
                .ToList();

                cbTo.ItemsSource = b;
                cbTo.DisplayMemberPath = "AN";
                cbFrom.ItemsSource = b;
                cbFrom.DisplayMemberPath = "AN";

            }
            catch {
                MessageBox.Show("Ошибка при подключении к серверу");
            }

            LoadFlights(departureAirportId: null, arrivalAirportId: null, departureDate: null);
        }

        private void btnAsAdmin_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Режим администратора будет подключён следующим этапом.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnBackToStart_Click(object sender, RoutedEventArgs e)
        {
            UserView.Visibility = Visibility.Collapsed;
            StartView.Visibility = Visibility.Visible;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            // ЗАДАНИЕ 3: Безопасно достань int? из cbFrom.SelectedValue и cbTo.SelectedValue,
            // возьми dpDeparture.SelectedDate и вызови LoadFlights(...).
        }

        private void LoadFlights(int? departureAirportId, int? arrivalAirportId, DateTime? departureDate)
        {
            try
            {
                var flights = _flightService.GetAllFlights();

                // ЗАДАНИЕ 4: Отфильтруй по departureAirportId, arrivalAirportId и departureDate.Date (если заданы),
                // затем возьми .Take(6).ToList() и присвой в icFlights.ItemsSource.
                icFlights.ItemsSource = flights.Take(6).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить рейсы: {ex.Message}", "Ошибка работы с данными",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}