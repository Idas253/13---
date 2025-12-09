using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13Л
{
    internal class Program
    {
        static int Division(int a, int b)
        {

            if (a == 0 && b == 0)
            {
                throw new Exception("0/0 будет 0");
            }
            if (b == 0)
            {
                throw new Exception("Делить на 0 нельзя");
            }
            return a / b;
        }
        static void Main(string[] args)
        { 
            try
            {
                Console.WriteLine("Введите 2 числа");

                Console.Write("1---->");

                int a = int.Parse(Console.ReadLine());

                Console.WriteLine();

                Console.Write("2---->");

                int b = int.Parse(Console.ReadLine());

                int result = Division(a, b);

                Console.WriteLine(result);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
