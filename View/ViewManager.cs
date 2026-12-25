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
    private OrdersWindow? orders;

    /// <summary>Подписывается на события менеджера моделей до начала загрузки заказов</summary>
    public void Start()
    {
        models.CustomersReady += ShowCustomers;
        models.ListReady += ShowOrders;
        models.EditorReady += ShowEditor;
        models.DeleteRequested += ConfirmDelete;
        models.Start();
    }

    /// <summary>Показывает справочник и подтверждает удаление выбранного клиента</summary>
    /// <param name="model">Подготовленная модель справочника</param>
    private void ShowCustomers(CustomersViewModel model)
    {
        var window = new CustomersWindow { Owner = orders };
        window.Bind(model);
        model.ConfirmDelete += id => MessageBox.Show(window, $"Удалить клиента №{id}?", "Клиенты",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
        window.ShowDialog();
    }

    /// <summary>Открывает главное окно с загруженным списком заказов</summary>
    /// <param name="model">Готовая модель списка</param>
    private void ShowOrders(OrdersViewModel model)
    {
        orders = new OrdersWindow();
        orders.Bind(model);
        orders.Show();
    }

    /// <summary>Блокирует список на время редактирования и отменяет правки при закрытии без сохранения</summary>
    /// <param name="model">Модель редактируемой карточки</param>
    private void ShowEditor(EditorViewModel model)
    {
        var editor = new EditorWindow { Owner = orders };
        editor.Bind(model);
        model.Saved += _ => editor.Close();
        editor.ShowDialog();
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
