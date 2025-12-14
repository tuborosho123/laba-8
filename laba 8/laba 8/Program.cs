using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_8
{
    internal class Program
    {
        class Mat
        {
            double x;
            double a;
            double b;
            double s = 1;
            public Mat(double A, double X, double B)
            {
                a = A;
                x = X;
                b = B;
            }

            public double firstQ()
            {
                return 3 * x + 5;
            }

            public void secondQ()
            {
                if ((a - b) == 0)
                {
                    Console.WriteLine("Делить на 0 нельзя!");
                }
                else
                {
                    Console.WriteLine((a + b) / (a - b));
                }
            }

            public void thirdQ()
            {
                if (b != 0)
                {
                    for (double i = 1; i <= a * x / b; i++)
                    {
                        s *= i;
                    }
                    Console.WriteLine(s);
                }
                else
                {
                    Console.WriteLine("Делить на 0 нельзя!");
                }
            }
            static void Main(string[] args)
            {
                Console.WriteLine("Сколько раз вы хотите повторить код");

                int n = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("Введите a");

                    double oa = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Введите b");

                    double ob = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Введите x");

                    double ox = Convert.ToDouble(Console.ReadLine());

                    Mat k = new Mat(oa, ox, ob);

                    Console.WriteLine(k.firstQ());

                    k.secondQ();

                    k.thirdQ();
                }
            }
        }
    }
}
