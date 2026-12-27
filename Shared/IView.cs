namespace Shared;

public interface IView
{
    event Action<IEditorView>? EditorCreated;
    event Action<ICustomerView>? CustomersRequested;
    event Action? RefreshRequested;
    event Action? AddRequested;
    event Action<int>? EditRequested;
    event Action<int>? DeleteRequested;
    /// <summary>Открывает карточку для ввода данных</summary>
    /// <param name="order">Начальные значения полей</param>
    /// <param name="customers">Варианты выбора заказчика</param>
    void Edit(OrderDto order, List<CustomerDto> customers);
    /// <summary>Заменяет строки таблицы переданными заказами</summary>
    /// <param name="orders">Заказы с рассчитанными итогами</param>
    void ShowOrders(IEnumerable<OrderDto> orders);
}
