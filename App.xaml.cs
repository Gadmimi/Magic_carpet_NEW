using System.Windows;
using Ninject;
using Interfaces.Services;
using BLL;
using Magic_carpet.Util;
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
                new NinjectRegistrations());

            var flightService = kernel.Get<IFlightService>();
            var reportService = kernel.Get<IReportService>();
            var ticketService = kernel.Get<ITicketService>();
            var dialogService = new DefaultDialogService();

            var mainWindow = new MainWindow(flightService, reportService, ticketService, dialogService);
            mainWindow.Show();
        }
    }
}