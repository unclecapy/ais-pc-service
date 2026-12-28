namespace Shared;

public interface IConsoleView : IView
{
    event Action<int>? FindRequested;
    event Action<CustomerDto, OrderDto>? RegistrationRequested;

    /// <summary>Показывает меню до команды выхода</summary>
    void Run();

    /// <summary>Выводит результат команды</summary>
    /// <param name="message">Сообщение презентера</param>
    void ShowMessage(string message);
}
