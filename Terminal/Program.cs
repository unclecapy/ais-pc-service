using Ninject;
using BusinessLogic;
using Model;

namespace Terminal;

static class Program
{
    /// <summary>Обрабатывает выбор пункта меню до команды выхода.</summary>
    static void Main()
    {
        if (Console.IsInputRedirected) Console.InputEncoding = System.Text.Encoding.UTF8;
        if (Console.IsOutputRedirected) Console.OutputEncoding = System.Text.Encoding.UTF8;
        using var kernel = new StandardKernel(new SimpleConfigModule());
        var logic = kernel.Get<ILogic>();
        while (true)
        {
            Console.WriteLine("1 Список   2 Создать   3 Изменить   4 Удалить   5 Найти   0 Выход");
            var choice = Console.ReadLine();
            if (choice is null or "0") break;
            try
            {
                switch (choice)
                {
                    case "1":
                        foreach (var item in logic.ReadAll()) Print(item, logic);
                        break;
                    case "2": logic.Add(Input()); break;
                    case "3": logic.Update(Input(Number("Номер"))); break;
                    case "4":
                        int id = Number("Номер");
                        if (Ask($"Удалить заказ №{id}? Введите да").Equals("да", StringComparison.OrdinalIgnoreCase))
                            logic.Delete(id);
                        break;
                    case "5":
                        var order = logic.ReadById(Number("Номер"));
                        if (order == null) Console.WriteLine("Не найден");
                        else Print(order, logic);
                        break;
                    default: Console.WriteLine("Введите пункт меню от 0 до 5."); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (Exception) { Console.WriteLine("Проверьте доступ к базе и повторите операцию."); }
        }
    }

    /// <summary>Печатает данные и результаты расчётов для одного заказа.</summary>
    /// <param name="o">Заказ для вывода.</param>
    /// <param name="logic">Служба расчёта.</param>
    static void Print(Order o, ILogic logic)
    {
        string result = logic.Compatible(o) ? "совпадают" : "различаются";
        Console.WriteLine($"№{o.ID} {o.Customer} | {o.CpuSocket}/{o.BoardSocket} ({result}) | {o.PartsCost} + {o.AssemblyFee} = {logic.Total(o)} руб.");
    }

    /// <summary>Последовательно запрашивает сведения о заказе.</summary>
    /// <param name="id">Номер заказа или ноль для нового.</param>
    /// <returns>Заказ с введёнными данными.</returns>
    static Order Input(int id = 0) => new()
    {
        ID = id, Customer = Ask("Заказчик"), CpuSocket = Ask("Сокет процессора"),
        BoardSocket = Ask("Сокет платы"), PartsCost = Number("Детали, руб."),
        AssemblyFee = Number("Работа, руб.")
    };

    /// <summary>Показывает приглашение и считывает строку.</summary>
    /// <param name="label">Название поля.</param>
    /// <returns>Ответ без пробелов по краям.</returns>
    static string Ask(string label)
    {
        Console.Write(label + ": ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    /// <summary>Проверяет ввод целого числа.</summary>
    /// <param name="label">Название числового поля.</param>
    /// <returns>Введённое число.</returns>
    static int Number(string label) => int.TryParse(Ask(label), out int n)
        ? n : throw new ArgumentException("Введите целое число");
}
