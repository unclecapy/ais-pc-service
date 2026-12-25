using Shared;

namespace Forms;

public class CustomersForm : Form, ICustomerView
{
    private readonly TextBox customerName = new() { Width = 200 };
    private readonly TextBox phone = new() { Width = 165 };
    private readonly Label title = new() { AutoSize = true, Padding = new Padding(0, 5, 6, 0) };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private int id;
    public event Action<CustomerDto>? SaveRequested;
    public event Action<int>? DeleteRequested;
    public event Action? RefreshRequested;

    /// <summary>Создаёт таблицу клиентов и поля для редактирования выбранной строки</summary>
    public CustomersForm()
    {
        Text = "Клиенты мастерской";
        ClientSize = new Size(800, 450);
        MinimumSize = new Size(570, 360);
        StartPosition = FormStartPosition.CenterParent;
        var fields = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };
        Controls.Add(grid);
        Controls.Add(fields);
        Controls.Add(actions);
        fields.Controls.AddRange([title, new Label { Text = "Имя", AutoSize = true }, customerName,
                                 new Label { Text = "Телефон", AutoSize = true }, phone]);
        foreach (var (property, label) in new[] { ("ID", "№"), ("Name", "Имя"), ("Phone", "Телефон"),
                                               ("OrderCount", "Заказов"), ("TotalSpent", "Сумма ₽") })
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = label });
        grid.SelectionChanged += (_, _) => SelectCustomer(grid.SelectedRows.Count == 0
            ? null : grid.SelectedRows[0].DataBoundItem as CustomerDto);
        AddButton(actions, "Новый клиент", () => { grid.ClearSelection(); SelectCustomer(null); customerName.Focus(); });
        AddButton(actions, "Сохранить", () => SaveRequested?.Invoke(new CustomerDto(id, customerName.Text, phone.Text)));
        AddButton(actions, "Удалить", () =>
        {
            if (id == 0) throw new ArgumentException("Выберите клиента");
            if (MessageBox.Show(this, $"Удалить клиента №{id}?", "Клиенты", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                DeleteRequested?.Invoke(id);
        });
        AddButton(actions, "Обновить", () => RefreshRequested?.Invoke());
        AddButton(actions, "К заказам", Close);
        Shown += (_, _) => Run(() => RefreshRequested?.Invoke());
    }

    /// <summary>Заменяет таблицу отчётом и очищает поля ввода</summary>
    /// <param name="rows">Строки клиентов</param>
    public void ShowCustomers(List<CustomerDto> rows)
    {
        grid.DataSource = rows;
        grid.ClearSelection();
        SelectCustomer(null);
    }

    /// <summary>Переносит выбранную карточку в поля редактора</summary>
    /// <param name="row">Клиент или null для добавления</param>
    private void SelectCustomer(CustomerDto? row)
    {
        id = row?.ID ?? 0;
        title.Text = id == 0 ? "Новый клиент" : $"Клиент №{id}";
        customerName.Text = row?.Name ?? "";
        phone.Text = row?.Phone ?? "";
    }

    /// <summary>Добавляет команду справочника</summary>
    /// <param name="bar">Панель кнопок</param>
    /// <param name="text">Надпись</param>
    /// <param name="action">Действие пользователя</param>
    private void AddButton(FlowLayoutPanel bar, string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(100, 32) };
        button.Click += (_, _) => Run(action);
        bar.Controls.Add(button);
    }

    /// <summary>Показывает причину отказа, сохраняя введённые данные</summary>
    /// <param name="action">Операция справочника</param>
    private void Run(Action action)
    {
        try { action(); }
        catch (ArgumentException error) { MessageBox.Show(this, error.Message); }
        catch (Exception) { MessageBox.Show(this, "Не удалось выполнить операцию. Обновите справочник."); }
    }
}
