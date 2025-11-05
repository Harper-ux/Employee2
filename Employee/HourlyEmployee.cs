using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class HourlyEmployee : Employee
    {
        public double HourlyWage { get; set; }
        public double HoursWorked { get; set; }

        public HourlyEmployee(string firstName, string lastName, double hourlyWage, double hoursWorked)
            : base(firstName, lastName)
        {
            HourlyWage = hourlyWage;
            HoursWorked = hoursWorked;
        }

        public override double Earnings()
        {             if (HoursWorked <= 40)
            {
                return HourlyWage * HoursWorked;
            }
            else
            {
                double overtimeHours = HoursWorked - 40;
                return (HourlyWage * 40) + (overtimeHours * HourlyWage * 1.5);
            }
        }

        public override string ToString() => $"Hourly Employee: {base.ToString()}\n" +
            $"Hourly Wage: {HourlyWage:C}\n" +
            $"Hours Worked: {HoursWorked}";

    }
}
