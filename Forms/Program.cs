using Presenter;

namespace Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new OrdersForm();
        using var kernel = Composition.Connect(form);
        Application.Run(form);
    }
}
