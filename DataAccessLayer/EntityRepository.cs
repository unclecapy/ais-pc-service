using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
{
    private readonly UnitOfWork work;

    /// <summary>Подключает репозиторий к общей единице работы</summary>
    /// <param name="work">Источник контекста EF Core</param>
    public EntityRepository(UnitOfWork work) => this.work = work;

    /// <summary>Добавляет новую сущность и присваивает ей идентификатор</summary>
    /// <param name="item">Новая сущность с нулевым идентификатором</param>
    /// <exception cref="ArgumentException">Идентификатор уже задан</exception>
    public void Add(T item) => work.Use(db =>
    {
        if (item.ID != 0) throw new ArgumentException("Идентификатор уже задан");
        Save(db, item, EntityState.Added);
    });

    /// <summary>Загружает сущности по возрастанию идентификатора</summary>
    /// <returns>Список сущностей или пустой список при отсутствии записей</returns>
    public List<T> ReadAll() => work.Use(db =>
    {
        return db.Set<T>().AsNoTracking().OrderBy(x => x.ID).ToList();
    });

    /// <summary>Ищет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует</returns>
    public T? ReadById(int id) => work.Use(db =>
    {
        return db.Set<T>().AsNoTracking().SingleOrDefault(x => x.ID == id);
    });

    /// <summary>Сохраняет изменения существующей сущности</summary>
    /// <param name="item">Сущность с идентификатором и новыми данными</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Update(T item) => work.Use(db =>
    {
        if (item.ID <= 0) throw new ArgumentException("Сущность не найдена");
        Save(db, item, EntityState.Modified);
    });

    /// <summary>Удаляет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    public void Delete(int id) => work.Use(db =>
    {
        var item = db.Set<T>().Find(id) ?? throw new ArgumentException("Сущность не найдена");
        Save(db, item, EntityState.Deleted);
    });

    /// <summary>Отправляет изменение одной сущности в БД, сохраняя возможность отката общей транзакции</summary>
    /// <param name="db">Текущий контекст</param>
    /// <param name="item">Изменяемая сущность</param>
    /// <param name="state">Вид изменения</param>
    private static void Save(DBContext db, T item, EntityState state)
    {
        db.Entry(item).State = state;
        try { db.SaveChanges(); }
        catch (DbUpdateConcurrencyException error)
        {
            throw new ArgumentException("Сущность не найдена", error);
        }
        finally { db.Entry(item).State = EntityState.Detached; }
    }
}
