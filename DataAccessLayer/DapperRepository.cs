using Dapper;
using Model;

namespace DataAccessLayer;

public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
{
    private readonly SqlQueries<T> sql;

    private readonly DapperUnitOfWork work;

    /// <summary>Подключает запросы к общему соединению и транзакции</summary>
    /// <param name="sql">Запросы к таблице сущности</param>
    /// <param name="work">Источник соединения и транзакции</param>
    internal DapperRepository(SqlQueries<T> sql, DapperUnitOfWork work)
    {
        this.sql = sql;
        this.work = work;
    }

    /// <summary>Добавляет новую сущность и присваивает ей идентификатор</summary>
    /// <param name="item">Новая сущность с нулевым идентификатором</param>
    /// <exception cref="ArgumentException">Идентификатор уже задан</exception>
    public void Add(T item) => work.Command((db, transaction) =>
    {
        if (item.ID != 0) throw new ArgumentException("Идентификатор уже задан");
        item.ID = db.ExecuteScalar<int>(sql.Insert, item, transaction);
    });

    /// <summary>Загружает сущности по возрастанию идентификатора</summary>
    /// <returns>Список сущностей или пустой список при отсутствии записей</returns>
    public List<T> ReadAll() => work.Query((db, transaction) =>
    {
        return db.Query<T>(sql.ReadAll, transaction: transaction).ToList();
    });

    /// <summary>Ищет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует</returns>
    public T? ReadById(int id) => work.Query((db, transaction) =>
    {
        return db.QuerySingleOrDefault<T>(sql.ReadById, new { id }, transaction);
    });

    /// <summary>Сохраняет изменения существующей сущности</summary>
    /// <param name="item">Сущность с идентификатором и новыми данными</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Update(T item) => work.Command((db, transaction) =>
    {
        if (item.ID <= 0 || db.Execute(sql.Update, item, transaction) == 0)
            throw new ArgumentException("Сущность не найдена");
    });

    /// <summary>Удаляет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Delete(int id) => work.Command((db, transaction) =>
    {
        if (db.Execute(sql.Delete, new { id }, transaction) == 0)
            throw new ArgumentException("Сущность не найдена");
    });
}
