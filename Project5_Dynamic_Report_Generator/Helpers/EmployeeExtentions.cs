using Project5_Dynamic_Report_Generator.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project5_Dynamic_Report_Generator.Helpers
{
    public static class EmployeeExtentions
    {
        public static string GenerateReport(this List<Employee> employees)
        {
            var report = new StringBuilder();
            report.AppendLine("Employee Report");
            report.AppendLine("===============");
            foreach (var employee in employees)
            {
                report.AppendLine($"Id: {employee.Id}, Name: {employee.Name}, Department: {employee.Department}, Salary: {employee.Salary:C}");
            }
            return report.ToString();
        }
        public static string GroupeByDepartment(this List<Employee> employees)
        {
            var grouped = new StringBuilder();
            var departmentGroups = new Dictionary<string, List<Employee>>();
            foreach (var employee in employees)
            {
                if (!departmentGroups.ContainsKey(employee.Department))
                {
                    departmentGroups[employee.Department] = new List<Employee>();
                }
                departmentGroups[employee.Department].Add(employee);
            }
            foreach (var group in departmentGroups)
            {
                grouped.AppendLine($"Department: {group.Key}");
                foreach (var emp in group.Value)
                {
                    grouped.AppendLine($"  - {emp.Name} (Id: {emp.Id}, Salary: {emp.Salary:C})");
                }
            }
            return grouped.ToString();
        }

        public static string AverageSalaryByDepartment(this List<Employee> employees)
        {
            var averageSalaries = new StringBuilder();
            var departmentGroups = new Dictionary<string, List<Employee>>();
            foreach (var employee in employees)
            {
                if (!departmentGroups.ContainsKey(employee.Department))
                {
                    departmentGroups[employee.Department] = new List<Employee>();
                }
                departmentGroups[employee.Department].Add(employee);
            }
            foreach (var group in departmentGroups)
            {
                var averageSalary = 0m;
                if (group.Value.Count > 0)
                {
                    averageSalary = group.Value.Average(e => e.Salary);
                }
                averageSalaries.AppendLine($"Department: {group.Key}, Average Salary: {averageSalary:C}");
            }
            return averageSalaries.ToString();
        }

        public static decimal AverageSalary(this List<Employee> employees, Func<Employee, decimal> selector)
        {
            if (employees.Count == 0) return 0;
            decimal sum = 0;
            foreach (var employee in employees)
            {
                sum += selector(employee);
            }
            return sum / employees.Count;
        }
    }
}
