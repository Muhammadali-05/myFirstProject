using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double Num1, Num2;

            Console.WriteLine("Введите число 1");

            Num1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Введите число 2");

            Num2 = double.Parse(Console.ReadLine());

            double result = (Num1 + Num2) / 2;

            Console.WriteLine("Среднее арефетческое двух чисел = " + result);
        }
    }
}
