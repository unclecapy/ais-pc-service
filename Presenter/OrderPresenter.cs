using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter;

public class OrderPresenter
{
    private readonly IView view;
    private readonly ILogic logic;
    private readonly ICustomerReader customers;

    /// <summary>Подписывает презентер на действия пользователя и изменения данных</summary>
    /// <param name="view">Интерфейс формы</param>
    /// <param name="logic">Служба работы с заказами</param>
    /// <param name="customers">Справочник клиентов</param>
    public OrderPresenter(IView view, ILogic logic, ICustomerReader customers)
    {
        this.view = view;
        this.logic = logic;
        this.customers = customers;
        view.RefreshRequested += Refresh;
        view.AddRequested += Add;
        view.EditRequested += Edit;
        view.DeleteRequested += logic.Delete;
        logic.Changed += Refresh;
    }

    /// <summary>Перечитывает заказы и передаёт представлению обновлённые строки</summary>
    private void Refresh()
    {
        var names = customers.ReadAll().ToDictionary(c => c.ID, c => c.Name);
        view.ShowOrders(logic.ReadAll().Select(o => OrderMapper.ToDto(o, names[o.CustomerId], logic.Total(o), logic.Compatible(o))));
    }

    /// <summary>Подготавливает выбор клиента для редактора заказа</summary>
    /// <returns>Список доступных клиентов</returns>
    private List<CustomerDto> Choices()
    {
        var list = customers.ReadAll().Select(c => new CustomerDto(c.ID, c.Name, c.Phone)).ToList();
        if (list.Count == 0) throw new ArgumentException("Сначала добавьте клиента в разделе «Клиенты»");
        return list;
    }

    /// <summary>Запрашивает новую карточку и записывает её при подтверждении</summary>
    private void Add()
    {
        var result = view.Edit(new OrderDto(), Choices());
        if (result != null) logic.Add(OrderMapper.ToOrder(result));
    }

    /// <summary>Загружает заказ и сохраняет подтверждённые правки</summary>
    /// <param name="id">Номер выбранной строки</param>
    private void Edit(int id)
    {
        var order = logic.ReadById(id) ?? throw new ArgumentException("Заказ удалён");
        var choices = Choices();
        var name = choices.Single(c => c.ID == order.CustomerId).Name;
        var result = view.Edit(OrderMapper.ToDto(order, name, logic.Total(order), logic.Compatible(order)), choices);
        if (result != null) logic.Update(OrderMapper.ToOrder(result));
    }
}

public static class Composition
{
    /// <summary>Создаёт представление, подключает презентер и запускает цикл приложения</summary>
    /// <typeparam name="T">Представление, которое можно освободить после закрытия</typeparam>
    /// <param name="create">Фабрика главной формы</param>
    /// <param name="run">Запуск формы на выбранной платформе</param>
    public static void Run<T>(Func<T> create, Action<T> run) where T : IView, IDisposable
    {
        using var view = create();
        using var kernel = Connect(view);
        run(view);
    }

    /// <summary>Регистрирует представление и создаёт подписки презентера</summary>
    /// <param name="view">Представление заказов</param>
    /// <returns>Контейнер, действующий до закрытия формы</returns>
    public static IKernel Connect(IView view)
    {
        var kernel = new StandardKernel(new SimpleConfigModule());
        kernel.Bind<IView>().ToConstant(view);
        kernel.Get<OrderPresenter>();
        view.CustomersRequested += window => new CustomerPresenter(window, kernel.Get<ICustomerLogic>());
        return kernel;
    }
}
