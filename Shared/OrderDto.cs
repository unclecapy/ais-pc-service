namespace Shared;

public class OrderDto
{
    public int ID { get; set; }
    public string Customer { get; set; } = "";
    public string CpuSocket { get; set; } = "";
    public string BoardSocket { get; set; } = "";
    public int PartsCost { get; set; }
    public int AssemblyFee { get; set; }
    public long Total { get; set; }
    public bool Compatible { get; set; }
}
