using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer;

public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
{
    private readonly SqlQueries<T> sql;

    /// <summary>Принимает запросы для сущности и проверяет наличие схемы SQLite</summary>
    /// <param name="sql">Запросы к таблице сущности</param>
    public DapperRepository(SqlQueries<T> sql)
    {
        this.sql = sql;
        DBContext.Initialize();
    }

    /// <summary>Добавляет новую сущность и присваивает ей идентификатор</summary>
    /// <param name="item">Новая сущность с нулевым идентификатором</param>
    /// <exception cref="ArgumentException">Идентификатор уже задан</exception>
    public void Add(T item)
    {
        if (item.ID != 0) throw new ArgumentException("Идентификатор уже задан");
        using var db = new SqliteConnection(DBContext.ConnectionString);
        item.ID = db.ExecuteScalar<int>(sql.Insert, item);
    }

    /// <summary>Загружает сущности по возрастанию идентификатора</summary>
    /// <returns>Список сущностей или пустой список при отсутствии записей</returns>
    public List<T> ReadAll()
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.Query<T>(sql.ReadAll).ToList();
    }

    /// <summary>Ищет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует</returns>
    public T? ReadById(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        return db.QuerySingleOrDefault<T>(sql.ReadById, new { id });
    }

    /// <summary>Сохраняет изменения существующей сущности</summary>
    /// <param name="item">Сущность с идентификатором и новыми данными</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Update(T item)
    {
        if (item.ID == 0) throw new ArgumentException("Сущность не найдена");
        using var db = new SqliteConnection(DBContext.ConnectionString);
        int count = db.Execute(sql.Update, item);
        if (count == 0) throw new ArgumentException("Сущность не найдена");
    }

    /// <summary>Удаляет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Delete(int id)
    {
        using var db = new SqliteConnection(DBContext.ConnectionString);
        if (db.Execute(sql.Delete, new { id }) == 0)
            throw new ArgumentException("Сущность не найдена");
    }
}
