using DataAccessLayer;
using Model;

namespace BusinessLogic;

public sealed class OrderValidator(IUnitOfWork work) : IValidator<Order>
{
    /// <summary>Отклоняет пустые обязательные поля и отрицательные цены</summary>
    /// <param name="order">Проверяемый заказ</param>
    public void Validate(Order order)
    {
        if (order.CustomerId <= 0 || work.Customers.ReadById(order.CustomerId) == null)
            throw new ArgumentException("Выберите клиента из справочника «Клиенты»");
        if (string.IsNullOrWhiteSpace(order.CpuSocket) ||
            string.IsNullOrWhiteSpace(order.BoardSocket))
            throw new ArgumentException("Заполните оба сокета");
        if (order.PartsCost < 0 || order.AssemblyFee < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной");
    }
}
