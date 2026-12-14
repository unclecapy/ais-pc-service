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

    protected void Run(Action action)
    {
        Message = "";
        try { action(); }
        catch (Exception error) { Message = error.Message; }
    }
}
