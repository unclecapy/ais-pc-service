using BusinessLogic;
using DataAccessLayer;
using Desktop;
using Model;
using Ninject;
using Presenter;
using Shared;
using ViewModels;

static class Program
{
    [STAThread]
    static void Main()
    {
        var file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        Environment.SetEnvironmentVariable("PC_DATABASE", file);
        try
        {
            TestStore("ef", "dapper");
            TestStore("dapper", "ef");
            TestWindows();
            Console.WriteLine("Все проверки пройдены");
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            System.IO.File.Delete(file);
        }
    }

    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK  " + name);
    }

    static void TestStore(string first, string second)
    {
        Environment.SetEnvironmentVariable("PC_STORE", first);
        using var kernel = new StandardKernel(new SimpleConfigModule());
        Check(ReferenceEquals(kernel.Get<IRepository<Order>>(), kernel.Get<IRepository<Order>>()),
              "Singleton " + first);
        var vm = kernel.Get<OrdersViewModel>();
        vm.Draft.Customer = "Тест";
        vm.Draft.CpuSocket = "AM5";
        vm.Draft.BoardSocket = " am5 ";
        vm.Draft.PartsCost = 68000;
        vm.Draft.AssemblyFee = -1;
        vm.SaveCommand.Execute(null);
        Check(vm.Orders.Count == 0 && vm.Message.Contains("отрицательной"), "Отклонение отрицательной цены");
        vm.Draft.AssemblyFee = 2500;
        vm.SaveCommand.Execute(null);
        Check(vm.Selected is { Total: 70500, Compatible: true }, "Добавление, сумма и сокеты");
        int id = vm.Selected!.ID;
        vm.Draft.BoardSocket = "AM4";
        Check(vm.Selected.Compatible, "Изоляция черновика");
        vm.SaveCommand.Execute(null);
        Check(vm.Selected is { Compatible: false }, "Изменение сокета");
        Environment.SetEnvironmentVariable("PC_STORE", second);
        using var other = new StandardKernel(new SimpleConfigModule());
        var logic = other.Get<ILogic>();
        Check(logic.ReadById(id)?.BoardSocket == "AM4", first + " → " + second);
        logic.Delete(id);
        vm.ReloadCommand.Execute(null);
        Check(vm.Orders.Count == 0 && logic.ReadById(id) == null, "Удаление и обновление");
    }

    static void TestWindows()
    {
        using var form = new Forms.OrdersForm();
        using var editor = new Forms.Editor(new OrderDto());
        using var kernel = Composition.Connect(form);
        var view = new TestView();
        using var connected = Composition.Connect(view);
        view.Test();
        Check(view.Updates == 4 && view.Count == 0, "MVP и обновления по событию Changed");
        var window = new OrdersWindow();
        window.Bind(kernel.Get<OrdersViewModel>());
        window.Measure(new System.Windows.Size(1210, 700));
        Check(window.DataContext is OrdersViewModel, "Создание окон и привязка WPF");
        window.Close();
    }
}

class TestView : IView
{
    public event Action? RefreshRequested;
    public event Action? AddRequested;
    public event Action<int>? EditRequested;
    public event Action<int>? DeleteRequested;
    public int Updates { get; private set; }
    public int Count { get; private set; }
    private int id;

    public OrderDto Edit(OrderDto order)
    {
        order.Customer = "Проверка";
        order.CpuSocket = order.BoardSocket = "AM5";
        order.PartsCost += 100;
        return order;
    }

    public void ShowOrders(IEnumerable<OrderDto> orders)
    {
        var rows = orders.ToList();
        Count = rows.Count;
        if (Count > 0) id = rows.Single().ID;
        Updates++;
    }

    public void Test()
    {
        RefreshRequested?.Invoke();
        AddRequested?.Invoke();
        EditRequested?.Invoke(id);
        DeleteRequested?.Invoke(id);
    }
}
