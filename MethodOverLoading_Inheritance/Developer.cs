using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverLoading_Inheritance
{
    internal class Developer :Employee
    {
        public string Skills;
        public Developer(int empid, string name, string skills) : base(empid, name)
        {
            Skills = skills;
        }
        public double salary(double basicSalary, double allowance, double tax, double bonus)
        {
            Console.WriteLine("Basic Salary + Allowance -Tax + Bonus:");
            return (basicSalary + allowance) - tax + bonus;
        }
        public double salary(double basicSalary,int overtimeHours, double overtimeRate)
        {
            Console.WriteLine("Basic Salary+OvertimePay(Developer)");
            return basicSalary+(overtimeHours*overtimeRate);
        }
        public void showDeveloper()
        {
            showEmployee();
            Console.WriteLine($" Skills:{ Skills}");
        }
    }
}
