using DataAccessLayer;
using Model;

namespace BusinessLogic;

public interface IWorkshop : ILogic, IOrderList, ICustomerLogic
{
    /// <summary>Оформляет первый заказ нового клиента одной транзакцией</summary>
    /// <param name="customer">Новая карточка клиента</param>
    /// <param name="order">Первый заказ</param>
    void RegisterWithOrder(Customer customer, Order order);
}

public sealed class WorkshopFacade : IWorkshop
{
    private readonly ILogic orders;
    private readonly ICustomerLogic customers;
    private readonly IUnitOfWork work;

    /// <summary>Объединяет операции над клиентами и заказами для всех представлений</summary>
    /// <param name="orders">Бизнес-правила заказов</param>
    /// <param name="customers">Бизнес-правила клиентов</param>
    /// <param name="work">Общая единица работы</param>
    public WorkshopFacade(ILogic orders, ICustomerLogic customers, IUnitOfWork work)
    {
        this.orders = orders;
        this.customers = customers;
        this.work = work;
    }

    public event Action? Changed;

    /// <summary>Оформляет первый заказ нового клиента одной транзакцией</summary>
    /// <param name="customer">Новая карточка клиента</param>
    /// <param name="order">Первый заказ</param>
    public void RegisterWithOrder(Customer customer, Order order)
    {
        if (customer.ID != 0 || order.ID != 0) throw new ArgumentException("Нужны новый клиент и новый заказ");
        int previous = order.CustomerId;
        try
        {
            work.Execute(() =>
            {
                customers.AddCustomer(customer);
                order.CustomerId = customer.ID;
                orders.Add(order);
            });
        }
        catch
        {
            customer.ID = order.ID = 0;
            order.CustomerId = previous;
            throw;
        }
        Changed?.Invoke();
    }

    /// <summary>Загружает заказы по возрастанию номера</summary>
    /// <returns>Список заказов, пустой при отсутствии записей</returns>
    public List<Order> ReadAll()
    {
        var byId = customers.ReadCustomers().ToDictionary(c => c.ID);
        var rows = orders.ReadAll();
        foreach (var row in rows)
        {
            row.Customer = byId[row.CustomerId];
            row.Customer.Orders.Add(row);
        }
        return rows;
    }

    /// <summary>Ищет заказ по первичному ключу</summary>
    /// <param name="id">Номер заказа</param>
    /// <returns>Найденный заказ или null</returns>
    public Order? ReadById(int id)
    {
        var row = orders.ReadById(id);
        if (row != null) row.Customer = customers.FindCustomer(row.CustomerId);
        return row;
    }

    /// <summary>Складывает стоимость комплектующих и работы без переполнения Int32</summary>
    /// <param name="order">Заказ для расчёта</param>
    /// <returns>Итоговая сумма в рублях</returns>
    public long Total(Order order) => orders.Total(order);

    /// <summary>Записывает новый заказ и присваивает ему номер</summary>
    /// <param name="order">Заказ с заполненными данными и нулевым номером</param>
    public void Add(Order order)
    {
        work.Execute(() => orders.Add(order));
        Changed?.Invoke();
    }

    /// <summary>Сохраняет изменения существующего заказа</summary>
    /// <param name="order">Заказ с номером и новыми данными</param>
    public void Update(Order order)
    {
        work.Execute(() => orders.Update(order));
        Changed?.Invoke();
    }

    /// <summary>Удаляет заказ по его номеру</summary>
    /// <param name="id">Номер удаляемого заказа</param>
    public void Delete(int id)
    {
        work.Execute(() => orders.Delete(id));
        Changed?.Invoke();
    }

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
    public void AddCustomer(Customer customer)
    {
        work.Execute(() => customers.AddCustomer(customer));
        Changed?.Invoke();
    }

    /// <summary>Меняет контактные данные без изменения связанных заказов</summary>
    /// <param name="customer">Карточка с номером клиента</param>
    public void UpdateCustomer(Customer customer)
    {
        work.Execute(() => customers.UpdateCustomer(customer));
        Changed?.Invoke();
    }

    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    public List<Order> GetOrders(int id) => customers.GetOrders(id);

    /// <summary>Удаляет клиента без заказов</summary>
    /// <param name="id">Номер клиента</param>
    public void DeleteCustomer(int id)
    {
        work.Execute(() => customers.DeleteCustomer(id));
        Changed?.Invoke();
    }

    /// <summary>Рассчитывает количество и общую стоимость заказов каждого клиента</summary>
    /// <returns>Строки отчёта, включая клиентов без заказов</returns>
    public List<CustomerSummary> GetReport() => customers.GetReport();

    /// <summary>Возвращает клиента с заказами и итогами по ним</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>История одного клиента</returns>
    public CustomerSummary GetHistory(int id) => customers.GetHistory(id);
}
