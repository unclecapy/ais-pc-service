using BusinessLogic;
using Model;
using Shared;

namespace Presenter;

public class CustomerEditorPresenter
{
    private readonly ICustomerEditorView view;
    private readonly ICustomerEditor logic;
    private readonly int id;

    /// <summary>Загружает клиента и подключает сохранение карточки</summary>
    /// <param name="view">Редактор клиента</param>
    /// <param name="logic">Операции фасада с клиентами</param>
    /// <param name="id">Номер клиента или ноль для нового</param>
    public CustomerEditorPresenter(ICustomerEditorView view, ICustomerEditor logic, int id)
    {
        this.view = view;
        this.logic = logic;
        this.id = id;
        var customer = id == 0 ? new Customer() : logic.FindCustomer(id)
            ?? throw new ArgumentException("Клиент удалён. Обновите список.");
        view.ShowCustomer(new CustomerDto(id, customer.Name, customer.Phone));
        view.SaveRequested += Save;
    }

    /// <summary>Записывает отдельную копию и закрывает окно только после успеха</summary>
    /// <param name="name">Имя клиента</param>
    /// <param name="phone">Контактный телефон</param>
    private void Save(string name, string phone)
    {
        var customer = new Customer { ID = id, Name = name, Phone = phone };
        if (id == 0) logic.AddCustomer(customer);
        else logic.UpdateCustomer(customer);
        view.Accept(customer.ID);
    }
}
