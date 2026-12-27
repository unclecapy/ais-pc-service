using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public interface IUnitOfWork
{
    /// <summary>Выполняет операции репозиториев в одной транзакции или отменяет их все</summary>
    /// <param name="action">Связанные изменения данных</param>
    void Execute(Action action);
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly Lock gate = new();
    private DBContext? current;

    /// <summary>Подготавливает схему один раз при создании единицы работы</summary>
    public UnitOfWork() => DBContext.Initialize();

    /// <summary>Открывает общий контекст и фиксирует изменения только после успешного выполнения всех действий</summary>
    /// <param name="action">Связанные изменения данных</param>
    public void Execute(Action action)
    {
        lock (gate)
        {
            if (current != null) throw new InvalidOperationException("Транзакция уже открыта");
            using var db = new DBContext();
            using var transaction = db.Database.BeginTransaction();
            current = db;
            try
            {
                action();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally { current = null; }
        }
    }

    /// <summary>Использует текущий контекст или создаёт короткоживущий контекст для отдельного запроса</summary>
    /// <typeparam name="T">Тип результата</typeparam>
    /// <param name="query">Запрос репозитория</param>
    /// <returns>Результат запроса</returns>
    internal T Use<T>(Func<DBContext, T> query)
    {
        lock (gate)
        {
            if (current != null) return query(current);
            using var db = new DBContext();
            return query(db);
        }
    }

    /// <summary>Выполняет запись через тот же контекст, что и чтение</summary>
    /// <param name="write">Операция репозитория</param>
    internal void Use(Action<DBContext> write) => Use(db => { write(db); return true; });
}
