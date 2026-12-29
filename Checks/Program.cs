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
            var row = kernel.Get<IWorkshop>().Reports.GetReport().Single();
            var logic = kernel.Get<IWorkshop>().Orders;
            Check(row.Customer.Name == "Олег" && row.OrderCount == 2 && row.TotalSpent == 1900 &&
                  logic.ReadAll().Select(o => o.ID).SequenceEqual([7, 9]) && new System.IO.FileInfo(backup).Length > 0,
                  "Перенос прежней базы и резервная копия");
            logic.Delete(7);
            logic.Delete(9);
            kernel.Get<IWorkshop>().Customers.DeleteCustomer(row.Customer.ID);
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
        var work = kernel.Get<IUnitOfWork>();
        var repository = work.Orders;
        Check(first == "ef" ? repository is EntityRepository<Order> : repository is DapperRepository<Order>,
              "Выбор реализации " + first);
        Check(ReferenceEquals(repository, kernel.Get<IUnitOfWork>().Orders),
              "Singleton " + first);
        var workshop = kernel.Get<IWorkshop>();
        var clients = workshop.Customers;
        TestConsole(workshop);
        TestRollback(work);
        TestUnitOfWork(workshop);
        TestFacades(workshop);
        TestCustomerEditor(workshop);
        var store = kernel.Get<IUnitOfWork>().Customers;
        Check(ReferenceEquals(store, kernel.Get<IUnitOfWork>().Customers) &&
              (first == "ef" ? store is EntityRepository<Customer> : store is DapperRepository<Customer>),
              "Репозиторий клиентов и Singleton " + first);
        var directory = new CustomersViewModel(clients);
        directory.SaveCommand.Execute(null);
        Check(directory.Message.Contains("имя") && clients.ReadCustomers().Count == 0, "Проверка имени клиента");
        directory.Name = "Саша";
        directory.Phone = "123";
        directory.SaveCommand.Execute(null);
        Check(directory.Message.Contains("Телефон") && clients.ReadCustomers().Count == 0, "Проверка телефона клиента");
        directory.Phone = "+7 999 111-22-33";
        directory.SaveCommand.Execute(null);
        var customer = directory.Rows.Single();
        Check(customer.OrderCount == 0 && customer.TotalSpent == 0, "Добавление клиента без заказов");
        work.Execute(() => CheckContract(work, customer.ID));
        using var models = new ViewModelManager();
        OrdersViewModel? list = null;
        EditorViewModel? editor = null;
        models.Ready += ready =>
        {
            if (ready is OrdersViewModel orders) list = orders;
            if (ready is EditorViewModel draft) editor = draft;
        };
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
        var logic = other.Get<IWorkshop>().Orders;
        Check(logic.ReadById(id)?.BoardSocket == "AM4", first + " → " + second);
        var otherClients = other.Get<IWorkshop>().Customers;
        var sameName = new Customer { Name = customer.Name };
        otherClients.AddCustomer(sameName);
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
              otherClients.FindCustomer(customer.ID)?.Phone == customer.Phone, "Изменение клиента и чтение через " + second);
        directory.Selected = directory.Rows.Single(c => c.ID == customer.ID);
        directory.ConfirmDelete += _ => true;
        directory.DeleteCommand.Execute(null);
        Check(directory.Message.Contains("есть заказы") && logic.ReadAll().Count == 2, "Защита клиента с заказами");
        extra.CustomerId = sameName.ID;
        var history = new TestHistory();
        new OrderHistoryPresenter(history, workshop.Reports, sameName.ID);
        Check(history.Rows.Count == 0 && history.Total == 0, "История клиента без заказов");
        logic.Update(extra);
        history.Refresh();
        Check(history.Rows.Single().ID == extra.ID && history.Total == 1200,
              "Обновление истории только выбранного клиента среди тёзок");
        Check(other.Get<IWorkshop>().Reports.GetOrders(customer.ID).Single().ID == id &&
              other.Get<IWorkshop>().Reports.GetOrders(sameName.ID).Single().ID == extra.ID, "История заказов по номеру клиента");
        Check(clients.GetReport().Single(r => r.Customer.ID == sameName.ID).TotalSpent == 1200, "Перенос заказа другому клиенту");
        logic.Delete(extra.ID);
        otherClients.DeleteCustomer(sameName.ID);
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
        otherClients.DeleteCustomer(customer.ID);
        Check(clients.ReadCustomers().Count == 0, "Удаление клиента после последнего заказа");
    }

    /// <summary>Проверяет создание, отмену и изменение клиента через редактор WinForms</summary>
    /// <param name="workshop">Фасад тестовой базы</param>
    static void TestCustomerEditor(IWorkshop workshop)
    {
        int id;
        using (var editor = new Forms.CustomerEditor { Opacity = 0, ShowInTaskbar = false })
        {
            new CustomerEditorPresenter(editor, workshop.Customers, 0);
            editor.Show();
            editor.Controls.OfType<System.Windows.Forms.TableLayoutPanel>().Single()
                .Controls.OfType<System.Windows.Forms.TextBox>().First().Text = "Мария";
            editor.AcceptButton!.PerformClick();
            id = editor.SavedId;
            Check(id > 0 && workshop.Customers.FindCustomer(id)?.Name == "Мария", "Создание клиента через редактор");
        }
        using (var editor = new Forms.CustomerEditor { Opacity = 0, ShowInTaskbar = false })
        {
            new CustomerEditorPresenter(editor, workshop.Customers, id);
            editor.Show();
            var name = editor.Controls.OfType<System.Windows.Forms.TableLayoutPanel>().Single()
                .Controls.OfType<System.Windows.Forms.TextBox>().First();
            Check(name.Text == "Мария", "Редактор загружает выбранного клиента");
            name.Text = "Отмена";
            editor.CancelButton!.PerformClick();
            Check(workshop.Customers.FindCustomer(id)?.Name == "Мария", "Отмена сохраняет исходное имя");
        }
        using (var editor = new Forms.CustomerEditor { Opacity = 0, ShowInTaskbar = false })
        {
            new CustomerEditorPresenter(editor, workshop.Customers, id);
            editor.Show();
            editor.Controls.OfType<System.Windows.Forms.TableLayoutPanel>().Single()
                .Controls.OfType<System.Windows.Forms.TextBox>().First().Text = "Анна";
            editor.AcceptButton!.PerformClick();
            Check(editor.SavedId == id && workshop.Customers.ReadCustomers().Single().Name == "Анна",
                  "Изменение клиента без создания дубликата");
        }
        using var window = new Forms.OrderHistoryForm();
        new OrderHistoryPresenter(window, workshop.Reports, id);
        Check(window.Text.Contains("Анна"), "Окно истории открыто для выбранного клиента");
        workshop.Customers.DeleteCustomer(id);
    }

    /// <summary>Передаёт команды реальному консольному меню с теми же презентерами, что у форм</summary>
    /// <param name="workshop">Фасад для проверки записей в тестовой базе</param>
    static void TestConsole(IWorkshop workshop)
    {
        var input = Console.In;
        var output = Console.Out;
        using var log = new System.IO.StringWriter();
        try
        {
            Console.SetOut(log);
            Console.SetIn(new System.IO.StringReader("7\nЛена\n\nAM4\nAM4\n-1\n10\n0\n"));
            Composition.RunConsole(new Terminal.ConsoleView());
            Check(log.ToString().Contains("отрицательной") && workshop.Customers.ReadCustomers().Count == 0,
                  "Ошибка заказа из консоли отменяет регистрацию");

            Console.SetIn(new System.IO.StringReader("7\nЛена\n\nAM4\nAM4\n300\n10\n0\n"));
            Composition.RunConsole(new Terminal.ConsoleView());
            var first = workshop.Orders.ReadAll().Single();
            int id = first.CustomerId;
            Console.SetIn(new System.IO.StringReader(
                $"2\n{id}\nAM4\nAM5\n200\n20\n5\n{first.ID}\n6\n4\n{id}\n2\n{id}\nАнна\n\n0\n0\n"));
            Composition.RunConsole(new Terminal.ConsoleView());
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
        }
        var report = workshop.Customers.GetReport().Single();
        var text = log.ToString();
        Check(report.Customer.Name == "Анна" && report.OrderCount == 2 && report.TotalSpent == 530 &&
              text.Contains("Заказ сохранён") && text.Contains("сумма: 530") && text.Contains("различаются") &&
              !text.Contains("Ошибка операции"), "MVP консоли, редакторы клиента и заказа, история и сумма");
        foreach (var order in report.Customer.Orders) workshop.Orders.Delete(order.ID);
        workshop.Customers.DeleteCustomer(report.Customer.ID);
    }

    /// <summary>Имитирует ошибку после обеих вставок, но до фиксации транзакции</summary>
    /// <param name="work">Единица работы выбранного хранилища</param>
    static void TestRollback(IUnitOfWork work)
    {
        var customer = new Customer { Name = "Вера" };
        var order = new Order { CpuSocket = "AM4", BoardSocket = "AM4" };
        try
        {
            work.Customers.Add(customer);
            throw new Exception("Запись вне транзакции");
        }
        catch (InvalidOperationException)
        {
            Check(work.Customers.ReadAll().Count == 0, "Запись без Unit of Work запрещена");
        }
        try
        {
            work.Execute(() =>
            {
                work.Customers.Add(customer);
                order.CustomerId = customer.ID;
                work.Orders.Add(order);
                Check(work.Customers.ReadById(customer.ID) != null &&
                      work.Orders.ReadById(order.ID)?.CustomerId == customer.ID,
                      "Оба репозитория видят изменения внутри общей транзакции");
                throw new OperationCanceledException();
            });
            throw new Exception("Ожидалась отмена транзакции");
        }
        catch (OperationCanceledException)
        {
            Check(work.Customers.ReadAll().Count == 0 && work.Orders.ReadAll().Count == 0,
                  "Откат обеих вставок до фиксации транзакции");
        }
    }

    /// <summary>Проверяет связь трёх фасадов через те же интерфейсы, что используют презентеры</summary>
    /// <param name="workshop">Общая точка входа для выбранного хранилища</param>
    static void TestFacades(IWorkshop workshop)
    {
        IOrderList orders = workshop.Orders;
        ICustomerEditor editor = workshop.Customers;
        ICustomerList directory = workshop.Customers;
        IOrderHistory reports = workshop.Reports;

        var customer = new Customer { Name = "Олег" };
        var order = new Order { CpuSocket = "AM5", BoardSocket = "AM4", PartsCost = 700, AssemblyFee = 50 };
        workshop.Orders.RegisterWithOrder(customer, order);

        int updates = 0;
        string? displayed = null;
        void Refresh()
        {
            updates++;
            displayed = orders.ReadById(order.ID)?.Customer?.Name;
        }

        orders.Changed += Refresh;
        try
        {
            customer.Name = "Виктор";
            editor.UpdateCustomer(customer);
            Check(updates == 1 && displayed == "Виктор",
                  "Переименование через фасад клиентов обновляет заказы один раз");

            var row = directory.GetReport().Single();
            var history = reports.GetHistory(customer.ID);
            var saved = history.Customer.Orders.Single();
            Check(row.Customer.Name == displayed && row.OrderCount == 1 && row.TotalSpent == 750 &&
                  history.TotalSpent == reports.Total(saved) && saved.ID == order.ID &&
                  !reports.Compatible(saved) && updates == 1,
                  "Фасад отчётов согласован со справочником и не вызывает обновлений");

            try
            {
                directory.DeleteCustomer(customer.ID);
                throw new Exception("Клиент с заказом удалён");
            }
            catch (ArgumentException error) when (error.Message.Contains("есть заказы"))
            {
                Check(updates == 1 && editor.FindCustomer(customer.ID) != null,
                      "Отказ фасада клиентов не обновляет список заказов");
            }
        }
        finally { orders.Changed -= Refresh; }

        orders.Delete(order.ID);
        directory.DeleteCustomer(customer.ID);
    }

    /// <summary>Проверяет откат и фиксацию заказа вместе с новым клиентом</summary>
    /// <param name="workshop">Фасад с выбранными реализациями репозиториев</param>
    static void TestUnitOfWork(IWorkshop workshop)
    {
        var customer = new Customer { Name = "Пётр" };
        var order = new Order { CpuSocket = "AM5", BoardSocket = "AM5", PartsCost = -1 };
        int changes = 0;
        /// <summary>Считает уведомления о завершённых операциях</summary>
        void CountChange() => changes++;
        workshop.Orders.Changed += CountChange;
        try
        {
            workshop.Orders.RegisterWithOrder(customer, order);
            throw new Exception("Ожидался отказ от отрицательной цены");
        }
        catch (ArgumentException error) when (error.Message.Contains("отрицательной"))
        {
            Check(changes == 0 && customer.ID == 0 && order.CustomerId == 0 &&
                  workshop.Customers.ReadCustomers().Count == 0 && workshop.Orders.ReadAll().Count == 0,
                  "Unit of Work отменяет запись клиента при ошибке заказа");
        }
        order.PartsCost = 25000;
        workshop.Orders.RegisterWithOrder(customer, order);
        workshop.Orders.Changed -= CountChange;
        var saved = workshop.Orders.ReadAll().Single();
        Check(changes == 1 && saved.Customer?.ID == customer.ID && saved.Customer.Orders.Single() == saved &&
              saved.ID == order.ID, "Unit of Work сохраняет обе сущности, одно уведомление");
        workshop.Orders.Delete(order.ID);
        workshop.Customers.DeleteCustomer(customer.ID);
    }

    /// <summary>Проверяет одинаковое поведение обоих хранилищ на граничных случаях</summary>
    /// <param name="work">Единица работы с открытой транзакцией</param>
    /// <param name="customerId">Номер тестового клиента</param>
    static void CheckContract(IUnitOfWork work, int customerId)
    {
        var repository = work.Orders;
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
        var customers = kernel.Get<IWorkshop>().Customers;
        customers.AddCustomer(new Customer { Name = "Проверка" });
        var view = new TestView();
        using var connected = Composition.Connect(view);
        view.Test();
        Check(view.Saved == 2 && view.Updates == 4 && view.Count == 0, "MVP и обновления по событию Changed");
        var list = new OrdersViewModel(kernel.Get<IWorkshop>().Orders);
        list.Initialize();
        using var views = new ViewManager();
        var window = views.ViewFor(list);
        Check(window is OrdersWindow && ReferenceEquals(views.ViewFor(list), window), "Словарь окон по модели");
        PrepareWindow(window);
        Check(window.DataContext is OrdersViewModel, "Создание окон и привязка WPF");
        Check(((WpfButton)window.FindName("CustomersButton")).Command == list.CustomersCommand &&
              ((WpfButton)window.FindName("NewButton")).Command == list.NewCommand &&
              ((WpfButton)window.FindName("EditButton")).Command == list.EditCommand &&
              ((WpfButton)window.FindName("ReloadButton")).Command == list.ReloadCommand &&
              ((WpfButton)window.FindName("DeleteButton")).Command == list.DeleteCommand,
              "Привязка команд списка к кнопкам WPF");
        window.Close();
        var reopened = views.ViewFor(list);
        Check(!ReferenceEquals(window, reopened), "После закрытия окно удаляется из словаря");
        reopened.Close();
        var model = new EditorViewModel(kernel.Get<IWorkshop>().Orders, new OrderDto(), choices);
        var dialog = views.ViewFor(model);
        Check(dialog is EditorWindow, "Выбор редактора по модели");
        PrepareWindow(dialog);
        Check(dialog.DataContext is EditorViewModel, "Отдельное окно редактора");
        var picker = (System.Windows.Controls.ComboBox)dialog.FindName("CustomerBox");
        picker.SelectedIndex = 0;
        Check(model.Draft.CustomerId == 7, "Выбор клиента в WPF");
        var directory = new CustomersViewModel(customers);
        directory.ReloadCommand.Execute(null);
        var customerWindow = views.ViewFor(directory);
        Check(customerWindow is CustomersWindow, "Выбор справочника по модели");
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

class TestView : IView, IEditorView
{
    public event Action<IEditorView>? EditorCreated;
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
    public void Edit(OrderDto order, List<CustomerDto> customers)
    {
        order.CustomerId = customers.First().ID;
        order.CpuSocket = order.BoardSocket = "AM5";
        order.PartsCost += 100;
        SaveRequested?.Invoke(order);
    }

    public event Action<OrderDto>? SaveRequested;
    public int Saved { get; private set; }

    /// <summary>Отмечает успешную запись редактором</summary>
    public void Accept() => Saved++;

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
        EditorCreated?.Invoke(this);
        using var directory = new Forms.CustomersForm();
        CustomersRequested?.Invoke(directory);
        RefreshRequested?.Invoke();
        AddRequested?.Invoke();
        EditRequested?.Invoke(id);
        DeleteRequested?.Invoke(id);
    }
}

class TestHistory : IOrderHistoryView
{
    public event Action? RefreshRequested;
    public List<OrderDto> Rows { get; private set; } = new();
    public long Total { get; private set; }

    /// <summary>Имитирует нажатие кнопки обновления</summary>
    public void Refresh() => RefreshRequested?.Invoke();

    /// <summary>Запоминает полученную историю и итог</summary>
    /// <param name="customer">Клиент с итогами</param>
    /// <param name="orders">Строки истории</param>
    public void ShowHistory(CustomerDto customer, List<OrderDto> orders)
    {
        Rows = orders;
        Total = customer.TotalSpent;
    }
}
