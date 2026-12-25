using Ninject;
using BusinessLogic;
using Model;

namespace Terminal;

static class Program
{
    /// <summary>Обрабатывает выбор пункта меню до команды выхода</summary>
    static void Main()
    {
        if (Console.IsInputRedirected) Console.InputEncoding = System.Text.Encoding.UTF8;
        if (Console.IsOutputRedirected) Console.OutputEncoding = System.Text.Encoding.UTF8;
        using var kernel = new StandardKernel(new SimpleConfigModule());
        var logic = kernel.Get<ILogic>();
        var customers = kernel.Get<ICustomerLogic>();
        while (true)
        {
            Console.WriteLine("Заказы: 1 Список  2 Создать  3 Изменить  4 Удалить  5 Найти  |  6 Клиенты  0 Выход");
            var choice = Console.ReadLine();
            if (choice is null or "0") break;
            try
            {
                switch (choice)
                {
                    case "1":
                        var names = customers.ReadAll().ToDictionary(c => c.ID, c => c.Name);
                        foreach (var item in logic.ReadAll()) Print(item, logic, names[item.CustomerId]);
                        break;
                    case "2": logic.Add(Input(customers)); break;
                    case "3": logic.Update(Input(customers, Number("Номер"))); break;
                    case "4":
                        int id = Number("Номер");
                        if (Ask($"Удалить заказ №{id}? Введите да").Equals("да", StringComparison.OrdinalIgnoreCase))
                            logic.Delete(id);
                        break;
                    case "5":
                        var order = logic.ReadById(Number("Номер"));
                        if (order == null) Console.WriteLine("Не найден");
                        else Print(order, logic, customers.ReadById(order.CustomerId)?.Name ?? "—");
                        break;
                    case "6": Customers(customers, logic); break;
                    default: Console.WriteLine("Введите пункт меню от 0 до 6."); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (Exception) { Console.WriteLine("Проверьте доступ к базе и повторите операцию."); }
        }
    }

    /// <summary>Печатает данные и результаты расчётов для одного заказа</summary>
    /// <param name="o">Заказ для вывода</param>
    /// <param name="logic">Служба расчёта</param>
    /// <param name="customer">Имя клиента</param>
    static void Print(Order o, IOrderList logic, string customer)
    {
        string result = logic.Compatible(o) ? "совпадают" : "различаются";
        Console.WriteLine($"№{o.ID} {customer} (клиент №{o.CustomerId}) | {o.CpuSocket}/{o.BoardSocket} ({result}) | {o.PartsCost} + {o.AssemblyFee} = {logic.Total(o)} руб.");
    }

    /// <summary>Показывает клиентов и выполняет операции со справочником</summary>
    /// <param name="customers">Служба работы с клиентами</param>
    /// <param name="logic">Расчёты и проверка совместимости для истории заказов</param>
    static void Customers(ICustomerLogic customers, IOrderList logic)
    {
        while (true)
        {
            foreach (var row in customers.GetReport())
                Console.WriteLine($"№{row.Customer.ID} {row.Customer.Name} {row.Customer.Phone} | заказов: {row.OrderCount}, сумма: {row.TotalSpent} руб.");
            Console.WriteLine("Клиенты: 1 Добавить  2 Изменить  3 Удалить  4 История заказов  0 К заказам");
            var choice = Console.ReadLine();
            if (choice is null or "0") return;
            try
            {
                if (choice == "1")
                    customers.Add(new Customer { Name = Ask("Имя"), Phone = Ask("Телефон (можно пропустить)") });
                else if (choice is "2" or "3" or "4")
                {
                    var c = customers.ReadById(Number("Номер клиента")) ?? throw new ArgumentException("Клиент не найден");
                    Console.WriteLine($"№{c.ID} {c.Name} {c.Phone}");
                    if (choice == "4")
                    {
                        var history = customers.GetOrders(c.ID);
                        if (history.Count == 0) Console.WriteLine("Нет заказов");
                        foreach (var order in history) Print(order, logic, c.Name);
                    }
                    if (choice == "2")
                    {
                        c.Name = Ask("Имя");
                        c.Phone = Ask("Телефон (можно пропустить)");
                        customers.Update(c);
                    }
                    if (choice == "3" && Ask("Удалить клиента? Введите да").Equals("да", StringComparison.OrdinalIgnoreCase))
                        customers.Delete(c.ID);
                }
                else Console.WriteLine("Введите пункт меню от 0 до 4");
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }

    /// <summary>Предлагает выбрать клиента и запрашивает сведения о заказе</summary>
    /// <param name="customers">Справочник клиентов</param>
    /// <param name="id">Номер заказа или ноль при создании</param>
    /// <returns>Заказ для сохранения</returns>
    static Order Input(ICustomerReader customers, int id = 0)
    {
        var list = customers.ReadAll();
        if (list.Count == 0) throw new ArgumentException("Сначала добавьте клиента в пункте 6");
        foreach (var c in list) Console.WriteLine($"№{c.ID} {c.Name} {c.Phone}");
        int customerId = Number("Номер клиента");
        if (!list.Any(c => c.ID == customerId)) throw new ArgumentException("Клиент не найден");
        return new Order
        {
            ID = id, CustomerId = customerId, CpuSocket = Ask("Сокет процессора"),
            BoardSocket = Ask("Сокет платы"), PartsCost = Number("Детали, руб."),
            AssemblyFee = Number("Работа, руб.")
        };
    }

    /// <summary>Показывает приглашение и считывает строку</summary>
    /// <param name="label">Название поля</param>
    /// <returns>Ответ без пробелов по краям</returns>
    static string Ask(string label)
    {
        Console.Write(label + ": ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    /// <summary>Проверяет ввод целого числа</summary>
    /// <param name="label">Название числового поля</param>
    /// <returns>Введённое число</returns>
    static int Number(string label) => int.TryParse(Ask(label), out int n)
        ? n : throw new ArgumentException("Введите целое число");
}
