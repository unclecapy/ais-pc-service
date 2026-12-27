using BusinessLogic;
using Forms;
using Ninject;
using Shared;

namespace Presenter;

static class Program
{
    /// <summary>Собирает MVP и запускает главное окно мастерской</summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new OrdersForm();
        using var kernel = Composition.Connect(form);
        Application.Run(form);
    }
}

public static class Composition
{
    /// <summary>Связывает каждую форму с её презентером и общим фасадом</summary>
    /// <param name="view">Главное представление заказов</param>
    /// <returns>Контейнер на время работы приложения</returns>
    public static IKernel Connect(IView view)
    {
        var kernel = new StandardKernel(new SimpleConfigModule());
        var workshop = kernel.Get<IWorkshop>();
        new OrderPresenter(view, workshop);
        view.CustomersRequested += window =>
        {
            new CustomerPresenter(window, workshop);
            window.EditorCreated += (editor, id) => new CustomerEditorPresenter(editor, workshop, id);
            window.HistoryCreated += (history, id) => new OrderHistoryPresenter(history, workshop, id);
        };
        view.EditorCreated += editor => new EditorPresenter(editor, workshop);
        return kernel;
    }
}
