using System.ComponentModel;
using BusinessLogic;
using CommunityToolkit.Mvvm.Input;
using Model;
using Shared;

namespace ViewModels;

public class CustomersViewModel : ViewModel
{
    private readonly ICustomerFacade customers;
    private CustomerDto? selected;
    private string name = "";
    private string phone = "";

    public BindingList<CustomerDto> Rows { get; } = new();
    public IRelayCommand NewCommand { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand DeleteCommand { get; }
    public IRelayCommand ReloadCommand { get; }
    public event Func<int, bool>? ConfirmDelete;
    public string Name { get => name; set => SetProperty(ref name, value); }
    public string Phone { get => phone; set => SetProperty(ref phone, value); }
    public string Title => Selected == null ? "Новый клиент" : $"Клиент №{Selected.ID}";
    public CustomerDto? Selected
    {
        get => selected;
        set
        {
            SetProperty(ref selected, value);
            Name = value?.Name ?? "";
            Phone = value?.Phone ?? "";
            Message = "";
            OnPropertyChanged(nameof(Title));
            DeleteCommand.NotifyCanExecuteChanged();
        }
    }

    /// <summary>Связывает команды справочника с операциями над клиентами</summary>
    /// <param name="customers">Служба работы с клиентами</param>
    public CustomersViewModel(ICustomerFacade customers)
    {
        this.customers = customers;
        NewCommand = new RelayCommand(() => Selected = null);
        SaveCommand = new RelayCommand(() => Run(Save));
        DeleteCommand = new RelayCommand(() => Run(Delete), () => Selected != null);
        ReloadCommand = new RelayCommand(() => Run(Reload));
    }

    /// <summary>Обновляет данные клиентов и итоги заказов</summary>
    private void Reload()
    {
        var report = customers.GetReport();
        Selected = null;
        Rows.Clear();
        foreach (var row in report)
            Rows.Add(new CustomerDto(row.Customer.ID, row.Customer.Name, row.Customer.Phone,
                                     row.OrderCount, row.TotalSpent));
    }

    /// <summary>Сохраняет отдельную копию карточки и обновляет таблицу</summary>
    private void Save()
    {
        var customer = new Customer { ID = Selected?.ID ?? 0, Name = Name, Phone = Phone };
        if (customer.ID == 0) customers.AddCustomer(customer);
        else customers.UpdateCustomer(customer);
        Reload();
        Message = $"Клиент №{customer.ID} сохранён";
    }

    /// <summary>Запрашивает подтверждение перед удалением клиента</summary>
    private void Delete()
    {
        if (Selected == null || ConfirmDelete?.Invoke(Selected.ID) != true) return;
        customers.DeleteCustomer(Selected.ID);
        Reload();
        Message = "Клиент удалён";
    }
}
