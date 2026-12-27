using System.Windows;
using ViewModels;

namespace Desktop;

public class View : Window
{
    /// <summary>Назначает подготовленную модель источником привязок окна</summary>
    /// <param name="model">Модель списка или редактора</param>
    public void Bind(ViewModel model) => DataContext = model;
}

public sealed class ViewManager : IDisposable
{
    private readonly ViewModelManager models = new();
    private readonly Dictionary<ViewModel, View> windows = new();
    private View? orders;

    /// <summary>Подписывается на готовность моделей до запуска менеджера</summary>
    public void Start()
    {
        models.Ready += Show;
        models.DeleteRequested += ConfirmDelete;
        models.Start();
    }

    /// <summary>Находит окно модели или создаёт его при первом обращении</summary>
    /// <param name="model">Готовая модель представления</param>
    /// <returns>Окно с установленным контекстом данных</returns>
    public View ViewFor(ViewModel model)
    {
        if (windows.TryGetValue(model, out var existing)) return existing;
        View window = model switch
        {
            OrdersViewModel => new OrdersWindow(),
            EditorViewModel => new EditorWindow(),
            CustomersViewModel => new CustomersWindow(),
            _ => throw new ArgumentException("Для модели нет окна")
        };
        windows.Add(model, window);
        window.Bind(model);
        window.Closed += (_, _) => windows.Remove(model);
        return window;
    }

    /// <summary>Открывает основное окно или модальный диалог для подготовленной модели</summary>
    /// <param name="model">Модель, поступившая от менеджера</param>
    private void Show(ViewModel model)
    {
        var window = ViewFor(model);
        if (window.IsVisible)
        {
            window.Activate();
            return;
        }
        if (model is OrdersViewModel)
        {
            orders = window;
            orders.Show();
            return;
        }
        window.Owner = orders;
        if (model is EditorViewModel editor)
            editor.Saved += _ => windows[editor].Close();
        if (model is CustomersViewModel customers)
            customers.ConfirmDelete += id => MessageBox.Show(windows[customers], $"Удалить клиента №{id}?", "Клиенты",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
        window.ShowDialog();
    }

    /// <summary>Уточняет номер удаляемого заказа, по умолчанию выбирает отказ</summary>
    /// <param name="id">Номер заказа</param>
    /// <returns>Истина только при явном согласии на удаление</returns>
    private bool ConfirmDelete(int id) =>
        MessageBox.Show(orders, $"Удалить заказ №{id}?", "Удаление заказа",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    /// <summary>Завершает работу менеджера моделей</summary>
    public void Dispose() => models.Dispose();
}
