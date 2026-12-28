using Model;

namespace BusinessLogic;

public interface IWorkshop : ILogic, IOrderList, ICustomerLogic, IFirstOrderService
{
}

public sealed class WorkshopFacade(ILogic orders, ICustomerStore customers,
    ICustomerReports reports, IFirstOrderService firstOrder) : IWorkshop
{
    public event Action? Changed;

    /// <summary>Оповещает представления один раз после успешного сохранения</summary>
    /// <param name="save">Операция бизнес-логики</param>
    private void Change(Action save)
    {
        save();
        Changed?.Invoke();
    }

    /// <inheritdoc/>
    public void RegisterWithOrder(Customer customer, Order order) =>
        Change(() => firstOrder.RegisterWithOrder(customer, order));

    /// <inheritdoc/>
    public List<Order> ReadAll() => orders.ReadAll();

    /// <inheritdoc/>
    public Order? ReadById(int id) => orders.ReadById(id);

    /// <summary>Складывает стоимость комплектующих и работы без переполнения Int32</summary>
    /// <param name="order">Заказ для расчёта</param>
    /// <returns>Итоговая сумма в рублях</returns>
    public long Total(Order order) => orders.Total(order);

    /// <summary>Записывает новый заказ и присваивает ему номер</summary>
    /// <param name="order">Заказ с заполненными данными и нулевым номером</param>
    public void Add(Order order) => Change(() => orders.Add(order));

    /// <summary>Сохраняет изменения существующего заказа</summary>
    /// <param name="order">Заказ с номером и новыми данными</param>
    public void Update(Order order) => Change(() => orders.Update(order));

    /// <summary>Удаляет заказ по его номеру</summary>
    /// <param name="id">Номер удаляемого заказа</param>
    public void Delete(int id) => Change(() => orders.Delete(id));

    /// <summary>Сравнивает обозначения сокетов без учёта регистра и крайних пробелов</summary>
    /// <param name="order">Заказ с сокетами процессора и платы</param>
    /// <returns>Истина, если обозначения совпадают</returns>
    public bool Compatible(Order order) => orders.Compatible(order);

    /// <summary>Загружает справочник клиентов</summary>
    /// <returns>Клиенты по возрастанию номера</returns>
    public List<Customer> ReadCustomers() => customers.ReadCustomers();

    /// <summary>Ищет клиента по номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Найденный клиент или null</returns>
    public Customer? FindCustomer(int id) => customers.FindCustomer(id);

    /// <summary>Добавляет клиента и присваивает ему номер</summary>
    /// <param name="customer">Новая карточка</param>
    public void AddCustomer(Customer customer) => Change(() => customers.AddCustomer(customer));

    /// <summary>Меняет контактные данные без изменения связанных заказов</summary>
    /// <param name="customer">Карточка с номером клиента</param>
    public void UpdateCustomer(Customer customer) => Change(() => customers.UpdateCustomer(customer));

    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    public List<Order> GetOrders(int id) => reports.GetOrders(id);

    /// <summary>Удаляет клиента без заказов</summary>
    /// <param name="id">Номер клиента</param>
    public void DeleteCustomer(int id) => Change(() => customers.DeleteCustomer(id));

    /// <summary>Рассчитывает количество и общую стоимость заказов каждого клиента</summary>
    /// <returns>Строки отчёта, включая клиентов без заказов</returns>
    public List<CustomerSummary> GetReport() => reports.GetReport();

    /// <summary>Возвращает клиента с заказами и итогами по ним</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>История одного клиента</returns>
    public CustomerSummary GetHistory(int id) => reports.GetHistory(id);
}
