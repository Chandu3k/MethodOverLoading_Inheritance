using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverLoading_Inheritance
{
    internal class Employee
    {
        public int EmpId;
        public string Name;

        public Employee(int empid, string name)
        {
            EmpId = empid;
            Name = name;
        }

        //Method1: Salary circualtion with base salary only
        public double salary(double basicSalary)
        {
            Console.WriteLine("Basic Salary:");
            return basicSalary;
        }

        // Method2: basic salary+ allowance
        public double salary(double basicSalary, double allowance)
        {
            Console.WriteLine("Basic Salary +ALlowance:");
            return basicSalary + allowance;

        }
        //Method3: basic salary +ALlowance -tax;
        public double salary(double basicSalary, double allowance, double tax)
        {
            Console.WriteLine("Basic Salary+ Allowance -Tax:");
            return (basicSalary + allowance) - tax;
        }

        public void showEmployee()
        {
            Console.WriteLine($" EmpId:{ EmpId}, Name:{ Name}");

        }
    }
}
