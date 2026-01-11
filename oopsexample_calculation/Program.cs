using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculations obj = new calculations();
            int res1 = obj.Addition(10, 5);
            Console.WriteLine("addition result is :" + res1);
            int res2 = obj.subtarction(10, 5);
            Console.WriteLine("substraction result is :" + res2);
            int res3 = obj.multiplication(10, 5);
            Console.WriteLine("multiplication is :" + res3);
            double res4 = obj.divison(10, 5); 
            Console.WriteLine("division result is :" + res4);
            Console.ReadLine(); 

        }
    }
}
