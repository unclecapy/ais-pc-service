using BusinessLogic;
using Model;
using Shared;

namespace Presenter;

public sealed class ConsolePresenter
{
    private readonly IConsoleView view;
    private readonly IConsoleOrders orders;

    /// <summary>Подключает дополнительные команды консоли к фасаду мастерской</summary>
    /// <param name="view">Консольное меню</param>
    /// <param name="orders">Поиск заказа и регистрация с первым заказом</param>
    public ConsolePresenter(IConsoleView view, IConsoleOrders orders)
    {
        this.view = view;
        this.orders = orders;
        view.FindRequested += Find;
        view.RegistrationRequested += Register;
    }

    /// <summary>Показывает один заказ по его номеру</summary>
    /// <param name="id">Номер заказа</param>
    private void Find(int id)
    {
        var order = orders.ReadById(id);
        if (order == null)
        {
            view.ShowMessage("Не найден");
            return;
        }
        view.ShowOrders([OrderMapper.ToDto(order, order.Customer!.Name,
            orders.Total(order), orders.Compatible(order))]);
    }

    /// <summary>Передаёт нового клиента и его первый заказ одной командой</summary>
    /// <param name="card">Имя и телефон</param>
    /// <param name="draft">Введённые параметры сборки</param>
    private void Register(CustomerDto card, OrderDto draft)
    {
        var customer = new Customer { Name = card.Name, Phone = card.Phone };
        var order = OrderMapper.ToOrder(draft);
        orders.RegisterWithOrder(customer, order);
        view.ShowMessage($"Сохранены клиент №{customer.ID} и заказ №{order.ID}");
    }
}
