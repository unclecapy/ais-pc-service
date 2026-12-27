namespace Model;

public interface IDomainObject
{
    int ID { get; set; }
}

public class Order : IDomainObject
{
    public int ID { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string CpuSocket { get; set; } = "";
    public string BoardSocket { get; set; } = "";
    public int PartsCost { get; set; }
    public int AssemblyFee { get; set; }
}
