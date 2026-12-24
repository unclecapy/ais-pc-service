using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer;

// Запросы соответствуют таблице заказов. Схему для обоих вариантов создаёт EF.
public class DapperRepository<T> : IRepository<T> where T : Order
{
    /// <summary>Проверяет наличие схемы SQLite перед первым обращением.</summary>
    public DapperRepository() => DBContext.Initialize();

    /// <summary>Записывает новый заказ и присваивает ему номер.</summary>
    /// <param name="item">Заказ с заполненными данными.</param>
    public void Add(T item)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        item.ID = db.ExecuteScalar<int>("""
            INSERT INTO Orders (Customer, CpuSocket, BoardSocket, PartsCost, AssemblyFee)
            VALUES (@Customer, @CpuSocket, @BoardSocket, @PartsCost, @AssemblyFee);
            SELECT last_insert_rowid();
            """, item);
    }

    /// <summary>Загружает заказы по возрастанию номера.</summary>
    /// <returns>Список заказов, пустой при отсутствии записей.</returns>
    public List<T> ReadAll()
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.Query<T>("SELECT * FROM Orders ORDER BY ID").ToList();
    }

    /// <summary>Ищет заказ по первичному ключу.</summary>
    /// <param name="id">Номер заказа.</param>
    /// <returns>Найденный заказ или null.</returns>
    public T? ReadById(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.QuerySingleOrDefault<T>("SELECT * FROM Orders WHERE ID = @id", new { id });
    }

    /// <summary>Сохраняет изменения существующего заказа.</summary>
    /// <param name="item">Заказ с номером и новыми данными.</param>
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

    /// <summary>Удаляет заказ по его номеру.</summary>
    /// <param name="id">Номер удаляемого заказа.</param>
    public void Delete(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        if (db.Execute("DELETE FROM Orders WHERE ID = @id", new { id }) == 0)
            throw new ArgumentException("Нет такого заказа");
    }
}
