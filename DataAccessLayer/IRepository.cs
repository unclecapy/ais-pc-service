using Model;

namespace DataAccessLayer;

/// <summary>Хранение сущностей с целочисленным идентификатором</summary>
/// <typeparam name="T">Тип сохраняемой сущности</typeparam>
/// <remarks>Изменения допустимы только внутри IUnitOfWork.Execute, иначе возникает InvalidOperationException</remarks>
public interface IRepository<T> where T : class, IDomainObject
{
    /// <summary>Добавляет новую сущность и присваивает ей идентификатор</summary>
    /// <param name="item">Новая сущность с нулевым идентификатором</param>
    /// <exception cref="ArgumentException">Идентификатор уже задан</exception>
    void Add(T item);

    /// <summary>Удаляет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    void Delete(int id);

    /// <summary>Загружает сущности по возрастанию идентификатора</summary>
    /// <returns>Список сущностей или пустой список при отсутствии записей</returns>
    List<T> ReadAll();

    /// <summary>Ищет сущность по идентификатору</summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует</returns>
    T? ReadById(int id);

    /// <summary>Сохраняет изменения существующей сущности</summary>
    /// <param name="item">Сущность с идентификатором и новыми данными</param>
    /// <exception cref="ArgumentException">Сущность не найдена</exception>
    void Update(T item);
}
