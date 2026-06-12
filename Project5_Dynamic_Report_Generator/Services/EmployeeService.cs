using Project5_Dynamic_Report_Generator.Helpers;
using Project5_Dynamic_Report_Generator.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project5_Dynamic_Report_Generator.Services
{
    public class EmployeeService
    {
        private List<Employee> _employees = new();
        public void AddEmployee(Employee employee) => _employees.Add(employee);
        public List<Employee> GetAllEmployee() => _employees;
        public string GenerateReport() => _employees.GenerateReport();
        public string GroupByDepartment() => _employees.GroupeByDepartment();
        public string AverageSalaryByDepartment() => _employees.AverageSalaryByDepartment();
        public decimal AverageSalary(Func<Employee, decimal> selector) => _employees.AverageSalary(selector);
        public List<string> DistinctDepartment()
        {
            var departments = new HashSet<string>();
            foreach (var employee in _employees)
            {
                departments.Add(employee.Department);
            }
            return new List<string>(departments);

        }
        public string GetEmployeeBySalaryRange(decimal minSalary, decimal maxSalary)
        {
            var report = new StringBuilder();
            report.AppendLine($"Employees with Salary between {minSalary:C} and {maxSalary:C}");
            _employees.Where(e => e.Salary >= minSalary && e.Salary <= maxSalary)
                      .ToList()
                      .ForEach(e => report.AppendLine($"Id: {e.Id}, Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary:C}"));
            return report.ToString();
        }
    }
}
