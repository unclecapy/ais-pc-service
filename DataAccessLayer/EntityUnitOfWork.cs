using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public sealed class EntityUnitOfWork : UnitOfWork
{
    public override IRepository<Order> Orders { get; }
    public override IRepository<Customer> Customers { get; }

    /// <summary>Создаёт два репозитория с общим контекстом на время операции</summary>
    public EntityUnitOfWork()
    {
        Orders = new EntityRepository<Order>(this);
        Customers = new EntityRepository<Customer>(this);
    }

    /// <summary>Отправляет изменения в рамках открытой транзакции, чтобы получить номер до её фиксации</summary>
    /// <param name="change">Изменение состояния сущности</param>
    internal void Save(Action<DBContext> change) => Write(db =>
    {
        change(db);
        try { db.SaveChanges(); }
        catch (DbUpdateConcurrencyException error)
        {
            throw new ArgumentException("Сущность не найдена", error);
        }
        finally { db.ChangeTracker.Clear(); }
    });
}
