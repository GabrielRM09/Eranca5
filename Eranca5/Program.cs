using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eranca5
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        public class Funcionario
        {
            public string Nome;

            public void Trabalhar()
            {
                Console.WriteLine("funcionario esta trabalhando");
            }

        }
        public class Professor : Funcionario
        {
            public bool Diploma;

            public void Encinar()
            {
                Console.WriteLine($"O professor");
                Console.WriteLine("Está dando aula");
            }
        }
        public class Engenheiro : Funcionario
        {

        }
    }
}
