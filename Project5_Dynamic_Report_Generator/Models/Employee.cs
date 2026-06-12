using System;
using System.Collections.Generic;
using System.Text;

namespace Project5_Dynamic_Report_Generator.Models
{
    public class Employee
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }

        public Employee(string name, string department, decimal salary)
        {
            Id++;
            Name = name;
            Department = department;
            Salary = salary;
        }

        override public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Department: {Department}, Salary: {Salary:C}";
        }
    }
}
