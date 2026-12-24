using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
{
    /// <summary>Проверяет наличие схемы SQLite перед первым обращением.</summary>
    public EntityRepository() => DBContext.Initialize();

    /// <summary>Записывает новый заказ и присваивает ему номер.</summary>
    /// <param name="item">Заказ с заполненными данными.</param>
    public void Add(T item)
    {
        using var db = new DBContext();
        db.Add(item);
        db.SaveChanges();
    }

    /// <summary>Загружает заказы по возрастанию номера.</summary>
    /// <returns>Список заказов, пустой при отсутствии записей.</returns>
    public List<T> ReadAll()
    {
        using var db = new DBContext();
        return db.Set<T>().OrderBy(x => x.ID).ToList();
    }

    /// <summary>Ищет заказ по первичному ключу.</summary>
    /// <param name="id">Номер заказа.</param>
    /// <returns>Найденный заказ или null.</returns>
    public T? ReadById(int id)
    {
        using var db = new DBContext();
        return db.Set<T>().Find(id);
    }

    /// <summary>Сохраняет изменения существующего заказа.</summary>
    /// <param name="item">Заказ с номером и новыми данными.</param>
    public void Update(T item)
    {
        using var db = new DBContext();
        if (item.ID <= 0) throw new ArgumentException("Нет такого заказа");
        db.Update(item);
        try { db.SaveChanges(); }
        catch (DbUpdateConcurrencyException error)
        {
            throw new ArgumentException("Нет такого заказа", error);
        }
    }

    /// <summary>Удаляет заказ по его номеру.</summary>
    /// <param name="id">Номер удаляемого заказа.</param>
    public void Delete(int id)
    {
        using var db = new DBContext();
        var item = db.Set<T>().Find(id) ?? throw new ArgumentException("Нет такого заказа");
        db.Remove(item);
        db.SaveChanges();
    }
}
