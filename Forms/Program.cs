using Presenter;

namespace Forms;

static class Program
{
    /// <summary>Инициализирует WinForms и передаёт запуск приложения точке сборки MVP.</summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Composition.Run(() => new OrdersForm(), form => Application.Run(form));
    }
}
