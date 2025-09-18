using GlobalPrintEmployeeProcessor.Models;
using GlobalPrintEmployeeProcessor.Utilities;

namespace GlobalPrintEmployeeProcessor.Services;

public class CsvProcessor
{
    public List<EmployeePrototype> ReadEmployeesFromCsv(string filePath)
    {
        var employees = new List<EmployeePrototype>();

        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл не найден: {filePath}");
                return employees;
            }

            var lines = File.ReadAllLines(filePath);

            // Пропускаем заголовок
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var values = ParseCsvLine(line);

                if (values.Length >= 8)
                {
                    var employee = new Employee
                    {
                        JobTitle = values[0].Trim(),
                        FirstName = values[1].Trim(),
                        LastName = values[2].Trim(),
                        CompanyName = values[3].Trim(),
                        Country = values[4].Trim(),
                        StreetAddress = values[5].Trim(),
                        City = values[6].Trim(),
                        Street = values[7].Trim()
                    };

                    employees.Add(employee);
                }
            }

            Console.WriteLine($"Успешно прочитано {employees.Count} сотрудников из CSV файла.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
        }

        return employees;
    }

    private string[] ParseCsvLine(string line)
    {
        var result = new List<string>();
        var inQuotes = false;
        var currentValue = "";

        foreach (var c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentValue.Trim());
                currentValue = "";
            }
            else
            {
                currentValue += c;
            }
        }

        result.Add(currentValue.Trim());
        return result.ToArray();
    }
}