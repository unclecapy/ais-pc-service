using BusinessLogic;
using Ninject;
using Shared;

namespace ViewModels;

public sealed class ViewModelManager : IDisposable
{
    private readonly StandardKernel kernel = new(new SimpleConfigModule());

    public event Action<CustomersViewModel>? CustomersReady;
    public event Action<OrdersViewModel>? ListReady;
    public event Action<EditorViewModel>? EditorReady;
    public event Func<int, bool>? DeleteRequested;

    /// <summary>Подключает команды списка до загрузки заказов и сообщает о готовности модели</summary>
    public void Start()
    {
        var logic = kernel.Get<ILogic>();
        var customers = kernel.Get<ICustomerLogic>();
        var list = new OrdersViewModel(logic, customers);
        list.CustomersRequested += () =>
        {
            var directory = new CustomersViewModel(customers);
            directory.ReloadCommand.Execute(null);
            CustomersReady?.Invoke(directory);
        };
        list.EditRequested += draft =>
        {
            var choices = customers.ReadAll().Select(c => new CustomerDto(c.ID, c.Name, c.Phone)).ToList();
            if (choices.Count == 0) throw new ArgumentException("Сначала добавьте клиента в разделе «Клиенты»");
            var editor = new EditorViewModel(logic, draft, choices);
            editor.Saved += list.SelectSaved;
            EditorReady?.Invoke(editor);
        };
        list.ConfirmDelete += id => DeleteRequested?.Invoke(id) == true;
        list.Ready += () => ListReady?.Invoke(list);
        list.Initialize();
    }

    /// <summary>Освобождает контейнер и его зависимости при завершении приложения</summary>
    public void Dispose() => kernel.Dispose();
}
