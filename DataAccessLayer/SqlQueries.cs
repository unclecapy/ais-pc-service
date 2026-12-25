using Model;

namespace DataAccessLayer;

/// <summary>Параметризованные запросы для одной сущности, вставка возвращает новый ID</summary>
/// <typeparam name="T">Тип сущности, для которой написаны запросы</typeparam>
public sealed record SqlQueries<T>(string Insert, string ReadAll, string ReadById,
                                   string Update, string Delete) where T : class, IDomainObject;

public static class OrderSql
{
    public static SqlQueries<Order> Queries { get; } = new(
        Insert: """
            INSERT INTO Orders (Customer, CpuSocket, BoardSocket, PartsCost, AssemblyFee)
            VALUES (@Customer, @CpuSocket, @BoardSocket, @PartsCost, @AssemblyFee);
            SELECT last_insert_rowid();
            """,
        ReadAll: "SELECT * FROM Orders ORDER BY ID",
        ReadById: "SELECT * FROM Orders WHERE ID = @id",
        Update: """
            UPDATE Orders SET Customer = @Customer, CpuSocket = @CpuSocket,
                BoardSocket = @BoardSocket, PartsCost = @PartsCost, AssemblyFee = @AssemblyFee
            WHERE ID = @ID
            """,
        Delete: "DELETE FROM Orders WHERE ID = @id");
}
