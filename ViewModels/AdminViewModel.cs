using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Interfaces.Models;
using Interfaces.Services;
using Microsoft.Win32;

namespace Magic_carpet.ViewModels
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly IReportService _reportService;
        private readonly Action _closeAction;

        public ObservableCollection<int> Years { get; set; } = new ObservableCollection<int>();
        public ObservableCollection<int> Months { get; set; } = new ObservableCollection<int>();

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set { _selectedYear = value; OnPropertyChanged(); }
        }

        private int _selectedMonth;
        public int SelectedMonth
        {
            get => _selectedMonth;
            set { _selectedMonth = value; OnPropertyChanged(); }
        }

        public ObservableCollection<PopularRouteReport> PopularRoutes { get; set; }
            = new ObservableCollection<PopularRouteReport>();

        public ObservableCollection<AircraftLoadReportDto> AircraftLoad { get; set; }
            = new ObservableCollection<AircraftLoadReportDto>();

        public RelayCommand BuildReportsCommand { get; }
        public RelayCommand ExportPopularRoutesCommand { get; }
        public RelayCommand ExportAircraftLoadCommand { get; }
        public RelayCommand BackCommand { get; }

        public AdminViewModel(IReportService reportService, Action closeAction)
        {
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            _closeAction = closeAction;

            for (int y = DateTime.Now.Year - 3; y <= DateTime.Now.Year + 1; y++)
                Years.Add(y);
            for (int m = 1; m <= 12; m++)
                Months.Add(m);

            SelectedYear = DateTime.Now.Year;
            SelectedMonth = DateTime.Now.Month;

            BuildReportsCommand = new RelayCommand(obj => BuildReports());
            ExportPopularRoutesCommand = new RelayCommand(obj => ExportPopularRoutes());
            ExportAircraftLoadCommand = new RelayCommand(obj => ExportAircraftLoad());
            BackCommand = new RelayCommand(obj => _closeAction?.Invoke());

            BuildReports();
        }

        private void BuildReports()
        {
            try
            {
                var routes = _reportService.GetPopularRoutes(SelectedYear, SelectedMonth);
                PopularRoutes.Clear();
                foreach (var r in routes)
                    PopularRoutes.Add(r);

                var load = _reportService.GetAircraftLoadReport(SelectedYear, SelectedMonth);
                AircraftLoad.Clear();
                foreach (var l in load)
                    AircraftLoad.Add(l);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчётов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ExportPopularRoutes()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Популярные_направления_{SelectedYear}_{SelectedMonth:D2}.xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _reportService.ExportPopularRoutes(SelectedYear, SelectedMonth, dlg.FileName);
                MessageBox.Show("Отчёт сохранён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить отчёт: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportAircraftLoad()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Загрузка_ВС_{SelectedYear}_{SelectedMonth:D2}.xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _reportService.ExportAircraftLoad(SelectedYear, SelectedMonth, dlg.FileName);
                MessageBox.Show("Отчёт сохранён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить отчёт: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}