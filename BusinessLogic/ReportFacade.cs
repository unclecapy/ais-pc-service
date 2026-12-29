using Model;

namespace BusinessLogic;

public interface IOrderHistory : IOrderCalculator
{
    /// <summary>Возвращает клиента с заказами и итогами по ним</summary>
    CustomerSummary GetHistory(int id);
}

public interface IReportFacade : IOrderHistory
{
    /// <summary>Возвращает заказы выбранного клиента</summary>
    List<Order> GetOrders(int id);

    /// <summary>Формирует сводку по всем клиентам, включая клиентов без заказов</summary>
    List<CustomerSummary> GetReport();
}

public sealed class ReportFacade(ICustomerReader customers, IOrderReader orders,
    ICustomerReports reports, IOrderCalculator calculator) : IReportFacade
{
    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    public List<Order> GetOrders(int id) =>
        orders.ReadAll().Where(o => o.CustomerId == id).ToList();

    /// <summary>Группирует заказы по номеру клиента, включая в отчёт и клиентов без заказов</summary>
    /// <returns>Количество заказов и их общая стоимость по каждому клиенту</returns>
    public List<CustomerSummary> GetReport()
    {
        var history = orders.ReadAll().ToLookup(o => o.CustomerId);
        return customers.ReadCustomers().Select(c => reports.Summarize(c, history[c.ID])).ToList();
    }

    /// <summary>Загружает заказы одного клиента и рассчитывает итоги</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>История одного клиента</returns>
    public CustomerSummary GetHistory(int id)
    {
        var customer = customers.FindCustomer(id) ?? throw new ArgumentException("Клиент удалён. Обновите список.");
        return reports.Summarize(customer, GetOrders(id));
    }

    /// <inheritdoc/>
    public long Total(Order order) => calculator.Total(order);

    /// <inheritdoc/>
    public bool Compatible(Order order) => calculator.Compatible(order);
}
