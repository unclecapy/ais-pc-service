namespace Shared;

public interface IView
{
    event Action? RefreshRequested;
    event Action? AddRequested;
    event Action<int>? EditRequested;
    event Action<int>? DeleteRequested;
    OrderDto? Edit(OrderDto order);
    void ShowOrders(IEnumerable<OrderDto> orders);
}
