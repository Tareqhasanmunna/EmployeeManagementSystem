using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    internal class Manager : Employee
    {
        public double Bonus { get; set; }
        public Manager(int employeeId, string name, double basicSalary, double bonus)
            : base(employeeId, name, basicSalary)
        {
            Bonus = bonus;
        }
        public override double CalculateSalary()
        {
            return BasicSalary + Bonus;
        }
        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Bonus: {Bonus}");
            Console.WriteLine($"Total Salary: {CalculateSalary()}");

        }
    }
}
