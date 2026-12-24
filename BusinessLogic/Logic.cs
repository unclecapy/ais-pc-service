using DataAccessLayer;
using Model;

namespace BusinessLogic;

public class Logic : ILogic
{
    private readonly IRepository<Order> orders;

    /// <summary>Принимает хранилище, выбранное в конфигурации приложения.</summary>
    /// <param name="orders">Репозиторий заказов.</param>
    public Logic(IRepository<Order> orders)
    {
        this.orders = orders;
    }

    public event Action? Changed;

    /// <summary>Загружает заказы по возрастанию номера.</summary>
    /// <returns>Список заказов, пустой при отсутствии записей.</returns>
    public List<Order> ReadAll() => orders.ReadAll();
    /// <summary>Ищет заказ по первичному ключу.</summary>
    /// <param name="id">Номер заказа.</param>
    /// <returns>Найденный заказ или null.</returns>
    public Order? ReadById(int id) => orders.ReadById(id);

    /// <summary>Записывает новый заказ и присваивает ему номер.</summary>
    /// <param name="order">Заказ с заполненными данными.</param>
    public void Add(Order order)
    {
        Validate(order);
        orders.Add(order);
        Changed?.Invoke();
    }

    /// <summary>Сохраняет изменения существующего заказа.</summary>
    /// <param name="order">Заказ с номером и новыми данными.</param>
    public void Update(Order order)
    {
        Validate(order);
        if (order.ID <= 0) throw new ArgumentException("Выберите заказ");
        orders.Update(order);
        Changed?.Invoke();
    }

    /// <summary>Удаляет заказ по его номеру.</summary>
    /// <param name="id">Номер удаляемого заказа.</param>
    public void Delete(int id)
    {
        orders.Delete(id);
        Changed?.Invoke();
    }

    /// <summary>Складывает стоимость комплектующих и работы без переполнения Int32.</summary>
    /// <param name="order">Заказ для расчёта.</param>
    /// <returns>Итоговая сумма в рублях.</returns>
    public long Total(Order order) => (long)order.PartsCost + order.AssemblyFee;

    /// <summary>Сравнивает обозначения сокетов без учёта регистра и крайних пробелов.</summary>
    /// <param name="order">Заказ с сокетами процессора и платы.</param>
    /// <returns>Истина, если обозначения совпадают.</returns>
    public bool Compatible(Order order) =>
        string.Equals(order.CpuSocket.Trim(), order.BoardSocket.Trim(),
                      StringComparison.OrdinalIgnoreCase);

    /// <summary>Отклоняет пустые обязательные поля и отрицательные цены.</summary>
    /// <param name="order">Проверяемый заказ.</param>
    private static void Validate(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.Customer) ||
            string.IsNullOrWhiteSpace(order.CpuSocket) ||
            string.IsNullOrWhiteSpace(order.BoardSocket))
            throw new ArgumentException("Заполните имя и оба сокета");
        if (order.PartsCost < 0 || order.AssemblyFee < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной");
    }
}
