namespace BusinessLogic;

public interface IValidator<in T>
{
    /// <summary>Проверяет данные перед записью</summary>
    /// <param name="item">Проверяемая сущность</param>
    /// <exception cref="ArgumentException">Нарушено правило заполнения</exception>
    void Validate(T item);
}
