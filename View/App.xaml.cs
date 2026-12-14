using System.Windows;
using ViewModels;

namespace Desktop;

public partial class App : Application
{
    private readonly ViewModelManager models = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        models.Start(new ViewManager());
    }

    protected override void OnExit(ExitEventArgs e)
    {
        models.Dispose();
        base.OnExit(e);
    }
}
