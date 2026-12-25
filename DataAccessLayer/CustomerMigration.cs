using Dapper;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer;

internal static class CustomerMigration
{
    /// <summary>Заменяет имена в старой таблице заказов ссылками на клиентов</summary>
    /// <param name="connectionString">Подключение к существующей базе SQLite</param>
    public static void Apply(string connectionString)
    {
        using var db = new SqliteConnection(connectionString);
        db.Open();
        const string legacy = "SELECT COUNT(*) FROM pragma_table_info('Orders') WHERE name = 'Customer'";
        if (db.ExecuteScalar<int>(legacy) == 0) return;

        var backup = new SqliteConnectionStringBuilder
        {
            DataSource = db.DataSource + $".before-customers-{Guid.NewGuid():N}.bak",
            Pooling = false
        };
        using (var copy = new SqliteConnection(backup.ToString()))
        {
            copy.Open();
            db.BackupDatabase(copy);
        }

        using var transaction = db.BeginTransaction();
        if (db.ExecuteScalar<int>(legacy, transaction: transaction) == 0) return;
        // В прежней схеме для сопоставления доступно только точное имя заказчика.
        db.Execute("""
            CREATE TABLE Customers (
                ID INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Phone TEXT NOT NULL);
            INSERT INTO Customers (Name, Phone)
                SELECT DISTINCT Customer, '' FROM Orders;
            CREATE TABLE NewOrders (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL REFERENCES Customers(ID) ON DELETE RESTRICT,
                CpuSocket TEXT NOT NULL, BoardSocket TEXT NOT NULL,
                PartsCost INTEGER NOT NULL, AssemblyFee INTEGER NOT NULL);
            INSERT INTO NewOrders (ID, CustomerId, CpuSocket, BoardSocket, PartsCost, AssemblyFee)
                SELECT o.ID, c.ID, o.CpuSocket, o.BoardSocket, o.PartsCost, o.AssemblyFee
                FROM Orders o JOIN Customers c ON c.Name = o.Customer;
            UPDATE sqlite_sequence SET seq = MAX(seq, COALESCE(
                (SELECT seq FROM sqlite_sequence WHERE name = 'Orders'), 0)) WHERE name = 'NewOrders';
            """, transaction: transaction);
        if (db.ExecuteScalar<int>("SELECT (SELECT COUNT(*) FROM Orders) - (SELECT COUNT(*) FROM NewOrders)",
                                  transaction: transaction) != 0)
            throw new InvalidOperationException("Не все заказы перенесены");
        db.Execute("""
            DROP TABLE Orders;
            ALTER TABLE NewOrders RENAME TO Orders;
            CREATE INDEX IX_Orders_CustomerId ON Orders(CustomerId);
            """, transaction: transaction);
        transaction.Commit();
    }
}
