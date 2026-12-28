using DataAccessLayer;
using Model;

namespace BusinessLogic;

public sealed class CustomerLogic(IUnitOfWork work, IValidator<Customer> validator) : ICustomerStore
{
    /// <summary>Загружает справочник клиентов</summary>
    /// <returns>Клиенты по возрастанию номера</returns>
    public List<Customer> ReadCustomers() => work.Customers.ReadAll();

    /// <summary>Ищет клиента по номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Найденный клиент или null</returns>
    public Customer? FindCustomer(int id) => work.Customers.ReadById(id);

    /// <summary>Добавляет клиента и присваивает ему номер</summary>
    /// <param name="customer">Новая карточка</param>
    public void AddCustomer(Customer customer) => work.Execute(() =>
    {
        validator.Validate(customer);
        work.Customers.Add(customer);
    });

    /// <summary>Меняет контактные данные без изменения связанных заказов</summary>
    /// <param name="customer">Карточка с номером клиента</param>
    public void UpdateCustomer(Customer customer) => work.Execute(() =>
    {
        validator.Validate(customer);
        work.Customers.Update(customer);
    });

    /// <summary>Удаляет клиента без заказов</summary>
    /// <param name="id">Номер клиента</param>
    public void DeleteCustomer(int id) => work.Execute(() =>
    {
        if (work.Orders.ReadAll().Any(o => o.CustomerId == id))
            throw new ArgumentException("У клиента есть заказы. Сначала перенесите их другому клиенту или удалите.");
        work.Customers.Delete(id);
    });
}
