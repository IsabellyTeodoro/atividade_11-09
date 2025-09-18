using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Polimorfismo: Exercício 1 (Overload) -> Multiplicação
            Calculo calc = new Calculo();
            calc.Somar(10, 5);
            calc.Somar(1, 2, 3);
            calc.Somar(4, 5, 6, 7);
        }
        public class Calculo
        {
            public void Somar(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Somar(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Somar(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }

    }
}
