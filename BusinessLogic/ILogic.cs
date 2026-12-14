using Model;

namespace BusinessLogic;

public interface IOrderReader
{
    List<Order> ReadAll();
    Order? ReadById(int id);
}

public interface IOrderWriter
{
    void Add(Order order);
    void Update(Order order);
    void Delete(int id);
}

public interface ILogic : IOrderReader, IOrderWriter
{
    event Action? Changed;
    long Total(Order order);
    bool Compatible(Order order);
}
