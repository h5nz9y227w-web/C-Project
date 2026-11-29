namespace CLibrary.Models;

public class Student : Customer
{
    public string School { get; set; } = "";

    public override string GetRole() => "Student";

    public override decimal GetDiscountPercent() => 20;

    public override string ToString() => $"{base.ToString()} | School: {School}";
}
