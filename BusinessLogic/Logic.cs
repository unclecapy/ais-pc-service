using Model;

namespace BusinessLogic;

public class Logic
{
    private readonly List<Order> orders = new();
    private int nextId = 1;

    public List<Order> ReadAll() => orders.ToList();
    public Order? ReadById(int id) => orders.Find(x => x.ID == id);

    public void Add(Order order)
    {
        Validate(order);
        order.ID = nextId++;
        orders.Add(order);
    }

    public void Update(Order order)
    {
        Validate(order);
        int index = orders.FindIndex(x => x.ID == order.ID);
        if (index < 0) throw new ArgumentException("Нет такого заказа");
        orders[index] = order;
    }

    public void Delete(int id)
    {
        if (orders.RemoveAll(x => x.ID == id) == 0)
            throw new ArgumentException("Нет такого заказа");
    }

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
