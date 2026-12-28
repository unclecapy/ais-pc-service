using Shared;
using static Terminal.Input;

namespace Terminal;

public sealed class ConsoleView : IConsoleView
{
    public event Action<IEditorView>? EditorCreated;
    public event Action<ICustomerView>? CustomersRequested;
    public event Action? RefreshRequested;
    public event Action? AddRequested;
    public event Action<int>? EditRequested;
    public event Action<int>? DeleteRequested;
    public event Action<int>? FindRequested;
    public event Action<CustomerDto, OrderDto>? RegistrationRequested;

    /// <summary>Преобразует выбор пользователя в события представления</summary>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("Заказы: 1 Список  2 Создать  3 Изменить  4 Удалить  5 Найти  |  6 Клиенты  7 Клиент с первым заказом  0 Выход");
            try
            {
                switch (Console.ReadLine())
                {
                    case null or "0": return;
                    case "1": RefreshRequested?.Invoke(); break;
                    case "2": AddRequested?.Invoke(); break;
                    case "3": EditRequested?.Invoke(Id("Номер")); break;
                    case "4":
                        int id = Id("Номер");
                        if (Confirm($"Удалить заказ №{id}?")) DeleteRequested?.Invoke(id);
                        break;
                    case "5": FindRequested?.Invoke(Id("Номер")); break;
                    case "6":
                        var customers = new ConsoleCustomers();
                        CustomersRequested?.Invoke(customers);
                        customers.Run();
                        break;
                    case "7": RegistrationRequested?.Invoke(CustomerFields(), OrderFields()); break;
                    default: ShowMessage("Введите пункт меню от 0 до 7"); break;
                }
            }
            catch (ArgumentException error) { ShowMessage(error.Message); }
            catch (Exception error) { ShowMessage("Ошибка операции: " + error.Message); }
        }
    }

    /// <inheritdoc/>
    public void ShowMessage(string message) => Console.WriteLine(message);

    /// <summary>Показывает справочник и открывает редактор заказа</summary>
    /// <param name="order">Исходная карточка</param>
    /// <param name="customers">Доступные клиенты</param>
    public void Edit(OrderDto order, List<CustomerDto> customers)
    {
        foreach (var c in customers) Console.WriteLine(c.Label);
        int customerId = Id("Номер клиента");
        if (!customers.Any(c => c.ID == customerId)) throw new ArgumentException("Клиент не найден");
        var editor = new ConsoleOrderEditor();
        EditorCreated?.Invoke(editor);
        editor.Run(order.ID, customerId);
    }

    /// <inheritdoc/>
    public void ShowOrders(IEnumerable<OrderDto> orders)
    {
        foreach (var order in orders) Print(order);
    }

    /// <summary>Выводит готовую строку заказа с результатами расчётов</summary>
    /// <param name="o">Строка заказа</param>
    internal static void Print(OrderDto o)
    {
        string result = o.Compatible ? "совпадают" : "различаются";
        Console.WriteLine($"№{o.ID} {o.Customer} (клиент №{o.CustomerId}) | {o.CpuSocket}/{o.BoardSocket} ({result}) | {o.PartsCost} + {o.AssemblyFee} = {o.Total} руб.");
    }
}

sealed class ConsoleOrderEditor : IEditorView
{
    public event Action<OrderDto>? SaveRequested;

    /// <summary>Передаёт введённую карточку презентеру редактора</summary>
    /// <param name="id">Номер заказа или ноль для нового</param>
    /// <param name="customerId">Выбранный клиент</param>
    public void Run(int id, int customerId)
    {
        var order = OrderFields();
        order.ID = id;
        order.CustomerId = customerId;
        SaveRequested?.Invoke(order);
    }

    /// <inheritdoc/>
    public void Accept() => Console.WriteLine("Заказ сохранён");
}
