using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    // Abstract base class for the system.
    public abstract class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Employee(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public abstract double Earnings();

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
