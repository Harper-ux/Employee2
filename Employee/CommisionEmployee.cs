using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class CommisionEmployee : Employee
    {
        public double CommissionRate { get; set; }
        public double Sales { get; set; }

        public CommisionEmployee(string firstName, string lastName, double commissionRate, double sales)
            : base(firstName, lastName)
        {
            CommissionRate = commissionRate;
            Sales = sales;
        }

        public override double Earnings() => CommissionRate * Sales;

        public override string ToString() => $"Commission Employee: {base.ToString()}\n" +
            $"Commission Rate: {CommissionRate:P}\n" +
            $"Sales: {Sales:C}";

    }
}
