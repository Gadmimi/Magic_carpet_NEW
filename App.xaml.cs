using System.Windows;
using Ninject;
using Interfaces.Services;
using BLL;
using Magic_carpet.View;

namespace Magic_carpet
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var kernel = new StandardKernel(
                new ReposModule("AirDB"),
                new NinjectRegistrations()
            );

            var flightService = kernel.Get<IFlightService>();
            var reportService = kernel.Get<IReportService>();

            var mainWindow = new MainWindow(flightService, reportService);
            mainWindow.Show();
        }
    }
}