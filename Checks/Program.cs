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
            TestMigration(file);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            System.IO.File.Delete(file);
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

    /// <summary>Проверяет обновление старой базы, сохранение номеров и резервную копию</summary>
    /// <param name="file">Путь к временной тестовой базе</param>
    static void TestMigration(string file)
    {
        using (var db = new Microsoft.Data.Sqlite.SqliteConnection(DBContext.ConnectionString))
        {
            db.Open();
            using var command = db.CreateCommand();
            command.CommandText = """
                CREATE TABLE Orders (ID INTEGER PRIMARY KEY AUTOINCREMENT, Customer TEXT NOT NULL,
                    CpuSocket TEXT NOT NULL, BoardSocket TEXT NOT NULL, PartsCost INTEGER NOT NULL, AssemblyFee INTEGER NOT NULL);
                INSERT INTO Orders VALUES (7,'Олег','AM5','AM5',700,100), (9,'Олег','AM4','AM4',900,200);
                """;
            command.ExecuteNonQuery();
        }
        DBContext.Initialize();
        DBContext.Initialize();
        var backup = System.IO.Directory.GetFiles(System.IO.Path.GetDirectoryName(file)!,
            System.IO.Path.GetFileName(file) + ".before-customers-*.bak").Single();
        using (var kernel = new StandardKernel(new SimpleConfigModule()))
        {
            var row = kernel.Get<ICustomerLogic>().GetReport().Single();
            var logic = kernel.Get<ILogic>();
            Check(row.Customer.Name == "Олег" && row.OrderCount == 2 && row.TotalSpent == 1900 &&
                  logic.ReadAll().Select(o => o.ID).SequenceEqual([7, 9]) && new System.IO.FileInfo(backup).Length > 0,
                  "Перенос прежней базы и резервная копия");
            logic.Delete(7);
            logic.Delete(9);
            kernel.Get<ICustomerLogic>().Delete(row.Customer.ID);
        }
        System.IO.File.Delete(backup);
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
        var clients = kernel.Get<ICustomerLogic>();
        var store = kernel.Get<IRepository<Customer>>();
        Check(ReferenceEquals(store, kernel.Get<IRepository<Customer>>()) &&
              (first == "ef" ? store is EntityRepository<Customer> : store is DapperRepository<Customer>),
              "Репозиторий клиентов и Singleton " + first);
        var directory = new CustomersViewModel(clients);
        directory.SaveCommand.Execute(null);
        Check(directory.Message.Contains("имя") && clients.ReadAll().Count == 0, "Проверка имени клиента");
        directory.Name = "Саша";
        directory.Phone = "123";
        directory.SaveCommand.Execute(null);
        Check(directory.Message.Contains("Телефон") && clients.ReadAll().Count == 0, "Проверка телефона клиента");
        directory.Phone = "+7 999 111-22-33";
        directory.SaveCommand.Execute(null);
        var customer = directory.Rows.Single();
        Check(customer.OrderCount == 0 && customer.TotalSpent == 0, "Добавление клиента без заказов");
        CheckContract(repository, customer.ID);
        using var models = new ViewModelManager();
        OrdersViewModel? list = null;
        EditorViewModel? editor = null;
        models.ListReady += ready => list = ready;
        models.EditorReady += ready => editor = ready;
        models.Start();
        var vm = list ?? throw new Exception("Нет модели списка");
        vm.NewCommand.Execute(null);
        var create = editor ?? throw new Exception("Нет модели редактора");
        create.Draft.CustomerId = customer.ID;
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
        var otherClients = other.Get<ICustomerLogic>();
        var sameName = new Customer { Name = customer.Name };
        otherClients.Add(sameName);
        var extra = new Order { CustomerId = customer.ID, CpuSocket = "AM4", BoardSocket = "AM4", PartsCost = 1000, AssemblyFee = 200 };
        logic.Add(extra);
        var report = otherClients.GetReport();
        Check(report.Single(r => r.Customer.ID == customer.ID) is { OrderCount: 2, TotalSpent: 71700 } &&
              report.Single(r => r.Customer.ID == sameName.ID) is { OrderCount: 0, TotalSpent: 0 },
              "Два заказа одного клиента и отдельный учёт тёзки");
        directory.Selected = customer;
        directory.Name = "Александр";
        directory.SaveCommand.Execute(null);
        vm.ReloadCommand.Execute(null);
        Check(vm.Orders.Count == 2 && vm.Orders.All(o => o.Customer == "Александр") &&
              otherClients.ReadById(customer.ID)?.Phone == customer.Phone, "Изменение клиента и чтение через " + second);
        directory.Selected = directory.Rows.Single(c => c.ID == customer.ID);
        directory.ConfirmDelete += _ => true;
        directory.DeleteCommand.Execute(null);
        Check(directory.Message.Contains("есть заказы") && logic.ReadAll().Count == 2, "Защита клиента с заказами");
        extra.CustomerId = sameName.ID;
        logic.Update(extra);
        Check(otherClients.GetOrders(customer.ID).Single().ID == id &&
              otherClients.GetOrders(sameName.ID).Single().ID == extra.ID, "История заказов по номеру клиента");
        Check(clients.GetReport().Single(r => r.Customer.ID == sameName.ID).TotalSpent == 1200, "Перенос заказа другому клиенту");
        logic.Delete(extra.ID);
        otherClients.Delete(sameName.ID);
        try
        {
            extra.ID = 0;
            logic.Add(extra);
            throw new Exception("Принят заказ без клиента");
        }
        catch (ArgumentException)
        {
            Check(logic.ReadAll().Count == 1, "Отказ от заказа с отсутствующим клиентом");
        }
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
        otherClients.Delete(customer.ID);
        Check(clients.ReadAll().Count == 0, "Удаление клиента после последнего заказа");
    }

    /// <summary>Проверяет одинаковое поведение обоих хранилищ на граничных случаях</summary>
    /// <param name="repository">Проверяемое хранилище заказов</param>
    /// <param name="customerId">Номер тестового клиента</param>
    static void CheckContract(IRepository<Order> repository, int customerId)
    {
        var a = new Order { CustomerId = customerId };
        var b = new Order { CustomerId = customerId };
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
        var choices = new List<CustomerDto> { new(7, "Клиент", "") };
        using var editor = new Forms.Editor(new OrderDto { CustomerId = 7 }, choices);
        Check(editor.Result(0).CustomerId == 7, "Выбор клиента в WinForms");
        using var kernel = Composition.Connect(form);
        using var clientsForm = new Forms.CustomersForm();
        clientsForm.ShowCustomers(choices);
        var customers = kernel.Get<ICustomerLogic>();
        customers.Add(new Customer { Name = "Проверка" });
        var view = new TestView();
        using var connected = Composition.Connect(view);
        view.Test();
        Check(view.Updates == 4 && view.Count == 0, "MVP и обновления по событию Changed");
        var window = new OrdersWindow();
        var list = new OrdersViewModel(kernel.Get<ILogic>(), customers);
        list.Initialize();
        window.Bind(list);
        PrepareWindow(window);
        Check(window.DataContext is OrdersViewModel, "Создание окон и привязка WPF");
        Check(((WpfButton)window.FindName("CustomersButton")).Command == list.CustomersCommand &&
              ((WpfButton)window.FindName("NewButton")).Command == list.NewCommand &&
              ((WpfButton)window.FindName("EditButton")).Command == list.EditCommand &&
              ((WpfButton)window.FindName("ReloadButton")).Command == list.ReloadCommand &&
              ((WpfButton)window.FindName("DeleteButton")).Command == list.DeleteCommand,
              "Привязка команд списка к кнопкам WPF");
        window.Close();
        var dialog = new EditorWindow();
        var model = new EditorViewModel(kernel.Get<ILogic>(), new OrderDto(), choices);
        dialog.Bind(model);
        PrepareWindow(dialog);
        Check(dialog.DataContext is EditorViewModel, "Отдельное окно редактора");
        var picker = (System.Windows.Controls.ComboBox)dialog.FindName("CustomerBox");
        picker.SelectedIndex = 0;
        Check(model.Draft.CustomerId == 7, "Выбор клиента в WPF");
        var customerWindow = new CustomersWindow();
        var directory = new CustomersViewModel(customers);
        directory.ReloadCommand.Execute(null);
        customerWindow.Bind(directory);
        PrepareWindow(customerWindow);
        Check(((WpfButton)customerWindow.FindName("SaveCustomer")).Command == directory.SaveCommand &&
              directory.Rows.Count == 1, "Окно справочника WPF");
        directory.Selected = directory.Rows[0];
        var nameBox = (System.Windows.Controls.TextBox)customerWindow.FindName("CustomerName");
        nameBox.Text = "Новое имя";
        directory.SaveCommand.Execute(null);
        Check(directory.Rows.Single().Name == "Новое имя", "Сохранение данных клиента из формы WPF");
        customerWindow.Close();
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
    public event Action<ICustomerView>? CustomersRequested;
    public event Action? RefreshRequested;
    public event Action? AddRequested;
    public event Action<int>? EditRequested;
    public event Action<int>? DeleteRequested;
    public int Updates { get; private set; }
    public int Count { get; private set; }
    private int id;

    /// <summary>Имитирует подтверждение редактора</summary>
    /// <param name="order">Тестовая карточка</param>
    /// <param name="customers">Варианты выбора заказчика</param>
    /// <returns>Карточка с изменённой стоимостью</returns>
    public OrderDto Edit(OrderDto order, List<CustomerDto> customers)
    {
        order.CustomerId = customers.First().ID;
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
        using var directory = new Forms.CustomersForm();
        CustomersRequested?.Invoke(directory);
        RefreshRequested?.Invoke();
        AddRequested?.Invoke();
        EditRequested?.Invoke(id);
        DeleteRequested?.Invoke(id);
    }
}
