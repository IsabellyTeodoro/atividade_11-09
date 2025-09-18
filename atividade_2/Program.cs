using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exercicio 2 -> composição
            Casa casa = new Casa();
            casa.EntrarNaCasa();
        }
        public class Casa
        {
            public Porta porta;

            public Casa()
            {
                porta = new Porta();
            }
            public void EntrarNaCasa()
            {
                porta.Abrir();
                Console.WriteLine("Você entrou na casa");
            }
            public class Porta
            {
                public void Abrir()
                {
                    Console.WriteLine("A porta foi aberta");
                }
            }
        }
    }
}
