using Model;

namespace BusinessLogic;

public interface ICustomerReports
{
    /// <summary>Подсчитывает количество заказов и расходы клиента по его истории</summary>
    CustomerSummary Summarize(Customer customer, IEnumerable<Order> history);
}

public sealed class CustomerReports(IOrderCalculator calculator) : ICustomerReports
{
    /// <summary>Связывает клиента с его заказами и рассчитывает итоги</summary>
    /// <param name="customer">Карточка клиента</param>
    /// <param name="history">Заказы клиента</param>
    /// <returns>Карточка с количеством и суммой заказов</returns>
    public CustomerSummary Summarize(Customer customer, IEnumerable<Order> history)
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
