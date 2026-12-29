using Model;

namespace BusinessLogic;

public interface IOrderLookup : IOrderCalculator
{
    /// <summary>Возвращает заказ с заказчиком или null, если заказ не найден</summary>
    Order? ReadById(int id);
}

public interface IOrderList : IOrderLookup
{
    event Action? Changed;

    /// <summary>Загружает заказы с данными клиентов</summary>
    List<Order> ReadAll();

    /// <summary>Возвращает клиентов для выбора в редакторе</summary>
    List<Customer> ReadCustomers();

    /// <summary>Удаляет выбранный заказ</summary>
    void Delete(int id);
}

public interface IConsoleOrders : IOrderLookup, IFirstOrderService
{
}

public interface IOrderFacade : IOrderList, IOrderWriter, IConsoleOrders
{
}

public sealed class OrderFacade : IOrderFacade
{
    private readonly ILogic orders;
    private readonly ICustomerFacade customers;
    private readonly IOrderCalculator calculator;

    public event Action? Changed;

    /// <summary>Связывает заказы со справочником и обновляет список при изменении клиента</summary>
    public OrderFacade(ILogic orders, ICustomerFacade customers,
        IOrderCalculator calculator)
    {
        this.orders = orders;
        this.customers = customers;
        this.calculator = calculator;
        customers.Changed += () => Changed?.Invoke();
    }

    /// <summary>Загружает заказы по возрастанию номера</summary>
    /// <returns>Список заказов, пустой при отсутствии записей</returns>
    public List<Order> ReadAll()
    {
        var byId = customers.ReadCustomers().ToDictionary(c => c.ID);
        var rows = orders.ReadAll();
        foreach (var row in rows)
        {
            row.Customer = byId[row.CustomerId];
            row.Customer.Orders.Add(row);
        }
        return rows;
    }

    /// <summary>Ищет заказ по первичному ключу</summary>
    /// <param name="id">Номер заказа</param>
    /// <returns>Найденный заказ или null</returns>
    public Order? ReadById(int id)
    {
        var row = orders.ReadById(id);
        if (row != null) row.Customer = customers.FindCustomer(row.CustomerId);
        return row;
    }

    /// <inheritdoc/>
    public List<Customer> ReadCustomers() => customers.ReadCustomers();

    /// <inheritdoc/>
    public long Total(Order order) => calculator.Total(order);

    /// <inheritdoc/>
    public bool Compatible(Order order) => calculator.Compatible(order);

    /// <inheritdoc/>
    public void Add(Order order) => Change(() => orders.Add(order));

    /// <inheritdoc/>
    public void Update(Order order) => Change(() => orders.Update(order));

    /// <inheritdoc/>
    public void Delete(int id) => Change(() => orders.Delete(id));

    /// <inheritdoc/>
    public void RegisterWithOrder(Customer customer, Order order) =>
        customers.RegisterWithOrder(customer, order);

    /// <summary>Обновляет список только после успешного завершения всей операции</summary>
    private void Change(Action save)
    {
        save();
        Changed?.Invoke();
    }
}
