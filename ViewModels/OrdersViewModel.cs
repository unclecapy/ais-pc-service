using System.ComponentModel;
using BusinessLogic;
using CommunityToolkit.Mvvm.Input;
using Presenter;
using Shared;

namespace ViewModels;

public class OrdersViewModel : ViewModel
{
    private readonly ILogic logic;
    public BindingList<OrderDto> Orders { get; } = new();
    public IRelayCommand NewCommand { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand DeleteCommand { get; }
    public IRelayCommand ReloadCommand { get; }

    private OrderDto? selected;
    public OrderDto? Selected
    {
        get => selected;
        set
        {
            if (!SetProperty(ref selected, value)) return;
            // Отдельная копия позволяет отменить правки без изменения строки в таблице.
            Draft = value == null ? new OrderDto()
                : OrderMapper.ToDto(OrderMapper.ToOrder(value), logic);
            Message = "";
        }
    }

    private OrderDto draft = new();
    public OrderDto Draft
    {
        get => draft;
        private set => SetProperty(ref draft, value);
    }

    public OrdersViewModel(ILogic logic)
    {
        this.logic = logic;
        NewCommand = new RelayCommand(NewOrder);
        SaveCommand = new RelayCommand(() => Run(Save));
        DeleteCommand = new RelayCommand(() => Run(Delete));
        ReloadCommand = new RelayCommand(() => Run(Reload));
        logic.Changed += Reload;
        Run(Reload);
    }

    private void NewOrder()
    {
        Selected = null;
        Draft = new OrderDto();
        Message = "";
    }

    private void Reload()
    {
        var rows = logic.ReadAll();
        NewOrder();
        Orders.Clear();
        foreach (var row in rows) Orders.Add(OrderMapper.ToDto(row, logic));
    }

    private void Save()
    {
        var order = OrderMapper.ToOrder(Draft);
        if (order.ID == 0) logic.Add(order);
        else logic.Update(order);
        Selected = Orders.First(o => o.ID == order.ID);
        Message = $"Заказ №{order.ID} сохранён";
    }

    private void Delete()
    {
        if (Selected == null) throw new ArgumentException("Выберите заказ в таблице");
        logic.Delete(Selected.ID);
        Message = "Заказ удалён";
    }
}
