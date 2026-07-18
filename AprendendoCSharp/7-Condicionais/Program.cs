using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7_Condicionais
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executando projeto 7: Condicionais");

            int idade = 16;

            bool acompanhado = true;

            if (idade >= 18)
            {
                Console.WriteLine("Você é maior de idade. Pode entrar");
            }
            else
            {
                if (acompanhado == true)
                {
                    Console.WriteLine("Você é menor de idade, mas está acompanhado. Pode entrar");
                }
                else
                {
                    Console.WriteLine("Você é menor de idade. Não pode entrar");
                }
            }

            Console.WriteLine("Execução finalizada. Tecle enter para sair...");
            Console.ReadLine();
        }
    }
}
