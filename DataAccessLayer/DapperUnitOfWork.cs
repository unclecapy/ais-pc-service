using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Model;

namespace DataAccessLayer;

public sealed class DapperUnitOfWork : UnitOfWork
{
    public override IRepository<Order> Orders { get; }
    public override IRepository<Customer> Customers { get; }

    /// <summary>Создаёт два репозитория с общим контекстом на время операции</summary>
    public DapperUnitOfWork()
    {
        Orders = new DapperRepository<Order>(OrderSql.Queries, this);
        Customers = new DapperRepository<Customer>(CustomerSql.Queries, this);
    }

    /// <summary>Передаёт запросу соединение и текущую транзакцию, если она открыта</summary>
    /// <typeparam name="T">Тип результата</typeparam>
    /// <param name="query">Чтение данных через Dapper</param>
    /// <returns>Результат запроса</returns>
    internal T Query<T>(Func<DbConnection, DbTransaction?, T> query) =>
        Use(db => query(db.Database.GetDbConnection(), db.Database.CurrentTransaction?.GetDbTransaction()));

    /// <summary>Выполняет команду записи в общей транзакции</summary>
    /// <param name="command">Изменение данных через Dapper</param>
    internal void Command(Action<DbConnection, DbTransaction> command) =>
        Write(db => command(db.Database.GetDbConnection(), db.Database.CurrentTransaction!.GetDbTransaction()));
}
