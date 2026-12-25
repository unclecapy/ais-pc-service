using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared;

public class OrderDto : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Уведомляет привязки только при фактическом изменении значения</summary>
    /// <typeparam name="T">Тип свойства</typeparam>
    /// <param name="field">Поле, хранящее прежнее значение</param>
    /// <param name="value">Новое значение</param>
    /// <param name="name">Имя свойства, подставляемое компилятором</param>
    private void Set<T>(ref T field, T value, [CallerMemberName] string name = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private int id;
    public int ID
    {
        get => id;
        set => Set(ref id, value);
    }

    private int customerId;
    public int CustomerId
    {
        get => customerId;
        set => Set(ref customerId, value);
    }

    private string customer = "";
    public string Customer
    {
        get => customer;
        set => Set(ref customer, value);
    }

    private string cpuSocket = "";
    public string CpuSocket
    {
        get => cpuSocket;
        set => Set(ref cpuSocket, value);
    }

    private string boardSocket = "";
    public string BoardSocket
    {
        get => boardSocket;
        set => Set(ref boardSocket, value);
    }

    private int partsCost;
    public int PartsCost
    {
        get => partsCost;
        set => Set(ref partsCost, value);
    }

    private int assemblyFee;
    public int AssemblyFee
    {
        get => assemblyFee;
        set => Set(ref assemblyFee, value);
    }

    private long total;
    public long Total
    {
        get => total;
        set => Set(ref total, value);
    }

    private bool compatible;
    public bool Compatible
    {
        get => compatible;
        set => Set(ref compatible, value);
    }
}
