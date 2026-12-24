using Model;

namespace DataAccessLayer;

public interface IRepository<T> where T : IDomainObject
{
    /// <summary>Записывает новый заказ и присваивает ему номер.</summary>
    /// <param name="item">Заказ с заполненными данными.</param>
    void Add(T item);
    /// <summary>Удаляет заказ по его номеру.</summary>
    /// <param name="id">Номер удаляемого заказа.</param>
    void Delete(int id);
    /// <summary>Загружает заказы по возрастанию номера.</summary>
    /// <returns>Список заказов, пустой при отсутствии записей.</returns>
    List<T> ReadAll();
    /// <summary>Ищет заказ по первичному ключу.</summary>
    /// <param name="id">Номер заказа.</param>
    /// <returns>Найденный заказ или null.</returns>
    T? ReadById(int id);
    /// <summary>Сохраняет изменения существующего заказа.</summary>
    /// <param name="item">Заказ с номером и новыми данными.</param>
    void Update(T item);
}
