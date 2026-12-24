using CommunityToolkit.Mvvm.ComponentModel;

namespace ViewModels;

public abstract class ViewModel : ObservableObject
{
    private string message = "";
    public string Message
    {
        get => message;
        protected set => SetProperty(ref message, value);
    }

    /// <summary>Выполняет команду и передаёт сообщение об ошибке представлению.</summary>
    /// <param name="action">Операция над заказами.</param>
    protected void Run(Action action)
    {
        Message = "";
        try { action(); }
        catch (ArgumentException error) { Message = error.Message; }
        catch (Exception) { Message = "Не удалось выполнить операцию. Проверьте доступ к базе и обновите список."; }
    }
}
