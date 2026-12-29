using DataAccessLayer;
using Model;

namespace BusinessLogic;

public sealed class Logic(IUnitOfWork work, IValidator<Order> validator) : ILogic
{
    /// <inheritdoc/>
    public List<Order> ReadAll() => work.Orders.ReadAll();

    /// <inheritdoc/>
    public Order? ReadById(int id) => work.Orders.ReadById(id);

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
}
