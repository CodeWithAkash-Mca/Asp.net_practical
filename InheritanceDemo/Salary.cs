using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceDemo
{
    public class Salary
    {
        double basic;
        double ta;
        double da;
        double hra;
        double total;
        public Salary()
        {
            basic = 50000;
            ta = 5000;
            da = 7500;
            hra = 10000;
            
        }
        public void showSalary()
        {

         total = basic + ta + da + hra;
         Console.WriteLine("Total salary: " + total);

        }
    }
}
