namespace Shared;

public record CustomerDto(int ID, string Name, string Phone, int OrderCount = 0, long TotalSpent = 0)
{
    public string Label => string.IsNullOrEmpty(Phone) ? $"№{ID} · {Name}" : $"№{ID} · {Name} · {Phone}";
}
