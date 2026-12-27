using Shared;

namespace Forms;

public class OrderHistoryForm : Form, IOrderHistoryView
{
    private readonly Label summary = new() { AutoSize = true, Padding = new Padding(6) };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, RowHeadersVisible = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    public event Action? RefreshRequested;

    /// <summary>Создаёт окно просмотра заказов выбранного клиента</summary>
    public OrderHistoryForm()
    {
        ClientSize = new Size(780, 380);
        MinimumSize = new Size(590, 300);
        StartPosition = FormStartPosition.CenterParent;
        foreach (string title in new[] { "№", "CPU", "Плата", "Детали ₽", "Сборка ₽", "Итого ₽", "Сокеты" })
            grid.Columns.Add(title, title);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6) };
        var reload = new Button { Text = "Обновить", AutoSize = true };
        var close = new Button { Text = "Закрыть", AutoSize = true, DialogResult = DialogResult.Cancel };
        reload.Click += (_, _) =>
        {
            try { RefreshRequested?.Invoke(); }
            catch (ArgumentException error) { MessageBox.Show(this, error.Message); }
            catch (Exception) { MessageBox.Show(this, "Не удалось обновить историю заказов."); }
        };
        bar.Controls.AddRange([reload, close, summary]);
        Controls.Add(grid);
        Controls.Add(bar);
        CancelButton = close;
    }

    /// <summary>Выводит заказы и итоговую стоимость по клиенту</summary>
    /// <param name="customer">Клиент с рассчитанными итогами</param>
    /// <param name="orders">Его заказы</param>
    public void ShowHistory(CustomerDto customer, List<OrderDto> orders)
    {
        Text = $"История заказов — {customer.Label}";
        grid.Rows.Clear();
        foreach (var order in orders)
            grid.Rows.Add(order.ID, order.CpuSocket, order.BoardSocket, order.PartsCost,
                order.AssemblyFee, order.Total, order.Compatible ? "Совпадают" : "Разные");
        summary.Text = customer.OrderCount == 0 ? "У клиента пока нет заказов"
            : $"Заказов: {customer.OrderCount}     Сумма: {customer.TotalSpent:N0} ₽";
    }
}
