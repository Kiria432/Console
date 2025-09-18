namespace GlobalPrintEmployeeProcessor.Models;

public abstract class EmployeePrototype
{
    public string JobTitle { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public abstract EmployeePrototype Clone();

    public virtual void Display()
    {
        Console.WriteLine($"{FirstName} {LastName} - {Role}");
    }

    public virtual string GetFullInfo()
    {
        return $"{FirstName} {LastName} | {JobTitle} | {Role} | {CompanyName} | {StreetAddress}, {City}, {Street}";
    }
}