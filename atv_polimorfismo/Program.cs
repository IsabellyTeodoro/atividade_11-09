using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static atv_polimorfismo.Program;

namespace atv_polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exercicio 1 -> composição
            Computador computador = new Computador();
            computador.LigarComputador();
        }
        public class Computador
        {
            public Processador processador;

            public Computador()
            {
                processador = new Processador();
            }
            public void LigarComputador()
            {
                processador.Iniciar();
                Console.WriteLine("O computador ligou");
            }
            public class Processador
            {
                public void Iniciar()
                {
                    Console.WriteLine("Processador iniciado");
                }
            }
        }
    }
}