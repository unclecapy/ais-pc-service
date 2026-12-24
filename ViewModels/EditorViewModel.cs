using BusinessLogic;
using CommunityToolkit.Mvvm.Input;
using Presenter;
using Shared;

namespace ViewModels;

public class EditorViewModel : ViewModel
{
    private readonly ILogic logic;
    public OrderDto Draft { get; }
    public string Title => Draft.ID == 0 ? "Новый заказ" : $"Заказ №{Draft.ID}";
    public IReadOnlyList<string> Sockets => SocketOptions.Values;
    public IRelayCommand SaveCommand { get; }
    public event Action<int>? Saved;

    /// <summary>Готовит независимую карточку до создания окна редактора.</summary>
    /// <param name="logic">Служба записи заказов.</param>
    /// <param name="draft">Новый заказ или копия существующего.</param>
    public EditorViewModel(ILogic logic, OrderDto draft)
    {
        this.logic = logic;
        Draft = draft;
        SaveCommand = new RelayCommand(() => Run(Save));
    }

    /// <summary>Сохраняет карточку и сообщает номер заказа только после успешной записи.</summary>
    private void Save()
    {
        var order = OrderMapper.ToOrder(Draft);
        if (order.ID == 0) logic.Add(order);
        else logic.Update(order);
        Saved?.Invoke(order.ID);
    }
}
