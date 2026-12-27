namespace Shared;

public interface ICustomerView
{
    event Action<ICustomerEditorView, int>? EditorCreated;
    event Action<IOrderHistoryView, int>? HistoryCreated;
    event Action<int>? DeleteRequested;
    event Action? RefreshRequested;

    /// <summary>Показывает карточки клиентов и итоги заказов</summary>
    /// <param name="rows">Строки отчёта</param>
    void ShowCustomers(List<CustomerDto> rows);
}
