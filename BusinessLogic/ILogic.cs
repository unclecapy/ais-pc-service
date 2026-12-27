using Model;

namespace BusinessLogic;

public interface IOrderReader
{
    /// <summary>Загружает заказы по возрастанию номера</summary>
    /// <returns>Список заказов, пустой при отсутствии записей</returns>
    List<Order> ReadAll();
    /// <summary>Ищет заказ по первичному ключу</summary>
    /// <param name="id">Номер заказа</param>
    /// <returns>Найденный заказ или null</returns>
    Order? ReadById(int id);
    /// <summary>Складывает стоимость комплектующих и работы без переполнения Int32</summary>
    /// <param name="order">Заказ для расчёта</param>
    /// <returns>Итоговая сумма в рублях</returns>
    long Total(Order order);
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

public interface IOrderOperations : IOrderReader
{
    /// <summary>Удаляет заказ по его номеру</summary>
    /// <param name="id">Номер удаляемого заказа</param>
    void Delete(int id);

    /// <summary>Сравнивает обозначения сокетов без учёта регистра и крайних пробелов</summary>
    /// <param name="order">Заказ с сокетами процессора и платы</param>
    /// <returns>Истина, если обозначения совпадают</returns>
    bool Compatible(Order order);
}

public interface IOrderList : IOrderOperations
{
    event Action? Changed;
}

public interface ILogic : IOrderOperations, IOrderWriter
{
}
