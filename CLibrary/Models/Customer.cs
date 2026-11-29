using System.Text.Json.Serialization;

namespace CLibrary.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Customer), "customer")]
[JsonDerivedType(typeof(Student), "student")]
[JsonDerivedType(typeof(Teacher), "teacher")]
public class Customer : Person
{
    public override string GetRole() => "Customer";
}
