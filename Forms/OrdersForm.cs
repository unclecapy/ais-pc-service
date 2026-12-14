using Shared;

namespace Forms;

public class OrdersForm : Form, IView
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
        AllowUserToAddRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public OrdersForm()
    {
        Text = "Мастерская • Заказы на сборку ПК";
        ClientSize = new Size(960, 460);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(6) };
        Controls.Add(grid);
        Controls.Add(bar);
        foreach (string title in new[] { "№", "Заказчик", "CPU", "Плата", "Детали ₽", "Сборка ₽", "Итого ₽", "Сокеты" })
            grid.Columns.Add(title, title);

        void Button(string text, Action action)
        {
            var button = new Button { Text = text, Width = 125, Height = 32 };
            button.Click += (_, _) => Run(action);
            bar.Controls.Add(button);
        }

        Button("Добавить", () => AddRequested?.Invoke());
        Button("Изменить", () => EditRequested?.Invoke(Selected()));
        Button("Удалить", () => DeleteRequested?.Invoke(Selected()));
        Button("Обновить", () => RefreshRequested?.Invoke());
        Shown += (_, _) => Run(() => RefreshRequested?.Invoke());
    }

    public event Action? RefreshRequested;
    public event Action? AddRequested;
    public event Action<int>? EditRequested;
    public event Action<int>? DeleteRequested;

    public OrderDto? Edit(OrderDto order)
    {
        using var editor = new Editor(order);
        return editor.ShowDialog(this) == DialogResult.OK ? editor.Result(order.ID) : null;
    }

    public void ShowOrders(IEnumerable<OrderDto> orders)
    {
        grid.Rows.Clear();
        foreach (var o in orders)
            grid.Rows.Add(o.ID, o.Customer, o.CpuSocket, o.BoardSocket,
                o.PartsCost, o.AssemblyFee, o.Total, o.Compatible ? "Совпадают" : "Разные");
    }

    private int Selected() => grid.CurrentRow?.Cells[0].Value is int id
        ? id : throw new ArgumentException("Выберите заказ");

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception error) { MessageBox.Show(this, error.Message); }
    }
}
