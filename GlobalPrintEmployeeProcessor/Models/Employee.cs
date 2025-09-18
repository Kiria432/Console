namespace GlobalPrintEmployeeProcessor.Models;

public class Employee : EmployeePrototype
{
    public override EmployeePrototype Clone()
    {
        return new Employee
        {
            JobTitle = this.JobTitle,
            FirstName = this.FirstName,
            LastName = this.LastName,
            CompanyName = this.CompanyName,
            Country = this.Country,
            StreetAddress = this.StreetAddress,
            City = this.City,
            Street = this.Street,
            Role = this.Role
        };
    }
}