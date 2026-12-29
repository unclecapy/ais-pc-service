using BusinessLogic;
using Ninject;
using Shared;

namespace ViewModels;

public sealed class ViewModelManager : IDisposable
{
    private readonly StandardKernel kernel = new(new SimpleConfigModule());

    public event Action<ViewModel>? Ready;
    public event Func<int, bool>? DeleteRequested;

    /// <summary>Подключает команды списка до загрузки заказов и сообщает о готовности модели</summary>
    public void Start()
    {
        var workshop = kernel.Get<IWorkshop>();
        var list = new OrdersViewModel(workshop.Orders);
        list.CustomersRequested += () =>
        {
            var directory = new CustomersViewModel(workshop.Customers);
            directory.ReloadCommand.Execute(null);
            Ready?.Invoke(directory);
        };
        list.EditRequested += draft =>
        {
            var choices = workshop.Customers.ReadCustomers().Select(c => new CustomerDto(c.ID, c.Name, c.Phone)).ToList();
            if (choices.Count == 0) throw new ArgumentException("Сначала добавьте клиента в разделе «Клиенты»");
            var editor = new EditorViewModel(workshop.Orders, draft, choices);
            editor.Saved += list.SelectSaved;
            Ready?.Invoke(editor);
        };
        list.ConfirmDelete += id => DeleteRequested?.Invoke(id) == true;
        list.Ready += () => Ready?.Invoke(list);
        list.Initialize();
    }

    /// <summary>Освобождает контейнер и его зависимости при завершении приложения</summary>
    public void Dispose() => kernel.Dispose();
}
