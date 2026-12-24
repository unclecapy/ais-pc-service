using BusinessLogic;
using Ninject;

namespace ViewModels;

public sealed class ViewModelManager : IDisposable
{
    private readonly StandardKernel kernel = new(new SimpleConfigModule());

    public event Action<OrdersViewModel>? ListReady;
    public event Action<EditorViewModel>? EditorReady;
    public event Func<int, bool>? DeleteRequested;

    /// <summary>Подключает команды списка до загрузки заказов и сообщает о готовности модели.</summary>
    public void Start()
    {
        var logic = kernel.Get<ILogic>();
        var list = new OrdersViewModel(logic);
        list.EditRequested += draft =>
        {
            var editor = new EditorViewModel(logic, draft);
            editor.Saved += list.SelectSaved;
            EditorReady?.Invoke(editor);
        };
        list.ConfirmDelete += id => DeleteRequested?.Invoke(id) == true;
        list.Ready += () => ListReady?.Invoke(list);
        list.Initialize();
    }

    /// <summary>Освобождает контейнер и его зависимости при завершении приложения.</summary>
    public void Dispose() => kernel.Dispose();
}
