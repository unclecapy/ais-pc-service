using BusinessLogic;
using DataAccessLayer;
using Desktop;
using Model;
using Ninject;
using Presenter;
using Shared;
using ViewModels;
using WpfButton = System.Windows.Controls.Button;

static class Program
{
    /// <summary>Запускает проверки и удаляет временную базу после завершения</summary>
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

    /// <summary>Прерывает проверку при нарушении ожидаемого условия</summary>
    /// <param name="ok">Результат сравнения</param>
    /// <param name="name">Название проверки</param>
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK  " + name);
    }

    /// <summary>Проверяет обмен заказами между двумя реализациями репозитория</summary>
    /// <param name="first">Хранилище для записи</param>
    /// <param name="second">Хранилище для чтения и удаления</param>
    static void TestStore(string first, string second)
    {
        Environment.SetEnvironmentVariable("PC_STORE", first);
        using var kernel = new StandardKernel(new SimpleConfigModule());
        var repository = kernel.Get<IRepository<Order>>();
        Check(first == "ef" ? repository is EntityRepository<Order> : repository is DapperRepository<Order>,
              "Выбор реализации " + first);
        Check(ReferenceEquals(repository, kernel.Get<IRepository<Order>>()),
              "Singleton " + first);
        CheckContract(repository);
        using var models = new ViewModelManager();
        OrdersViewModel? list = null;
        EditorViewModel? editor = null;
        models.ListReady += ready => list = ready;
        models.EditorReady += ready => editor = ready;
        models.Start();
        var vm = list ?? throw new Exception("Нет модели списка");
        vm.NewCommand.Execute(null);
        var create = editor ?? throw new Exception("Нет модели редактора");
        create.Draft.Customer = "Тест";
        create.Draft.CpuSocket = "AM5";
        create.Draft.BoardSocket = " am5 ";
        create.Draft.PartsCost = 68000;
        create.Draft.AssemblyFee = -1;
        create.SaveCommand.Execute(null);
        Check(vm.Orders.Count == 0 && create.Message.Contains("отрицательной"), "Отклонение отрицательной цены");
        create.Draft.AssemblyFee = 2500;
        create.SaveCommand.Execute(null);
        Check(vm.Selected is { Total: 70500, Compatible: true }, "Добавление, сумма и сокеты");
        int id = vm.Selected!.ID;
        vm.EditCommand.Execute(null);
        editor!.Draft.BoardSocket = "AM4";
        Check(vm.Selected.Compatible, "Изоляция черновика");
        vm.EditCommand.Execute(null);
        Check(editor.Draft.BoardSocket == "am5", "Отмена правок сохраняет исходные данные");
        editor.Draft.BoardSocket = "AM4";
        editor.SaveCommand.Execute(null);
        Check(vm.Selected is { Compatible: false }, "Изменение сокета");
        models.DeleteRequested += _ => false;
        vm.DeleteCommand.Execute(null);
        Check(vm.Orders.Count == 1, "Отказ от удаления");
        Environment.SetEnvironmentVariable("PC_STORE", second);
        using var other = new StandardKernel(new SimpleConfigModule());
        var logic = other.Get<ILogic>();
        Check(logic.ReadById(id)?.BoardSocket == "AM4", first + " → " + second);
        var deleted = logic.ReadById(id)!;
        logic.Delete(id);
        try
        {
            logic.Update(deleted);
            throw new Exception("Удалённый заказ не должен восстанавливаться");
        }
        catch (ArgumentException error)
        {
            Check(error.Message == "Сущность не найдена", "Изменение удалённого заказа через " + second);
        }
        vm.ReloadCommand.Execute(null);
        Check(vm.Orders.Count == 0 && logic.ReadById(id) == null, "Удаление и обновление");
    }

    /// <summary>Проверяет одинаковое поведение обоих хранилищ на граничных случаях</summary>
    /// <param name="repository">Проверяемое хранилище заказов</param>
    static void CheckContract(IRepository<Order> repository)
    {
        var a = new Order { Customer = "Первый" };
        var b = new Order { Customer = "Второй" };
        repository.Add(a);
        repository.Add(b);
        Check(a.ID > 0 && b.ID > a.ID && repository.ReadAll().Select(o => o.ID).SequenceEqual([a.ID, b.ID]),
              "Присвоение номеров и порядок чтения");
        try
        {
            repository.Add(a);
            throw new Exception("Повторная вставка с заданным номером");
        }
        catch (ArgumentException)
        {
            Check(repository.ReadAll().Count == 2, "Отказ от добавления с заданным номером");
        }
        repository.Delete(a.ID);
        repository.Delete(b.ID);
        Check(repository.ReadAll().Count == 0 && repository.ReadById(a.ID) == null,
              "Пустой список и поиск отсутствующей записи");
        try
        {
            repository.Delete(b.ID);
            throw new Exception("Повторное удаление должно завершиться ошибкой");
        }
        catch (ArgumentException)
        {
            Check(repository.ReadAll().Count == 0, "Отказ от повторного удаления");
        }
    }

    /// <summary>Активирует привязки в невидимом окне и дожидается обработки очереди WPF</summary>
    /// <param name="window">Тестируемое окно</param>
    static void PrepareWindow(System.Windows.Window window)
    {
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.Opacity = 0;
        window.Show();
        window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
    }

    /// <summary>Проверяет события презентера и привязку обеих моделей WPF</summary>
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
        var list = new OrdersViewModel(kernel.Get<ILogic>());
        list.Initialize();
        window.Bind(list);
        PrepareWindow(window);
        Check(window.DataContext is OrdersViewModel, "Создание окон и привязка WPF");
        Check(((WpfButton)window.FindName("NewButton")).Command == list.NewCommand &&
              ((WpfButton)window.FindName("EditButton")).Command == list.EditCommand &&
              ((WpfButton)window.FindName("ReloadButton")).Command == list.ReloadCommand &&
              ((WpfButton)window.FindName("DeleteButton")).Command == list.DeleteCommand,
              "Привязка команд списка к кнопкам WPF");
        window.Close();
        var dialog = new EditorWindow();
        var model = new EditorViewModel(kernel.Get<ILogic>(), new OrderDto());
        dialog.Bind(model);
        PrepareWindow(dialog);
        Check(dialog.DataContext is EditorViewModel, "Отдельное окно редактора");
        var cpu = (System.Windows.Controls.ComboBox)dialog.FindName("Cpu");
        var board = (System.Windows.Controls.ComboBox)dialog.FindName("Board");
        cpu.SelectedItem = "AM5";
        board.Text = "Другой сокет";
        Check(model.Draft.CpuSocket == "AM5" && model.Draft.BoardSocket == "Другой сокет",
              "Выбор и ручной ввод сокетов");
        var save = (WpfButton)dialog.FindName("SaveButton");
        var price = (System.Windows.Controls.TextBox)dialog.FindName("Parts");
        Check(save.Command == model.SaveCommand && save.IsEnabled, "Привязка кнопки сохранения");
        price.Text = "ошибка";
        Check(!save.IsEnabled, "Блокировка сохранения при неверном вводе цены");
        dialog.Close();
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

    /// <summary>Имитирует подтверждение редактора</summary>
    /// <param name="order">Тестовая карточка</param>
    /// <returns>Карточка с изменённой стоимостью</returns>
    public OrderDto Edit(OrderDto order)
    {
        order.Customer = "Проверка";
        order.CpuSocket = order.BoardSocket = "AM5";
        order.PartsCost += 100;
        return order;
    }

    /// <summary>Запоминает число перерисовок и состояние тестового списка</summary>
    /// <param name="orders">Строки от презентера</param>
    public void ShowOrders(IEnumerable<OrderDto> orders)
    {
        var rows = orders.ToList();
        Count = rows.Count;
        if (Count > 0) id = rows.Single().ID;
        Updates++;
    }

    /// <summary>Воспроизводит последовательность действий пользователя в WinForms</summary>
    public void Test()
    {
        RefreshRequested?.Invoke();
        AddRequested?.Invoke();
        EditRequested?.Invoke(id);
        DeleteRequested?.Invoke(id);
    }
}
