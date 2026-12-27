using Shared;

namespace Forms;

public class CustomerEditor : Form, ICustomerEditorView
{
    private readonly TextBox customerName = new() { Dock = DockStyle.Fill };
    private readonly TextBox phone = new() { Dock = DockStyle.Fill };
    public int SavedId { get; private set; }
    public event Action<string, string>? SaveRequested;

    /// <summary>Создаёт диалог редактирования контактных данных</summary>
    public CustomerEditor()
    {
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        var fields = new TableLayoutPanel { AutoSize = true, Padding = new Padding(12), ColumnCount = 2 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290));
        fields.Controls.Add(new Label { Text = "Имя", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        fields.Controls.Add(customerName, 1, 0);
        fields.Controls.Add(new Label { Text = "Телефон", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        fields.Controls.Add(phone, 1, 1);
        var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right };
        var save = new Button { Text = "Сохранить", AutoSize = true };
        var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
        save.Click += (_, _) =>
        {
            try { SaveRequested?.Invoke(customerName.Text, phone.Text); }
            catch (ArgumentException error) { MessageBox.Show(this, error.Message); }
            catch (Exception) { MessageBox.Show(this, "Не удалось сохранить клиента."); }
        };
        buttons.Controls.AddRange([save, cancel]);
        fields.Controls.Add(buttons, 1, 2);
        Controls.Add(fields);
        AcceptButton = save;
        CancelButton = cancel;
    }

    /// <summary>Показывает исходные данные клиента</summary>
    /// <param name="customer">Карточка клиента</param>
    public void ShowCustomer(CustomerDto customer)
    {
        Text = customer.ID == 0 ? "Новый клиент" : $"Клиент №{customer.ID}";
        customerName.Text = customer.Name;
        phone.Text = customer.Phone;
    }

    /// <summary>Завершает диалог после успешной записи</summary>
    /// <param name="id">Номер клиента</param>
    public void Accept(int id)
    {
        SavedId = id;
        DialogResult = DialogResult.OK;
    }
}
