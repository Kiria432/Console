using GlobalPrintEmployeeProcessor.Models;
using GlobalPrintEmployeeProcessor.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Global Print - Обработка данных сотрудников");
        Console.WriteLine("==========================================\n");

        const string csvFilePath = "Data/ExportCSV.csv";
        const string outputFilePath = "ProcessedEmployees.csv";

        // Чтение данных из CSV
        var csvProcessor = new CsvProcessor();
        var employees = csvProcessor.ReadEmployeesFromCsv(csvFilePath);

        if (employees.Count == 0)
        {
            Console.WriteLine("Не удалось прочитать данные сотрудников. Проверьте наличие файла.");
            return;
        }

        // Обработка сотрудников
        var processor = new EmployeeProcessor();
        var processedEmployees = processor.ProcessEmployees(employees);

        // Вывод результатов
        processor.DisplayResults(processedEmployees);

        // Экспорт в файл
        processor.ExportToFile(processedEmployees, outputFilePath);

        Console.WriteLine("\nОбработка завершена успешно!");
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}