namespace Shared;

public interface IOrderHistoryView
{
    event Action? RefreshRequested;

    /// <summary>Показывает историю заказов клиента</summary>
    /// <param name="customer">Владелец заказов и итоги</param>
    /// <param name="orders">Строки заказов</param>
    void ShowHistory(CustomerDto customer, List<OrderDto> orders);
}
