using BusinessLogic;
using Ninject;

namespace ViewModels;

public interface IViewManager
{
    void Show(OrdersViewModel model);
}

public class ViewModelManager : IDisposable
{
    private readonly StandardKernel kernel = new(new SimpleConfigModule());

    public void Start(IViewManager views)
    {
        var model = kernel.Get<OrdersViewModel>();
        views.Show(model);
    }

    public void Dispose() => kernel.Dispose();
}
