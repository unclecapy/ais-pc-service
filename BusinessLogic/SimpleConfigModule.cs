using DataAccessLayer;
using Model;
using Ninject;
using Ninject.Modules;

namespace BusinessLogic;

public class SimpleConfigModule : NinjectModule
{
    /// <summary>Выбирает репозиторий по PC_STORE и задаёт один экземпляр на контейнер</summary>
    public override void Load()
    {
        Bind<SqlQueries<Order>>().ToConstant(OrderSql.Queries);
        Bind<EntityRepository<Order>>().ToSelf().InSingletonScope();
        Bind<DapperRepository<Order>>().ToSelf().InSingletonScope();
        if (Environment.GetEnvironmentVariable("PC_STORE") == "dapper")
            Bind<IRepository<Order>>().ToMethod(c => c.Kernel.Get<DapperRepository<Order>>()).InSingletonScope();
        else
            Bind<IRepository<Order>>().ToMethod(c => c.Kernel.Get<EntityRepository<Order>>()).InSingletonScope();

        Bind<ILogic>().To<Logic>();
    }
}
