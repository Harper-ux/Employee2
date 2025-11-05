using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class SalaryEmployee : Employee
    {
        public double WeeklySalary { get; set; }

        public SalaryEmployee (string firstName, string lastName,  double weeklySalary)
            : base(firstName, lastName)
        {
            WeeklySalary = weeklySalary;
        }
        public override double Earnings() => WeeklySalary;
        
        public override string ToString() => $"Salary Employee: {base.ToString()}\n" +
            $"Weekly Salary: {WeeklySalary:C}";
    }
}
