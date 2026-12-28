using Shared;
using static Terminal.Input;

namespace Terminal;

sealed class ConsoleCustomers : ICustomerView
{
    public event Action<ICustomerEditorView, int>? EditorCreated;
    public event Action<IOrderHistoryView, int>? HistoryCreated;
    public event Action<int>? DeleteRequested;
    public event Action? RefreshRequested;

    /// <summary>Открывает справочник и передаёт команды его презентеру</summary>
    public void Run()
    {
        ConsoleHistory? history = null;
        RefreshRequested?.Invoke();
        while (true)
        {
            Console.WriteLine("Клиенты: 1 Добавить  2 Изменить  3 Удалить  4 История заказов  0 К заказам");
            try
            {
                switch (Console.ReadLine())
                {
                    case null or "0": return;
                    case "1": Edit(0); break;
                    case "2": Edit(Id("Номер клиента")); break;
                    case "3":
                        int id = Id("Номер клиента");
                        if (Confirm($"Удалить клиента №{id}?")) DeleteRequested?.Invoke(id);
                        break;
                    case "4":
                        int customerId = Id("Номер клиента");
                        if (history?.CustomerId == customerId) history.Refresh();
                        else
                        {
                            history = new ConsoleHistory(customerId);
                            HistoryCreated?.Invoke(history, customerId);
                        }
                        break;
                    default: Console.WriteLine("Введите пункт меню от 0 до 4"); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }

    /// <summary>Открывает карточку и обновляет список после записи</summary>
    /// <param name="id">Номер клиента или ноль для нового</param>
    private void Edit(int id)
    {
        var editor = new ConsoleCustomerEditor();
        EditorCreated?.Invoke(editor, id);
        editor.Run();
        RefreshRequested?.Invoke();
    }

    /// <inheritdoc/>
    public void ShowCustomers(List<CustomerDto> rows)
    {
        foreach (var row in rows)
            Console.WriteLine($"№{row.ID} {row.Name} {row.Phone} | заказов: {row.OrderCount}, сумма: {row.TotalSpent} руб.");
    }
}

sealed class ConsoleCustomerEditor : ICustomerEditorView
{
    public event Action<string, string>? SaveRequested;

    /// <inheritdoc/>
    public void ShowCustomer(CustomerDto customer)
    {
        if (customer.ID != 0) Console.WriteLine(customer.Label);
    }

    /// <summary>Считывает новые данные клиента и запрашивает сохранение</summary>
    public void Run()
    {
        var card = CustomerFields();
        SaveRequested?.Invoke(card.Name, card.Phone);
    }

    /// <inheritdoc/>
    public void Accept(int id) => Console.WriteLine($"Сохранён клиент №{id}");
}

sealed class ConsoleHistory(int customerId) : IOrderHistoryView
{
    public event Action? RefreshRequested;

    public int CustomerId { get; } = customerId;

    /// <summary>Запрашивает свежие данные при повторном открытии той же истории</summary>
    public void Refresh() => RefreshRequested?.Invoke();

    /// <inheritdoc/>
    public void ShowHistory(CustomerDto customer, List<OrderDto> orders)
    {
        Console.WriteLine(customer.Label);
        if (orders.Count == 0) Console.WriteLine("Нет заказов");
        foreach (var order in orders) ConsoleView.Print(order);
    }
}
