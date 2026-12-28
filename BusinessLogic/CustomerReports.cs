using DataAccessLayer;
using Model;

namespace BusinessLogic;

public sealed class CustomerReports(IUnitOfWork work, IOrderCalculator calculator) : ICustomerReports
{
    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    public List<Order> GetOrders(int id) =>
        work.Orders.ReadAll().Where(o => o.CustomerId == id).ToList();

    /// <summary>Группирует заказы по номеру клиента, включая в отчёт и клиентов без заказов</summary>
    /// <returns>Количество заказов и их общая стоимость по каждому клиенту</returns>
    public List<CustomerSummary> GetReport()
    {
        var history = work.Orders.ReadAll().ToLookup(o => o.CustomerId);
        return work.Customers.ReadAll().Select(c => Summarize(c, history[c.ID])).ToList();
    }

    /// <summary>Загружает заказы одного клиента и рассчитывает итоги</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>История одного клиента</returns>
    public CustomerSummary GetHistory(int id)
    {
        var customer = work.Customers.ReadById(id) ?? throw new ArgumentException("Клиент удалён. Обновите список.");
        return Summarize(customer, GetOrders(id));
    }

    /// <summary>Связывает клиента с его заказами и рассчитывает итоги</summary>
    /// <param name="customer">Карточка клиента</param>
    /// <param name="history">Заказы клиента</param>
    /// <returns>Карточка с количеством и суммой заказов</returns>
    private CustomerSummary Summarize(Customer customer, IEnumerable<Order> history)
    {
        customer.Orders.Clear();
        foreach (var order in history)
        {
            order.Customer = customer;
            customer.Orders.Add(order);
        }
        return new CustomerSummary(customer, OrderCount(customer), TotalSpent(customer));
    }

    /// <summary>Подсчитывает заказы клиента по его истории</summary>
    /// <param name="customer">Клиент с загруженными заказами</param>
    /// <returns>Количество заказов</returns>
    public int OrderCount(Customer customer) => customer.Orders.Count;

    /// <summary>Суммирует стоимость комплектующих и сборки по всем заказам клиента</summary>
    /// <param name="customer">Клиент с загруженными заказами</param>
    /// <returns>Сумма в рублях</returns>
    public long TotalSpent(Customer customer) => customer.Orders.Sum(calculator.Total);
}
