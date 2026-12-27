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
        bool dapper = Environment.GetEnvironmentVariable("PC_STORE") == "dapper";
        RegisterRepository(OrderSql.Queries, dapper);
        RegisterRepository(CustomerSql.Queries, dapper);
        Bind<UnitOfWork>().ToSelf().InSingletonScope();
        Bind<IUnitOfWork>().ToMethod(c => c.Kernel.Get<UnitOfWork>());
        Bind<ILogic>().To<Logic>().InSingletonScope();
        Bind<IOrderReader>().ToMethod(c => c.Kernel.Get<ILogic>());
        Bind<ICustomerLogic>().To<CustomerLogic>().InSingletonScope();
        Bind<IWorkshop>().To<WorkshopFacade>().InSingletonScope();
    }

    /// <summary>Регистрирует один репозиторий для указанного типа сущности</summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    /// <param name="queries">Запросы к её таблице</param>
    /// <param name="dapper">Использовать Dapper вместо EF Core</param>
    private void RegisterRepository<T>(SqlQueries<T> queries, bool dapper) where T : class, IDomainObject
    {
        if (dapper)
        {
            Bind<SqlQueries<T>>().ToConstant(queries);
            Bind<IRepository<T>>().To<DapperRepository<T>>().InSingletonScope();
        }
        else
            Bind<IRepository<T>>().To<EntityRepository<T>>().InSingletonScope();
    }
}
