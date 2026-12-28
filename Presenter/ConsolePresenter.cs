using BusinessLogic;
using Model;
using Shared;

namespace Presenter;

public sealed class ConsolePresenter
{
    private readonly IConsoleView view;
    private readonly IWorkshop workshop;

    /// <summary>Подключает дополнительные команды консоли к фасаду мастерской</summary>
    /// <param name="view">Консольное меню</param>
    /// <param name="workshop">Общий фасад приложения</param>
    public ConsolePresenter(IConsoleView view, IWorkshop workshop)
    {
        this.view = view;
        this.workshop = workshop;
        view.FindRequested += Find;
        view.RegistrationRequested += Register;
    }

    /// <summary>Показывает один заказ по его номеру</summary>
    /// <param name="id">Номер заказа</param>
    private void Find(int id)
    {
        var order = workshop.ReadById(id);
        if (order == null)
        {
            view.ShowMessage("Не найден");
            return;
        }
        view.ShowOrders([OrderMapper.ToDto(order, order.Customer!.Name,
            workshop.Total(order), workshop.Compatible(order))]);
    }

    /// <summary>Передаёт нового клиента и его первый заказ одной командой</summary>
    /// <param name="card">Имя и телефон</param>
    /// <param name="draft">Введённые параметры сборки</param>
    private void Register(CustomerDto card, OrderDto draft)
    {
        var customer = new Customer { Name = card.Name, Phone = card.Phone };
        var order = OrderMapper.ToOrder(draft);
        workshop.RegisterWithOrder(customer, order);
        view.ShowMessage($"Сохранены клиент №{customer.ID} и заказ №{order.ID}");
    }
}
