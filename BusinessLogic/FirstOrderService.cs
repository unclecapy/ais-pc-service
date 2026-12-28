using DataAccessLayer;
using Model;

namespace BusinessLogic;

public interface IFirstOrderService
{
    /// <summary>Оформляет первый заказ нового клиента одной транзакцией</summary>
    /// <param name="customer">Новая карточка клиента</param>
    /// <param name="order">Первый заказ</param>
    void RegisterWithOrder(Customer customer, Order order);
}

public sealed class FirstOrderService(IUnitOfWork work, IValidator<Customer> customers,
    IValidator<Order> orders) : IFirstOrderService
{
    /// <summary>Оформляет первый заказ нового клиента одной транзакцией</summary>
    /// <param name="customer">Новая карточка клиента</param>
    /// <param name="order">Первый заказ</param>
    public void RegisterWithOrder(Customer customer, Order order)
    {
        if (customer.ID != 0 || order.ID != 0) throw new ArgumentException("Нужны новый клиент и новый заказ");
        int previous = order.CustomerId;
        try
        {
            work.Execute(() =>
            {
                customers.Validate(customer);
                work.Customers.Add(customer);
                order.CustomerId = customer.ID;
                orders.Validate(order);
                work.Orders.Add(order);
            });
        }
        catch
        {
            customer.ID = order.ID = 0;
            order.CustomerId = previous;
            throw;
        }
    }
}
