using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice10
{
    public class Employee
    {
        private string name;
        private double salary;

        public string Name
        {
            get => name;
            set => name = value;
        }

        public double Salary
        {
            get => salary;
            set
            {
                if (value < 0)
                    Console.WriteLine("Зарплата не может быть отрицательной!");
                else
                    salary = value;
            }
        }

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public Employee(string name) : this(name, 50000) { }

        public void Work()
        {
            Console.WriteLine($"{Name} работает, зарплата: {Salary}.");
        }
    }
}
