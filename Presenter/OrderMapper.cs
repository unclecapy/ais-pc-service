using BusinessLogic;
using Shared;
using Model;

namespace Presenter;

public static class OrderMapper
{
    /// <summary>Дополняет данные заказа результатами бизнес-функций.</summary>
    /// <param name="o">Исходный заказ.</param>
    /// <param name="logic">Служба расчёта стоимости и проверки сокетов.</param>
    /// <returns>Строка для таблицы.</returns>
    public static OrderDto ToDto(Order o, ILogic logic) => new()
    {
        ID = o.ID, Customer = o.Customer, CpuSocket = o.CpuSocket,
        BoardSocket = o.BoardSocket, PartsCost = o.PartsCost, AssemblyFee = o.AssemblyFee,
        Total = logic.Total(o), Compatible = logic.Compatible(o)
    };

    /// <summary>Переносит введённые поля без вычисляемых значений.</summary>
    /// <param name="dto">Заполненная карточка.</param>
    /// <returns>Заказ для проверки и записи.</returns>
    public static Order ToOrder(OrderDto dto) => new()
    {
        ID = dto.ID, Customer = dto.Customer.Trim(), CpuSocket = dto.CpuSocket.Trim(),
        BoardSocket = dto.BoardSocket.Trim(), PartsCost = dto.PartsCost, AssemblyFee = dto.AssemblyFee
    };
}
