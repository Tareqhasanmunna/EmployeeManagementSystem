using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    internal class Developer : Employee
    {
        public double ProjectAllowance { get; set; }
        public Developer(int employeeId, string name, double basicSalary, double projectAllowance)
            : base(employeeId, name, basicSalary)
        {
            ProjectAllowance = projectAllowance;
        }
        public override double CalculateSalary()
        {
            return BasicSalary + ProjectAllowance;

        }
        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Project Allowance: {ProjectAllowance}");
            Console.WriteLine($"Total Salary: {CalculateSalary()}");
        }
    }
    
    }

