using DAL.Repository;
using Ninject.Modules;
using Interfaces.Repository;

namespace BLL
{
    public class ReposModule : NinjectModule
    {
        private string connectionString;

        public ReposModule(string connection)
        {
            connectionString = connection;
        }
        public override void Load()
        {
            Bind<IDbRepository_UnitOfWork_>().To<DbRepositorySQL>().InSingletonScope().WithConstructorArgument(connectionString);
        }
    }
}
