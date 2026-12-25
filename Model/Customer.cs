namespace Model;

public class Customer : IDomainObject
{
    public int ID { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
}
