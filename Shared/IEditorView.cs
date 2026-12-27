namespace Shared;

public interface IEditorView
{
    event Action<OrderDto>? SaveRequested;

    /// <summary>Закрывает редактор после успешной записи</summary>
    void Accept();
}
