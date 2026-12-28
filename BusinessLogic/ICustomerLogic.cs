using Model;

namespace BusinessLogic;

public record CustomerSummary(Customer Customer, int OrderCount, long TotalSpent);

public interface ICustomerReader
{
    /// <summary>Загружает справочник клиентов</summary>
    /// <returns>Клиенты по возрастанию номера</returns>
    List<Customer> ReadCustomers();

    /// <summary>Ищет клиента по номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Найденный клиент или null</returns>
    Customer? FindCustomer(int id);
}

public interface ICustomerStore : ICustomerReader
{
    /// <summary>Добавляет клиента и присваивает ему номер</summary>
    /// <param name="customer">Новая карточка</param>
    void AddCustomer(Customer customer);

    /// <summary>Меняет контактные данные без изменения связанных заказов</summary>
    /// <param name="customer">Карточка с номером клиента</param>
    void UpdateCustomer(Customer customer);

    /// <summary>Удаляет клиента без заказов</summary>
    /// <param name="id">Номер клиента</param>
    void DeleteCustomer(int id);
}

public interface ICustomerReports
{
    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    List<Order> GetOrders(int id);

    /// <summary>Рассчитывает количество и общую стоимость заказов каждого клиента</summary>
    /// <returns>Строки отчёта, включая клиентов без заказов</returns>
    List<CustomerSummary> GetReport();

    /// <summary>Возвращает клиента с заказами и итогами по ним</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>История одного клиента</returns>
    CustomerSummary GetHistory(int id);
}

public interface ICustomerLogic : ICustomerStore, ICustomerReports
{
}
