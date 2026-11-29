namespace CLibrary.Models;

public abstract class Person : Entity
{
    private string _name = "";

    public string Phone { get; set; } = "";

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
    }

    public abstract string GetRole();

    public virtual decimal GetDiscountPercent() => 0;

    public override string ToString() => $"[{Id}] {Name} ({GetRole()}) | {Phone}";
}
