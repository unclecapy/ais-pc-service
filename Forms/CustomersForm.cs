using Shared;

namespace Forms;

public class CustomersForm : Form, ICustomerView
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public event Action<ICustomerEditorView, int>? EditorCreated;
    public event Action<IOrderHistoryView, int>? HistoryCreated;
    public event Action<int>? DeleteRequested;
    public event Action? RefreshRequested;

    /// <summary>Создаёт таблицу клиентов и команды справочника</summary>
    public CustomersForm()
    {
        Text = "Клиенты мастерской";
        ClientSize = new Size(800, 450);
        MinimumSize = new Size(570, 360);
        StartPosition = FormStartPosition.CenterParent;
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };
        Controls.Add(grid);
        Controls.Add(actions);
        foreach (var (property, label) in new[] { ("ID", "№"), ("Name", "Имя"), ("Phone", "Телефон"),
                                               ("OrderCount", "Заказов"), ("TotalSpent", "Сумма ₽") })
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = label });
        AddButton(actions, "Новый клиент", () => Edit(0));
        AddButton(actions, "Изменить", () => Edit(Selected()));
        AddButton(actions, "История заказов", () =>
        {
            int id = Selected();
            using var history = new OrderHistoryForm();
            HistoryCreated?.Invoke(history, id);
            history.ShowDialog(this);
        });
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Run(() => Edit(Selected())); };
        AddButton(actions, "Удалить", () =>
        {
            int id = Selected();
            if (MessageBox.Show(this, $"Удалить клиента №{id}?", "Клиенты", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                DeleteRequested?.Invoke(id);
        });
        AddButton(actions, "Обновить", () => RefreshRequested?.Invoke());
        AddButton(actions, "К заказам", Close);
        Shown += (_, _) => Run(() => RefreshRequested?.Invoke());
    }

    /// <summary>Определяет клиента по выделенной строке</summary>
    /// <returns>Номер клиента</returns>
    private int Selected() => grid.CurrentRow?.DataBoundItem is CustomerDto row
        ? row.ID : throw new ArgumentException("Выберите клиента");

    /// <summary>Открывает карточку и выделяет сохранённого клиента</summary>
    /// <param name="id">Номер клиента или ноль для нового</param>
    private void Edit(int id)
    {
        using var editor = new CustomerEditor();
        EditorCreated?.Invoke(editor, id);
        if (editor.ShowDialog(this) != DialogResult.OK) return;
        RefreshRequested?.Invoke();
        foreach (DataGridViewRow row in grid.Rows)
            if (row.DataBoundItem is CustomerDto item && item.ID == editor.SavedId)
                grid.CurrentCell = row.Cells[0];
    }

    /// <summary>Показывает обновлённый справочник</summary>
    /// <param name="rows">Клиенты и итоги заказов</param>
    public void ShowCustomers(List<CustomerDto> rows) => grid.DataSource = rows;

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
