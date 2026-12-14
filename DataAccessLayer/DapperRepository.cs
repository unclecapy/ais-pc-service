using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer;

// Запросы соответствуют таблице заказов. Схему для обоих вариантов создаёт EF.
public class DapperRepository<T> : IRepository<T> where T : Order
{
    public DapperRepository() => DBContext.Initialize();

    public void Add(T item)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        item.ID = db.ExecuteScalar<int>("""
            INSERT INTO Orders (Customer, CpuSocket, BoardSocket, PartsCost, AssemblyFee)
            VALUES (@Customer, @CpuSocket, @BoardSocket, @PartsCost, @AssemblyFee);
            SELECT last_insert_rowid();
            """, item);
    }

    public List<T> ReadAll()
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.Query<T>("SELECT * FROM Orders ORDER BY ID").ToList();
    }

    public T? ReadById(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.QuerySingleOrDefault<T>("SELECT * FROM Orders WHERE ID = @id", new { id });
    }

    public void Update(T item)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        int count = db.Execute("""
            UPDATE Orders SET Customer = @Customer, CpuSocket = @CpuSocket,
                BoardSocket = @BoardSocket, PartsCost = @PartsCost, AssemblyFee = @AssemblyFee
            WHERE ID = @ID
            """, item);
        if (count == 0) throw new ArgumentException("Нет такого заказа");
    }

    public void Delete(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        if (db.Execute("DELETE FROM Orders WHERE ID = @id", new { id }) == 0)
            throw new ArgumentException("Нет такого заказа");
    }
}
