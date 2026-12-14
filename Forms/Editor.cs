using Shared;

namespace Forms;

public class Editor : Form
{
    private readonly TextBox customer = new(), cpu = new(), board = new();
    private readonly NumericUpDown parts = new() { Maximum = int.MaxValue };
    private readonly NumericUpDown fee = new() { Maximum = int.MaxValue };

    public Editor(OrderDto order)
    {
        Text = order.ID == 0 ? "Новый заказ" : $"Заказ №{order.ID}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 276);
        customer.Text = order.Customer;
        cpu.Text = order.CpuSocket;
        board.Text = order.BoardSocket;
        parts.Value = order.PartsCost;
        fee.Value = order.AssemblyFee;
        Field("Заказчик", customer, 16);
        Field("Сокет процессора", cpu, 56);
        Field("Сокет платы", board, 96);
        Field("Детали, руб.", parts, 136);
        Field("Сборка, руб.", fee, 176);
        var save = new Button { Text = "Сохранить", DialogResult = DialogResult.OK };
        save.SetBounds(270, 222, 130, 34);
        Controls.Add(save);
        AcceptButton = save;
    }

    private void Field(string title, Control input, int y)
    {
        Controls.Add(new Label { Text = title, Left = 16, Top = y + 4, AutoSize = true });
        input.SetBounds(180, y, 220, 28);
        Controls.Add(input);
    }

    public OrderDto Result(int id) => new()
    {
        ID = id, Customer = customer.Text.Trim(), CpuSocket = cpu.Text.Trim(),
        BoardSocket = board.Text.Trim(), PartsCost = (int)parts.Value, AssemblyFee = (int)fee.Value
    };
}
