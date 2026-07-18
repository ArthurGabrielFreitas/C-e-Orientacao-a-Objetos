using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_CaracteresETextos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executando projeto 5: Caracteres e textos");

            // character (aspas simples)
            char primeiraLetra = 'a';
            Console.WriteLine(primeiraLetra);

            primeiraLetra = (char) 69;
            Console.WriteLine(primeiraLetra);

            primeiraLetra = (char) (primeiraLetra + (int) (primeiraLetra - 25));
            Console.WriteLine(primeiraLetra);

            string titulo = "Aprendendo C# " + 2022;
            Console.WriteLine(titulo);

            string cursosProgramacao = @"
 - .NET
 - Java
 - JavaScript";
            Console.WriteLine(cursosProgramacao);

            Console.WriteLine("Execução finalizada. Tecle enter para sair...");
            Console.ReadLine();
        }
    }
}
