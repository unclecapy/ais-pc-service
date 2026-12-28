using Presenter;

namespace Terminal;

static class Program
{
    /// <summary>Передаёт консольное представление в точку сборки MVP</summary>
    static void Main()
    {
        if (Console.IsInputRedirected) Console.InputEncoding = System.Text.Encoding.UTF8;
        if (Console.IsOutputRedirected) Console.OutputEncoding = System.Text.Encoding.UTF8;
        Composition.RunConsole(new ConsoleView());
    }
}
