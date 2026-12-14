using Model;
using BusinessLogic;

namespace Forms;

public class OrdersForm : Form
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
        AllowUserToAddRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public OrdersForm(ILogic logic)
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

        Button("Добавить", () => Edit(new Order()));
        Button("Изменить", () => Edit(logic.ReadById(Selected())!));
        Button("Удалить", () => { logic.Delete(Selected()); Reload(); });
        Button("Обновить", Reload);
        Shown += (_, _) => Run(Reload);

        void Edit(Order order)
        {
            using var editor = new Editor(order);
            if (editor.ShowDialog(this) != DialogResult.OK) return;
            var result = editor.Result(order.ID);
            if (order.ID == 0) logic.Add(result);
            else logic.Update(result);
            Reload();
        }

        void Reload()
        {
            grid.Rows.Clear();
            foreach (var o in logic.ReadAll())
                grid.Rows.Add(o.ID, o.Customer, o.CpuSocket, o.BoardSocket,
                    o.PartsCost, o.AssemblyFee, logic.Total(o), logic.Compatible(o) ? "Совпадают" : "Разные");
        }
    }

    private int Selected() => grid.CurrentRow?.Cells[0].Value is int id
        ? id : throw new ArgumentException("Выберите заказ");

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception error) { MessageBox.Show(this, error.Message); }
    }
}
