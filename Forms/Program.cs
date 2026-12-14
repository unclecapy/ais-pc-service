using Ninject;
using BusinessLogic;

namespace Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var kernel = new StandardKernel(new SimpleConfigModule());
        Application.Run(new OrdersForm(kernel.Get<ILogic>()));
    }
}
