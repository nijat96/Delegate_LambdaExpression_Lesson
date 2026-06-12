using Project5_Dynamic_Report_Generator.Models;
using Project5_Dynamic_Report_Generator.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project5_Dynamic_Report_Generator.Helpers
{
    public static class SeedData
    {
        public static void Seed(out EmployeeService employeeService)
        {
            employeeService = new EmployeeService();
            employeeService.AddEmployee(new Employee("Alice", "HR", 60000));
            employeeService.AddEmployee(new Employee("Bob", "IT", 80000));
            employeeService.AddEmployee(new Employee("Charlie", "Finance", 75000));
            employeeService.AddEmployee(new Employee("Diana", "IT", 85000));
            employeeService.AddEmployee(new Employee("Eve", "HR", 62000));
        }
    }
}
