using System.Windows;

namespace Desktop;

public partial class App : Application
{
    private readonly ViewManager views = new();

    /// <summary>Запускает менеджер окон после инициализации WPF.</summary>
    /// <param name="e">Аргументы запуска.</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        views.Start();
    }

    /// <summary>Освобождает зависимости при завершении WPF.</summary>
    /// <param name="e">Сведения о завершении приложения.</param>
    protected override void OnExit(ExitEventArgs e)
    {
        views.Dispose();
        base.OnExit(e);
    }
}
