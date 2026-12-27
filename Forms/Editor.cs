using Shared;

namespace Forms;

public class Editor : Form, IEditorView
{
    public event Action<OrderDto>? SaveRequested;
    private readonly ComboBox customer = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cpu = new(), board = new();
    private readonly NumericUpDown parts = new() { Maximum = int.MaxValue };
    private readonly NumericUpDown fee = new() { Maximum = int.MaxValue };

    /// <summary>Заполняет поля редактора данными заказа</summary>
    /// <param name="order">Исходная карточка</param>
    /// <param name="customers">Доступные клиенты</param>
    public Editor(OrderDto order, List<CustomerDto> customers)
    {
        Text = order.ID == 0 ? "Новый заказ" : $"Заказ №{order.ID}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 340);
        MinimumSize = new Size(420, 340);
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(12), AutoScroll = true,
            ColumnCount = 2, RowCount = 7
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(fields);
        cpu.Items.AddRange(SocketOptions.Values.ToArray());
        board.Items.AddRange(SocketOptions.Values.ToArray());
        customer.DisplayMember = nameof(CustomerDto.Label);
        customer.Items.AddRange(customers.ToArray());
        customer.SelectedIndex = customers.FindIndex(c => c.ID == order.CustomerId);
        cpu.Text = order.CpuSocket;
        board.Text = order.BoardSocket;
        parts.Value = order.PartsCost;
        fee.Value = order.AssemblyFee;

        Field(fields, 0, "Заказчик", customer);
        Field(fields, 1, "Сокет процессора", cpu);
        Field(fields, 2, "Сокет платы", board);
        Field(fields, 3, "Детали, руб.", parts);
        Field(fields, 4, "Сборка, руб.", fee);
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var hint = new Label { AutoSize = true, Text = "Сокет можно выбрать или ввести вручную." };
        fields.Controls.Add(hint, 0, 5);
        fields.SetColumnSpan(hint, 2);
        var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
        var save = new Button { Text = "Сохранить", AutoSize = true };
        save.Click += (_, _) =>
        {
            try { SaveRequested?.Invoke(Result(order.ID)); }
            catch (ArgumentException error) { MessageBox.Show(this, error.Message); }
            catch (Exception) { MessageBox.Show(this, "Заказ не сохранён. Проверьте доступ к базе."); }
        };
        fields.Controls.Add(cancel, 0, 6);
        fields.Controls.Add(save, 1, 6);
        AcceptButton = save;
        CancelButton = cancel;
    }

    /// <summary>Завершает диалог после подтверждения презентером</summary>
    public void Accept() => DialogResult = DialogResult.OK;

    /// <summary>Размещает подпись и поле в одной строке редактора</summary>
    /// <param name="fields">Таблица элементов</param>
    /// <param name="row">Номер строки</param>
    /// <param name="title">Подпись поля</param>
    /// <param name="input">Элемент ввода</param>
    private static void Field(TableLayoutPanel fields, int row, string title, Control input)
    {
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        fields.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fields.Controls.Add(input, 1, row);
    }

    /// <summary>Собирает новую карточку из значений полей</summary>
    /// <param name="id">Номер заказа или ноль при создании</param>
    /// <returns>Копия данных для передачи презентеру</returns>
    public OrderDto Result(int id) => new()
    {
        ID = id, CustomerId = (customer.SelectedItem as CustomerDto)?.ID ?? 0, CpuSocket = cpu.Text.Trim(),
        BoardSocket = board.Text.Trim(), PartsCost = (int)parts.Value, AssemblyFee = (int)fee.Value
    };
}
