using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer;

public class DBContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>Связывает заказы с клиентами и запрещает каскадное удаление заказов</summary>
    /// <param name="model">Конфигурация таблиц EF Core</param>
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Order>().HasOne(o => o.Customer).WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }

    public static string ConnectionString
    {
        get
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string file = Environment.GetEnvironmentVariable("PC_DATABASE")
                          ?? Path.Combine(folder, "PcService.db");
            return new SqliteConnectionStringBuilder { DataSource = file, ForeignKeys = true }.ToString();
        }
    }

    /// <summary>Подключает SQLite к файлу рабочей или тестовой базы</summary>
    /// <param name="options">Настройки контекста EF Core</param>
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite(ConnectionString);

    /// <summary>Создаёт таблицы или обновляет прежнюю базу заказов</summary>
    public static void Initialize()
    {
        using var db = new DBContext();
        if (!db.Database.EnsureCreated())
            CustomerMigration.Apply(ConnectionString);
    }
}
