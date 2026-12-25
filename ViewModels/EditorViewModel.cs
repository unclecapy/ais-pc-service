using BusinessLogic;
using CommunityToolkit.Mvvm.Input;
using Shared;

namespace ViewModels;

public class EditorViewModel : ViewModel
{
    private readonly IOrderWriter writer;
    public IReadOnlyList<CustomerDto> Customers { get; }
    public OrderDto Draft { get; }
    public string Title => Draft.ID == 0 ? "Новый заказ" : $"Заказ №{Draft.ID}";
    public IReadOnlyList<string> Sockets => SocketOptions.Values;
    public IRelayCommand SaveCommand { get; }
    public event Action<int>? Saved;

    /// <summary>Готовит независимую карточку до создания окна редактора</summary>
    /// <param name="writer">Служба записи заказов</param>
    /// <param name="draft">Новый заказ или копия существующего</param>
    /// <param name="customers">Доступные клиенты</param>
    public EditorViewModel(IOrderWriter writer, OrderDto draft, IReadOnlyList<CustomerDto> customers)
    {
        this.writer = writer;
        Customers = customers;
        Draft = draft;
        SaveCommand = new RelayCommand(() => Run(Save));
    }

    /// <summary>Сохраняет карточку и сообщает номер заказа только после успешной записи</summary>
    private void Save()
    {
        var order = OrderMapper.ToOrder(Draft);
        if (order.ID == 0) writer.Add(order);
        else writer.Update(order);
        Saved?.Invoke(order.ID);
    }
}
