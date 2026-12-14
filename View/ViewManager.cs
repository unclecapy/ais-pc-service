using System.Windows;
using ViewModels;

namespace Desktop;

public class View : Window
{
    public void Bind(ViewModel model) => DataContext = model;
}

public class ViewManager : IViewManager
{
    public void Show(OrdersViewModel model)
    {
        var window = new OrdersWindow();
        window.Bind(model);
        window.Show();
    }
}
