namespace Shared;

public interface ICustomerEditorView
{
    event Action<string, string>? SaveRequested;

    /// <summary>Заполняет поля редактора</summary>
    /// <param name="customer">Исходные данные клиента</param>
    void ShowCustomer(CustomerDto customer);

    /// <summary>Закрывает редактор после успешной записи</summary>
    /// <param name="id">Номер сохранённого клиента</param>
    void Accept(int id);
}
