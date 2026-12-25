using Shared;

namespace Forms;

public class OrdersForm : Form, IView
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    /// <summary>Создаёт таблицу и связывает кнопки с событиями представления</summary>
    public OrdersForm()
    {
        Text = "Мастерская • Заказы на сборку ПК";
        ClientSize = new Size(960, 460);
        MinimumSize = new Size(680, 320);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        Controls.Add(grid);
        Controls.Add(bar);
        foreach (string title in new[] { "№", "Заказчик", "CPU", "Плата", "Детали ₽", "Сборка ₽", "Итого ₽", "Сокеты" })
            grid.Columns.Add(title, title);

        AddButton(bar, "Клиенты", () =>
        {
            using var window = new CustomersForm();
            CustomersRequested?.Invoke(window);
            window.ShowDialog(this);
            RefreshRequested?.Invoke();
        });
        AddButton(bar, "Добавить", () => AddRequested?.Invoke());
        AddButton(bar, "Изменить", () => EditRequested?.Invoke(Selected()));
        AddButton(bar, "Удалить", () =>
        {
            int id = Selected();
            if (MessageBox.Show(this, $"Удалить заказ №{id}?", "Удаление заказа",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                DeleteRequested?.Invoke(id);
        });
        AddButton(bar, "Обновить", () => RefreshRequested?.Invoke());
        Shown += (_, _) => Run(() => RefreshRequested?.Invoke());
    }

    /// <summary>Добавляет кнопку и обрабатывает ошибки её команды</summary>
    /// <param name="bar">Панель действий</param>
    /// <param name="text">Надпись на кнопке</param>
    /// <param name="action">Команда по нажатию</param>
    private void AddButton(FlowLayoutPanel bar, string text, Action action)
    {
        var button = new Button { Text = text, MinimumSize = new Size(125, 32), AutoSize = true };
        button.Click += (_, _) => Run(action);
        bar.Controls.Add(button);
    }

    public event Action<ICustomerView>? CustomersRequested;
    public event Action? RefreshRequested;
    public event Action? AddRequested;
    public event Action<int>? EditRequested;
    public event Action<int>? DeleteRequested;

    /// <summary>Открывает карточку для ввода данных</summary>
    /// <param name="order">Начальные значения полей</param>
    /// <param name="customers">Варианты выбора заказчика</param>
    /// <returns>Заполненная карточка или null при отмене</returns>
    public OrderDto? Edit(OrderDto order, List<CustomerDto> customers)
    {
        using var editor = new Editor(order, customers);
        return editor.ShowDialog(this) == DialogResult.OK ? editor.Result(order.ID) : null;
    }

    /// <summary>Заменяет строки таблицы переданными заказами</summary>
    /// <param name="orders">Заказы с рассчитанными итогами</param>
    public void ShowOrders(IEnumerable<OrderDto> orders)
    {
        grid.Rows.Clear();
        foreach (var o in orders)
            grid.Rows.Add(o.ID, $"№{o.CustomerId} · {o.Customer}", o.CpuSocket, o.BoardSocket,
                o.PartsCost, o.AssemblyFee, o.Total, o.Compatible ? "Совпадают" : "Разные");
    }

    /// <summary>Проверяет наличие выбранной строки</summary>
    /// <returns>Номер заказа из первой ячейки</returns>
    private int Selected() => grid.CurrentRow?.Cells[0].Value is int id
        ? id : throw new ArgumentException("Выберите заказ");

    /// <summary>Выполняет действие формы и выводит сообщение при ошибке</summary>
    /// <param name="action">Действие пользователя</param>
    private void Run(Action action)
    {
        try { action(); }
        catch (ArgumentException error) { MessageBox.Show(this, error.Message); }
        catch (Exception) { MessageBox.Show(this, "Не удалось выполнить операцию. Проверьте доступ к базе и обновите список."); }
    }
}
