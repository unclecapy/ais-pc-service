using DataAccessLayer;
using Model;

namespace BusinessLogic;

public class CustomerLogic : ICustomerLogic
{
    private readonly IRepository<Customer> customers;
    private readonly IOrderReader orders;

    /// <summary>Принимает хранилище клиентов и доступ к заказам только для чтения</summary>
    /// <param name="customers">Репозиторий клиентов</param>
    /// <param name="orders">Служба чтения и расчёта заказов</param>
    public CustomerLogic(IRepository<Customer> customers, IOrderReader orders)
    {
        this.customers = customers;
        this.orders = orders;
    }

    /// <summary>Загружает справочник клиентов</summary>
    /// <returns>Клиенты по возрастанию номера</returns>
    public List<Customer> ReadAll() => customers.ReadAll();

    /// <summary>Ищет клиента по номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Найденный клиент или null</returns>
    public Customer? ReadById(int id) => customers.ReadById(id);

    /// <summary>Добавляет клиента и присваивает ему номер</summary>
    /// <param name="customer">Новая карточка</param>
    public void Add(Customer customer)
    {
        Validate(customer);
        customers.Add(customer);
    }

    /// <summary>Меняет контактные данные без изменения связанных заказов</summary>
    /// <param name="customer">Карточка с номером клиента</param>
    public void Update(Customer customer)
    {
        Validate(customer);
        customers.Update(customer);
    }

    /// <summary>Собирает историю заказов одного клиента по его номеру</summary>
    /// <param name="id">Номер клиента</param>
    /// <returns>Заказы клиента по возрастанию номера</returns>
    public List<Order> GetOrders(int id) =>
        orders.ReadAll().Where(o => o.CustomerId == id).ToList();

    /// <summary>Удаляет клиента без заказов</summary>
    /// <param name="id">Номер клиента</param>
    public void Delete(int id)
    {
        if (GetOrders(id).Count > 0)
            throw new ArgumentException("У клиента есть заказы. Сначала перенесите их другому клиенту или удалите.");
        customers.Delete(id);
    }

    /// <summary>Группирует заказы по номеру клиента, включая в отчёт и клиентов без заказов</summary>
    /// <returns>Количество заказов и их общая стоимость по каждому клиенту</returns>
    public List<CustomerSummary> GetReport()
    {
        var history = orders.ReadAll().ToLookup(o => o.CustomerId);
        return customers.ReadAll().Select(c => new CustomerSummary(
            c, history[c.ID].Count(), history[c.ID].Sum(orders.Total))).ToList();
    }

    /// <summary>Проверяет имя и необязательный номер телефона</summary>
    /// <param name="customer">Введённые контактные данные</param>
    private static void Validate(Customer customer)
    {
        customer.Name = customer.Name.Trim();
        customer.Phone = customer.Phone.Trim();
        if (customer.Name.Length == 0) throw new ArgumentException("Укажите имя клиента");
        if (customer.Phone.Length > 0 && (customer.Phone.Count(char.IsDigit) is < 7 or > 15 ||
            customer.Phone.Any(c => !char.IsDigit(c) && !"+() -".Contains(c))))
            throw new ArgumentException("Телефон должен содержать от 7 до 15 цифр");
    }
}
