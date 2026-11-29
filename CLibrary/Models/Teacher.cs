namespace CLibrary.Models;

public class Teacher : Customer
{
    public string Subject { get; set; } = "";

    public override string GetRole() => "Teacher";

    public override decimal GetDiscountPercent() => 10;

    public override string ToString() => $"{base.ToString()} | Subject: {Subject}";
}
