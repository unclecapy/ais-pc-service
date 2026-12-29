using Model;

namespace BusinessLogic;

public interface IOrderReader
{
    /// <summary>Загружает заказы по возрастанию номера</summary>
    List<Order> ReadAll();

    /// <summary>Ищет заказ по номеру, при отсутствии возвращает null</summary>
    Order? ReadById(int id);
}

public interface IOrderWriter
{
    /// <summary>Записывает новый заказ и присваивает ему номер</summary>
    /// <param name="order">Заказ с заполненными данными и нулевым номером</param>
    void Add(Order order);
    /// <summary>Сохраняет изменения существующего заказа</summary>
    /// <param name="order">Заказ с номером и новыми данными</param>
    void Update(Order order);
}

public interface ILogic : IOrderReader, IOrderWriter
{
    /// <summary>Удаляет заказ по номеру</summary>
    void Delete(int id);
}
