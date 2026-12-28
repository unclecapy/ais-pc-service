using Model;

namespace BusinessLogic;

public interface IOrderCalculator
{
    /// <summary>Складывает стоимость деталей и сборки</summary>
    long Total(Order order);

    /// <summary>Проверяет совместимость сокетов</summary>
    bool Compatible(Order order);
}

public sealed class OrderCalculator : IOrderCalculator
{
    /// <summary>Складывает стоимость комплектующих и работы без переполнения Int32</summary>
    /// <param name="order">Заказ для расчёта</param>
    /// <returns>Итоговая сумма в рублях</returns>
    public long Total(Order order) => (long)order.PartsCost + order.AssemblyFee;

    /// <summary>Сравнивает обозначения сокетов без учёта регистра и крайних пробелов</summary>
    /// <param name="order">Заказ с сокетами процессора и платы</param>
    /// <returns>Истина, если обозначения совпадают</returns>
    public bool Compatible(Order order) =>
        string.Equals(order.CpuSocket.Trim(), order.BoardSocket.Trim(),
                      StringComparison.OrdinalIgnoreCase);
}
