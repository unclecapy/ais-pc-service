using BusinessLogic;
using Shared;

namespace Presenter;

public class OrderHistoryPresenter
{
    private readonly IOrderHistoryView view;
    private readonly IWorkshop workshop;
    private readonly int id;

    /// <summary>Загружает заказы выбранного клиента и подключает обновление</summary>
    /// <param name="view">Окно истории</param>
    /// <param name="workshop">Фасад мастерской</param>
    /// <param name="id">Номер клиента</param>
    public OrderHistoryPresenter(IOrderHistoryView view, IWorkshop workshop, int id)
    {
        this.view = view;
        this.workshop = workshop;
        this.id = id;
        view.RefreshRequested += Refresh;
        Refresh();
    }

    /// <summary>Формирует строки истории и итоги для одного клиента</summary>
    private void Refresh()
    {
        var history = workshop.GetHistory(id);
        var customer = history.Customer;
        var rows = customer.Orders.Select(o => OrderMapper.ToDto(o, customer.Name,
            workshop.Total(o), workshop.Compatible(o))).ToList();
        view.ShowHistory(new CustomerDto(id, customer.Name, customer.Phone,
            history.OrderCount, history.TotalSpent), rows);
    }
}
