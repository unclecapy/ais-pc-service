using BusinessLogic;
using Shared;

namespace Presenter;

public class OrderPresenter
{
    private readonly IView view;
    private readonly IOrderList logic;

    /// <summary>Подписывает презентер на действия пользователя и изменения данных</summary>
    /// <param name="view">Интерфейс формы</param>
    /// <param name="logic">Служба работы с заказами</param>
    public OrderPresenter(IView view, IOrderList logic)
    {
        this.view = view;
        this.logic = logic;
        view.RefreshRequested += Refresh;
        view.AddRequested += Add;
        view.EditRequested += Edit;
        view.DeleteRequested += logic.Delete;
        logic.Changed += Refresh;
    }

    /// <summary>Перечитывает заказы и передаёт представлению обновлённые строки</summary>
    private void Refresh()
    {
        view.ShowOrders(logic.ReadAll().Select(o => OrderMapper.ToDto(o, o.Customer!.Name, logic.Total(o), logic.Compatible(o))));
    }

    /// <summary>Подготавливает выбор клиента для редактора заказа</summary>
    /// <returns>Список доступных клиентов</returns>
    private List<CustomerDto> Choices()
    {
        var list = logic.ReadCustomers().Select(c => new CustomerDto(c.ID, c.Name, c.Phone)).ToList();
        if (list.Count == 0) throw new ArgumentException("Сначала добавьте клиента в разделе «Клиенты»");
        return list;
    }

    /// <summary>Открывает редактор для нового заказа</summary>
    private void Add() => view.Edit(new OrderDto(), Choices());

    /// <summary>Загружает свежие данные и передаёт копию в редактор</summary>
    /// <param name="id">Номер выбранной строки</param>
    private void Edit(int id)
    {
        var order = logic.ReadById(id) ?? throw new ArgumentException("Заказ удалён");
        view.Edit(OrderMapper.ToDto(order, order.Customer!.Name, logic.Total(order), logic.Compatible(order)), Choices());
    }
}
