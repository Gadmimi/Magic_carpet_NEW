using BLL.Services;
using Interfaces.Services;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic_carpet
{
    public class NinjectRegistrations : NinjectModule
    {
        public override void Load()
        {
            Bind<IFlightService>().To<FlightService>();
            Bind<IReportService>().To<ReportsService>();
            Bind<ITicketService>().To<TicketService>();
        }

    }
}
