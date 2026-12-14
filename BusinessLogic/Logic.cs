using DataAccessLayer;
using Model;

namespace BusinessLogic;

public class Logic
{
    private readonly IRepository<Order> orders =
        Environment.GetEnvironmentVariable("PC_STORE") == "dapper"
            ? new DapperRepository<Order>() : new EntityRepository<Order>();

    public List<Order> ReadAll() => orders.ReadAll();
    public Order? ReadById(int id) => orders.ReadById(id);

    public void Add(Order order)
    {
        Validate(order);
        orders.Add(order);
    }

    public void Update(Order order)
    {
        Validate(order);
        if (order.ID <= 0) throw new ArgumentException("Выберите заказ");
        orders.Update(order);
    }

    public void Delete(int id) => orders.Delete(id);

    public long Total(Order order) => (long)order.PartsCost + order.AssemblyFee;

    public bool Compatible(Order order) =>
        string.Equals(order.CpuSocket.Trim(), order.BoardSocket.Trim(),
                      StringComparison.OrdinalIgnoreCase);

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
