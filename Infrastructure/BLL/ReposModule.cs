using DAL;
using DAL.Repository;
using Ninject.Modules;
using Interfaces.Repository;

namespace BLL
{
    public class ReposModule : NinjectModule
    {
        private readonly string _connectionString;
        public ReposModule(string connection) {

            _connectionString = connection; 

        }

        public override void Load()
        {
            Bind<AirDB>().ToMethod(c => new AirDB(_connectionString)).InSingletonScope();
            Bind<IDbRepository_UnitOfWork_>().To<DbRepositorySQL>().InSingletonScope();
        }
    }
}
