namespace BusinessLogic;

/// <summary>Единая точка доступа к операциям мастерской</summary>
public interface IWorkshop
{
    IOrderFacade Orders { get; }
    ICustomerFacade Customers { get; }
    IReportFacade Reports { get; }
}

public sealed class WorkshopFacade(IOrderFacade orders, ICustomerFacade customers,
    IReportFacade reports) : IWorkshop
{
    public IOrderFacade Orders { get; } = orders;
    public ICustomerFacade Customers { get; } = customers;
    public IReportFacade Reports { get; } = reports;
}
