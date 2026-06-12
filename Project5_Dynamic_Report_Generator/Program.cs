using Project5_Dynamic_Report_Generator.Helpers;
using Project5_Dynamic_Report_Generator.Services;

namespace Project5_Dynamic_Report_Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeService employeeService;
            SeedData.Seed(out employeeService);

            while (true)
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. Generate Report");
                Console.WriteLine("2. Group by Department");
                Console.WriteLine("3. Average Salary by Department");
                Console.WriteLine("4. Average Salary of Employees");
                Console.WriteLine("5. Exit");
                Console.WriteLine("6. Distinct Department");
                Console.WriteLine("7. Get Employee By Salary Range");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine(employeeService.GenerateReport());
                        break;
                    case "2":
                        Console.WriteLine(employeeService.GroupByDepartment());
                        break;
                    case "3":
                        Console.WriteLine(employeeService.AverageSalaryByDepartment());
                        break;
                    case "4":
                        Console.WriteLine(employeeService.AverageSalary(e => e.Salary));
                        break;
                    case "5":
                        return;
                    case "6":
                        Console.WriteLine(string.Join(", ", employeeService.DistinctDepartment()));
                        break;
                    case "7":
                        Console.WriteLine(employeeService.GetEmployeeBySalaryRange(minSalary:75000,maxSalary:80000));
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
    }
}
