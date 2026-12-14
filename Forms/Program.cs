using BusinessLogic;

namespace Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OrdersForm(new Logic()));
    }
}
