using GlobalPrintEmployeeProcessor.Models;
using GlobalPrintEmployeeProcessor.Utilities;

namespace GlobalPrintEmployeeProcessor.Services;

public class EmployeeProcessor
{
    private const string CompanyAddress = "Champion Street, 3939";
    private const string CompanyCity = "Hollywood";
    private const string CompanyStreet = "Kingly Lane";
    private const string DefaultJobTitle = "Developer";
    private const string AdminRole = "Administrator";
    private const string UserRole = "User";

    public List<EmployeePrototype> ProcessEmployees(List<EmployeePrototype> originalEmployees)
    {
        var processedEmployees = new List<EmployeePrototype>();

        Console.WriteLine($"Обработка {originalEmployees.Count} сотрудников...");

        foreach (var original in originalEmployees)
        {
            // Создаем клон сотрудника используя паттерн Прототип
            var employee = original.Clone();

            // Обновляем данные согласно требованиям
            employee.JobTitle = DefaultJobTitle;
            employee.CompanyName = "Global Print";
            employee.StreetAddress = CompanyAddress;
            employee.City = CompanyCity;
            employee.Street = CompanyStreet;

            // Определяем роль на основе первой буквы фамилии
            employee.Role = DetermineRole(employee.LastName);

            processedEmployees.Add(employee);
        }

        return processedEmployees;
    }

    private string DetermineRole(string lastName)
    {
        if (string.IsNullOrEmpty(lastName))
            return UserRole;

        var firstLetter = lastName[0].ToString().ToUpper();

        // A-N → Administrator, M-Z → User
        if (firstLetter.IsInRange("A", "N"))
            return AdminRole;
        else
            return UserRole;
    }

    public void DisplayResults(List<EmployeePrototype> employees)
    {
        var admins = employees.Where(e => e.Role == AdminRole).ToList();
        var users = employees.Where(e => e.Role == UserRole).ToList();

        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("РЕЗУЛЬТАТЫ ОБРАБОТКИ СОТРУДНИКОВ");
        Console.WriteLine(new string('=', 50));

        Console.WriteLine($"\n=== АДМИНИСТРАТОРЫ ({admins.Count}) ===");
        foreach (var admin in admins.OrderBy(a => a.LastName))
        {
            admin.Display();
        }

        Console.WriteLine($"\n=== ПОЛЬЗОВАТЕЛИ ({users.Count}) ===");
        foreach (var user in users.OrderBy(u => u.LastName))
        {
            user.Display();
        }

        Console.WriteLine($"\nИТОГО:");
        Console.WriteLine($"Администраторов: {admins.Count}");
        Console.WriteLine($"Пользователей: {users.Count}");
        Console.WriteLine($"Всего сотрудников: {employees.Count}");
    }

    public void ExportToFile(List<EmployeePrototype> employees, string filePath)
    {
        try
        {
            var lines = new List<string>
            {
                "FirstName,LastName,JobTitle,CompanyName,Role,StreetAddress,City,Street"
            };

            foreach (var employee in employees.OrderBy(e => e.LastName))
            {
                lines.Add($"\"{employee.FirstName}\",\"{employee.LastName}\",\"{employee.JobTitle}\",\"{employee.CompanyName}\",\"{employee.Role}\",\"{employee.StreetAddress}\",\"{employee.City}\",\"{employee.Street}\"");
            }

            File.WriteAllLines(filePath, lines);
            Console.WriteLine($"\nДанные экспортированы в файл: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при экспорте в файл: {ex.Message}");
        }
    }
}