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
    /// <summary>Запускает консоль с теми же презентерами, что и WinForms</summary>
    /// <param name="view">Главное меню консоли</param>
    public static void RunConsole(IConsoleView view)
    {
        using var kernel = Connect(view);
        view.Run();
    }

    /// <summary>Подключает общие презентеры к представлениям заказов и клиентов</summary>
    /// <param name="view">Главное представление заказов</param>
    /// <returns>Контейнер на время работы приложения</returns>
    public static IKernel Connect(IView view)
    {
        var kernel = new StandardKernel(new SimpleConfigModule());
        var workshop = kernel.Get<IWorkshop>();
        new OrderPresenter(view, workshop.Orders);
        if (view is IConsoleView console) new ConsolePresenter(console, workshop.Orders);
        view.CustomersRequested += window =>
        {
            new CustomerPresenter(window, workshop.Customers);
            window.EditorCreated += (editor, id) => new CustomerEditorPresenter(editor, workshop.Customers, id);
            window.HistoryCreated += (history, id) => new OrderHistoryPresenter(history, workshop.Reports, id);
        };
        view.EditorCreated += editor => new EditorPresenter(editor, workshop.Orders);
        return kernel;
    }
}
