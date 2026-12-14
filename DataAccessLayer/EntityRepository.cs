using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
{
    public EntityRepository() => DBContext.Initialize();

    public void Add(T item)
    {
        using var db = new DBContext();
        db.Add(item);
        db.SaveChanges();
    }

    public List<T> ReadAll()
    {
        using var db = new DBContext();
        return db.Set<T>().OrderBy(x => x.ID).ToList();
    }

    public T? ReadById(int id)
    {
        using var db = new DBContext();
        return db.Set<T>().Find(id);
    }

    public void Update(T item)
    {
        using var db = new DBContext();
        db.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new DBContext();
        var item = db.Set<T>().Find(id) ?? throw new ArgumentException("Нет такого заказа");
        db.Remove(item);
        db.SaveChanges();
    }
}
