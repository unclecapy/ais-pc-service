using DataAccessLayer;
using Model;

namespace BusinessLogic;

public sealed class Logic(IUnitOfWork work, IValidator<Order> validator, IOrderCalculator calculator) : ILogic
{
    /// <summary>Загружает заказы по возрастанию номера</summary>
    /// <returns>Список заказов, пустой при отсутствии записей</returns>
    public List<Order> ReadAll()
    {
        var byId = work.Customers.ReadAll().ToDictionary(c => c.ID);
        var rows = work.Orders.ReadAll();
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
        var row = work.Orders.ReadById(id);
        if (row != null) row.Customer = work.Customers.ReadById(row.CustomerId);
        return row;
    }

    /// <summary>Записывает новый заказ и присваивает ему номер</summary>
    /// <param name="order">Заказ с заполненными данными и нулевым номером</param>
    public void Add(Order order) => work.Execute(() =>
    {
        validator.Validate(order);
        work.Orders.Add(order);
    });

    /// <summary>Сохраняет изменения существующего заказа</summary>
    /// <param name="order">Заказ с номером и новыми данными</param>
    public void Update(Order order) => work.Execute(() =>
    {
        validator.Validate(order);
        if (order.ID <= 0) throw new ArgumentException("Выберите заказ");
        work.Orders.Update(order);
    });

    /// <summary>Удаляет заказ по его номеру</summary>
    /// <param name="id">Номер удаляемого заказа</param>
    public void Delete(int id) => work.Execute(() => work.Orders.Delete(id));

    /// <inheritdoc/>
    public long Total(Order order) => calculator.Total(order);

    /// <inheritdoc/>
    public bool Compatible(Order order) => calculator.Compatible(order);
}
