using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static atividade_04.Program;

namespace atividade_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario();
            funcionario.Trabalhar();

            Professor professor = new Professor();
            professor.Trabalhar();

            Engenheiro engenheiro = new Engenheiro();
            engenheiro.Trabalhar();
        }
        public class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine("O funcionário ta trabalhando");
            }
        }
        public class Professor : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O professor ta dando aula");
            }
        }

        public class Engenheiro : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O engenheiro ta fazendo calculos");
            }
        }
    }
}
