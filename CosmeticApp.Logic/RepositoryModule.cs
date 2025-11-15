using Ninject.Modules;
using CosmeticApp.DataAccessLayer;
using CosmeticApp.Model;

namespace CosmeticApp.Logic
{
    public class RepositoryModule : NinjectModule
    {
        private readonly string _repositoryType;

        public RepositoryModule(string repositoryType = "EntityFramework")
        {
            _repositoryType = repositoryType;
        }

        public override void Load()
        {
            if (_repositoryType == "Dapper")
            {
                Bind<IRepository<Cosmetic>>().To<DapperRepository<Cosmetic>>().InSingletonScope();
            }
            else
            {
                Bind<IRepository<Cosmetic>>().To<EntityRepository<Cosmetic>>().InSingletonScope();
            }

            Bind<ICosmeticLogic>().To<CosmeticLogic>();
        }
    }
}