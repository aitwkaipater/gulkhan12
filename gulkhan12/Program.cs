using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double SafeSqrt(double x)
            {
                if (x < 0)
                    throw new ArgumentException("x must be >= 0");
                return Math.Sqrt(x);
            }

            try
            {
                Console.WriteLine(SafeSqrt(9));
                Console.WriteLine(SafeSqrt(-5));
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

        }
    }
}
