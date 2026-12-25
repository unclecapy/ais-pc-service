using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
{
    /// <summary>Проверяет наличие схемы SQLite перед первым обращением</summary>
    public EntityRepository() => DBContext.Initialize();

    /// <summary>Добавляет новую сущность и присваивает ей идентификатор</summary>
    /// <param name="item">Новая сущность с нулевым идентификатором</param>
    /// <exception cref="ArgumentException">Идентификатор уже задан</exception>
    public void Add(T item)
    {
        if (item.ID != 0) throw new ArgumentException("Идентификатор уже задан");
        using var db = new DBContext();
        db.Add(item);
        db.SaveChanges();
    }

    /// <summary>Загружает сущности по возрастанию идентификатора</summary>
    /// <returns>Список сущностей или пустой список при отсутствии записей</returns>
    public List<T> ReadAll()
    {
        using var db = new DBContext();
        return db.Set<T>().OrderBy(x => x.ID).ToList();
    }

    /// <summary>Ищет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует</returns>
    public T? ReadById(int id)
    {
        using var db = new DBContext();
        return db.Set<T>().Find(id);
    }

    /// <summary>Сохраняет изменения существующей сущности</summary>
    /// <param name="item">Сущность с идентификатором и новыми данными</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Update(T item)
    {
        using var db = new DBContext();
        if (item.ID == 0) throw new ArgumentException("Сущность не найдена");
        db.Update(item);
        try { db.SaveChanges(); }
        catch (DbUpdateConcurrencyException error)
        {
            throw new ArgumentException("Сущность не найдена", error);
        }
    }

    /// <summary>Удаляет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Delete(int id)
    {
        using var db = new DBContext();
        var item = db.Set<T>().Find(id) ?? throw new ArgumentException("Сущность не найдена");
        db.Remove(item);
        db.SaveChanges();
    }
}
