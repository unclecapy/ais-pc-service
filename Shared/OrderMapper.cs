using Model;

namespace Shared;

public static class OrderMapper
{
    /// <summary>Дополняет данные заказа результатами бизнес-функций</summary>
    /// <param name="o">Исходный заказ</param>
    /// <param name="customer">Отображаемое имя заказчика</param>
    /// <param name="total">Рассчитанная стоимость заказа</param>
    /// <param name="compatible">Результат проверки сокетов</param>
    /// <returns>Строка для таблицы</returns>
    public static OrderDto ToDto(Order o, string customer, long total, bool compatible) => new()
    {
        ID = o.ID, CustomerId = o.CustomerId, Customer = customer, CpuSocket = o.CpuSocket,
        BoardSocket = o.BoardSocket, PartsCost = o.PartsCost, AssemblyFee = o.AssemblyFee,
        Total = total, Compatible = compatible
    };

    /// <summary>Переносит введённые поля без вычисляемых значений</summary>
    /// <param name="dto">Заполненная карточка</param>
    /// <returns>Заказ для проверки и записи</returns>
    public static Order ToOrder(OrderDto dto) => new()
    {
        ID = dto.ID, CustomerId = dto.CustomerId, CpuSocket = dto.CpuSocket.Trim(),
        BoardSocket = dto.BoardSocket.Trim(), PartsCost = dto.PartsCost, AssemblyFee = dto.AssemblyFee
    };
}
