using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    internal class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public double BasicSalary { get; set; }

        public Employee(int employeeId, string name, double basicSalary)
        {
            EmployeeId = employeeId;
            Name = name;
            BasicSalary = basicSalary;
        }

        public virtual double CalculateSalary()
        {
            return BasicSalary;
        }
        public virtual void DisplayDetails()
        {
            Console.WriteLine($"Employee ID: {EmployeeId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Basic Salary: {BasicSalary}");
    }
    }
}
