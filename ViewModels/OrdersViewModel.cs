using System.ComponentModel;
using BusinessLogic;
using CommunityToolkit.Mvvm.Input;
using Shared;

namespace ViewModels;

public class OrdersViewModel : ViewModel
{
    private readonly IOrderList logic;
    private OrderDto? selected;

    public event Action? CustomersRequested;
    public IRelayCommand CustomersCommand { get; }
    public event Action? Ready;
    public event Action<OrderDto>? EditRequested;
    public event Func<int, bool>? ConfirmDelete;
    public BindingList<OrderDto> Orders { get; } = new();
    public IRelayCommand NewCommand { get; }
    public IRelayCommand EditCommand { get; }
    public IRelayCommand DeleteCommand { get; }
    public IRelayCommand ReloadCommand { get; }

    public OrderDto? Selected
    {
        get => selected;
        set
        {
            if (!SetProperty(ref selected, value)) return;
            EditCommand.NotifyCanExecuteChanged();
            DeleteCommand.NotifyCanExecuteChanged();
        }
    }

    /// <summary>Связывает команды списка с операциями над заказами</summary>
    /// <param name="logic">Чтение, расчёты и удаление заказов</param>
    public OrdersViewModel(IOrderList logic)
    {
        this.logic = logic;
        CustomersCommand = new RelayCommand(() => Run(() =>
        {
            CustomersRequested?.Invoke();
            Reload();
        }));
        NewCommand = new RelayCommand(() => Run(() => EditRequested?.Invoke(new OrderDto())));
        EditCommand = new RelayCommand(() => Run(Edit), () => Selected != null);
        DeleteCommand = new RelayCommand(() => Run(Delete), () => Selected != null);
        ReloadCommand = new RelayCommand(() => Run(Reload));
        logic.Changed += Reload;
    }

    /// <summary>Загружает список перед открытием окна и показывает ошибки загрузки в строке состояния</summary>
    public void Initialize()
    {
        Run(Reload);
        Ready?.Invoke();
    }

    /// <summary>Получает свежую копию заказа, чтобы отмена правок не меняла таблицу</summary>
    private void Edit()
    {
        if (Selected == null) return;
        var order = logic.ReadById(Selected.ID) ?? throw new ArgumentException("Заказ уже удалён. Обновите список.");
        EditRequested?.Invoke(OrderMapper.ToDto(order, order.Customer!.Name, logic.Total(order), logic.Compatible(order)));
    }

    /// <summary>Перечитывает заказы и обновляет вычисленные суммы и отметки о сокетах</summary>
    private void Reload()
    {
        var rows = logic.ReadAll();
        Selected = null;
        Orders.Clear();
        foreach (var row in rows) Orders.Add(OrderMapper.ToDto(row, row.Customer!.Name, logic.Total(row), logic.Compatible(row)));
        Message = $"Заказов в списке: {Orders.Count}";
    }

    /// <summary>Выделяет сохранённую строку после обновления списка по событию Changed</summary>
    /// <param name="id">Номер сохранённого заказа</param>
    public void SelectSaved(int id)
    {
        Selected = Orders.FirstOrDefault(o => o.ID == id);
        Message = $"Заказ №{id} сохранён";
    }

    /// <summary>Удаляет выбранную строку только после подтверждения пользователя</summary>
    private void Delete()
    {
        if (Selected == null) return;
        int id = Selected.ID;
        if (ConfirmDelete?.Invoke(id) != true) return;
        logic.Delete(id);
        Message = $"Заказ №{id} удалён";
    }
}
