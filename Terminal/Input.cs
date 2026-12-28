using Shared;

namespace Terminal;

static class Input
{
    /// <summary>Запрашивает подтверждение удаления</summary>
    /// <param name="question">Текст вопроса</param>
    /// <returns>Согласие пользователя</returns>
    public static bool Confirm(string question) =>
        Ask(question + " Введите да").Equals("да", StringComparison.OrdinalIgnoreCase);

    /// <summary>Считывает данные клиента</summary>
    /// <returns>Введённые имя и телефон</returns>
    public static CustomerDto CustomerFields() => new(0, Ask("Имя"), Ask("Телефон (можно пропустить)"));

    /// <summary>Запрашивает параметры сборки</summary>
    /// <returns>Карточка до привязки к клиенту</returns>
    public static OrderDto OrderFields() => new()
    {
        CpuSocket = Ask("Сокет процессора"),
        BoardSocket = Ask("Сокет платы"), PartsCost = Number("Детали, руб."),
        AssemblyFee = Number("Работа, руб.")
    };

    /// <summary>Показывает приглашение и считывает строку</summary>
    /// <param name="label">Название поля</param>
    /// <returns>Ответ без пробелов по краям</returns>
    static string Ask(string label)
    {
        Console.Write(label + ": ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    /// <summary>Проверяет номер существующей записи</summary>
    /// <param name="label">Название поля</param>
    /// <returns>Положительный номер</returns>
    public static int Id(string label)
    {
        int id = Number(label);
        return id > 0 ? id : throw new ArgumentException("Номер должен быть положительным");
    }

    /// <summary>Проверяет ввод целого числа</summary>
    /// <param name="label">Название числового поля</param>
    /// <returns>Введённое число</returns>
    public static int Number(string label) => int.TryParse(Ask(label), out int n)
        ? n : throw new ArgumentException("Введите целое число");
}
