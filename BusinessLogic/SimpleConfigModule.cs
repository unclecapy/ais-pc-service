using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogic;

public class SimpleConfigModule : NinjectModule
{
    /// <summary>Выбирает единицу работы для всей мастерской и подключает службы фасада</summary>
    public override void Load()
    {
        if (Environment.GetEnvironmentVariable("PC_STORE") == "dapper")
            Bind<IUnitOfWork>().To<DapperUnitOfWork>().InSingletonScope();
        else
            Bind<IUnitOfWork>().To<EntityUnitOfWork>().InSingletonScope();

        Bind<IValidator<Order>>().To<OrderValidator>();
        Bind<IValidator<Customer>>().To<CustomerValidator>();
        Bind<IOrderCalculator>().To<OrderCalculator>();
        Bind<ILogic, IOrderReader>().To<Logic>().InSingletonScope();
        Bind<ICustomerStore, ICustomerReader>().To<CustomerLogic>().InSingletonScope();
        Bind<ICustomerReports>().To<CustomerReports>();
        Bind<IFirstOrderService>().To<FirstOrderService>();

        Bind<IReportFacade>().To<ReportFacade>().InSingletonScope();
        Bind<ICustomerFacade>().To<CustomerFacade>().InSingletonScope();
        Bind<IOrderFacade>().To<OrderFacade>().InSingletonScope();
        Bind<IWorkshop>().To<WorkshopFacade>().InSingletonScope();
    }
}
