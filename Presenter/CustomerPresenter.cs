using BusinessLogic;
using Model;
using Shared;

namespace Presenter;

public class CustomerPresenter
{
    private readonly ICustomerView view;
    private readonly ICustomerLogic logic;

    /// <summary>Подключает события справочника к бизнес-логике</summary>
    /// <param name="view">Представление клиентов</param>
    /// <param name="logic">Служба работы с клиентами</param>
    public CustomerPresenter(ICustomerView view, ICustomerLogic logic)
    {
        this.view = view;
        this.logic = logic;
        view.SaveRequested += Save;
        view.DeleteRequested += Delete;
        view.RefreshRequested += Refresh;
    }

    /// <summary>Загружает сведения о клиентах с итогами по заказам</summary>
    private void Refresh() => view.ShowCustomers(logic.GetReport().Select(row =>
        new CustomerDto(row.Customer.ID, row.Customer.Name, row.Customer.Phone,
                        row.OrderCount, row.TotalSpent)).ToList());

    /// <summary>Сохраняет введённые данные и обновляет таблицу</summary>
    /// <param name="dto">Карточка клиента</param>
    private void Save(CustomerDto dto)
    {
        var client = new Customer { ID = dto.ID, Name = dto.Name, Phone = dto.Phone };
        if (client.ID == 0) logic.AddCustomer(client);
        else logic.UpdateCustomer(client);
        Refresh();
    }

    /// <summary>Удаляет клиента и перечитывает справочник</summary>
    /// <param name="id">Номер клиента</param>
    private void Delete(int id)
    {
        logic.DeleteCustomer(id);
        Refresh();
    }
}
