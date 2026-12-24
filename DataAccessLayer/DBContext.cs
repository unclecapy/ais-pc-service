using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer;

public class DBContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>();

    public static string ConnectionString
    {
        get
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string file = Environment.GetEnvironmentVariable("PC_DATABASE")
                          ?? Path.Combine(folder, "PcService.db");
            return new SqliteConnectionStringBuilder { DataSource = file }.ToString();
        }
    }

    /// <summary>Подключает SQLite к файлу рабочей или тестовой базы.</summary>
    /// <param name="options">Настройки контекста EF Core.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite(ConnectionString);

    /// <summary>Создаёт базу и таблицу заказов при первом запуске.</summary>
    public static void Initialize()
    {
        using var db = new DBContext();
        db.Database.EnsureCreated();
    }
}
