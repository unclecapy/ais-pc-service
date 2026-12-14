using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter;

public class OrderPresenter
{
    private readonly IView view;
    private readonly ILogic logic;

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

    private void Refresh() =>
        view.ShowOrders(logic.ReadAll().Select(o => OrderMapper.ToDto(o, logic)));

    private void Add()
    {
        var result = view.Edit(new OrderDto());
        if (result != null) logic.Add(OrderMapper.ToOrder(result));
    }

    private void Edit(int id)
    {
        var order = logic.ReadById(id) ?? throw new ArgumentException("Заказ удалён");
        var result = view.Edit(OrderMapper.ToDto(order, logic));
        if (result != null) logic.Update(OrderMapper.ToOrder(result));
    }
}

public static class Composition
{
    public static IKernel Connect(IView view)
    {
        var kernel = new StandardKernel(new SimpleConfigModule());
        kernel.Bind<IView>().ToConstant(view);
        kernel.Get<OrderPresenter>();
        return kernel;
    }
}
