namespace Model;

public class Customer : IDomainObject
{
    public int ID { get; set; }
    public List<Order> Orders { get; } = new();
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
}
