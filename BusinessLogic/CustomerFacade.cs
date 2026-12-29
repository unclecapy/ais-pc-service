using Model;

namespace BusinessLogic;

public interface ICustomerList
{
    /// <summary>Возвращает список клиентов с количеством и суммой заказов</summary>
    List<CustomerSummary> GetReport();

    /// <summary>Удаляет клиента без заказов</summary>
    void DeleteCustomer(int id);
}

public interface ICustomerEditor
{
    /// <summary>Возвращает карточку клиента или null, если клиент удалён</summary>
    Customer? FindCustomer(int id);

    /// <summary>Сохраняет новую карточку</summary>
    void AddCustomer(Customer customer);

    /// <summary>Меняет данные существующего клиента</summary>
    void UpdateCustomer(Customer customer);
}

public interface ICustomerFacade : ICustomerList, ICustomerEditor, IFirstOrderService
{
    event Action? Changed;

    /// <summary>Загружает клиентов без истории заказов</summary>
    List<Customer> ReadCustomers();
}

public sealed class CustomerFacade(ICustomerStore customers, IReportFacade reports,
    IFirstOrderService firstOrder) : ICustomerFacade
{
    public event Action? Changed;

    /// <inheritdoc/>
    public List<CustomerSummary> GetReport() => reports.GetReport();

    /// <inheritdoc/>
    public List<Customer> ReadCustomers() => customers.ReadCustomers();

    /// <inheritdoc/>
    public Customer? FindCustomer(int id) => customers.FindCustomer(id);

    /// <summary>Сообщает о новом клиенте только после сохранения обеих записей</summary>
    public void RegisterWithOrder(Customer customer, Order order)
    {
        firstOrder.RegisterWithOrder(customer, order);
        Changed?.Invoke();
    }

    /// <inheritdoc/>
    public void AddCustomer(Customer customer)
    {
        customers.AddCustomer(customer);
        Changed?.Invoke();
    }

    /// <inheritdoc/>
    public void UpdateCustomer(Customer customer)
    {
        customers.UpdateCustomer(customer);
        Changed?.Invoke();
    }

    /// <inheritdoc/>
    public void DeleteCustomer(int id)
    {
        customers.DeleteCustomer(id);
        Changed?.Invoke();
    }
}
