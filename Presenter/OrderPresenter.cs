using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter;

public class OrderPresenter
{
    private readonly IView view;
    private readonly ILogic logic;

    /// <summary>Подписывает презентер на действия пользователя и изменения данных</summary>
    /// <param name="view">Интерфейс формы</param>
    /// <param name="logic">Служба работы с заказами</param>
    public OrderPresenter(IView view, ILogic logic)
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
    private void Refresh() =>
        view.ShowOrders(logic.ReadAll().Select(o => OrderMapper.ToDto(o, logic.Total(o), logic.Compatible(o))));

    /// <summary>Запрашивает новую карточку и записывает её при подтверждении</summary>
    private void Add()
    {
        var result = view.Edit(new OrderDto());
        if (result != null) logic.Add(OrderMapper.ToOrder(result));
    }

    /// <summary>Загружает заказ и сохраняет подтверждённые правки</summary>
    /// <param name="id">Номер выбранной строки</param>
    private void Edit(int id)
    {
        var order = logic.ReadById(id) ?? throw new ArgumentException("Заказ удалён");
        var result = view.Edit(OrderMapper.ToDto(order, logic.Total(order), logic.Compatible(order)));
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
        return kernel;
    }
}
