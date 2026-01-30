using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverLoading_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // Company Employee Salary System

            Developer dev = new Developer(101, "Chandu", ".Net Developer");
            Console.WriteLine("\n--Salary Calculation for Developer--");

            double s1 = dev.salary(50000);
            Console.WriteLine($" Salary:{s1}\n");

            double s2 = dev.salary(50000, 5000);
            Console.WriteLine($" Salary:{s2}\n");

            double s3 = dev.salary(50000, 5000.0, 2000.0);
          //here the s3 and s5 input parameters are same so you shold assign the values correclty
            Console.WriteLine($" Salary:{s3}\n");

            double s4 = dev.salary(50000, 5000, 2000.0, 3000);
            Console.WriteLine($" Salary:{s4}\n");

            double s5 = dev.salary(50000, 10, 200);
            Console.WriteLine($" Salary:{s5}\n");

            dev.showEmployee();
            dev.showDeveloper();    
        }
    }
}
