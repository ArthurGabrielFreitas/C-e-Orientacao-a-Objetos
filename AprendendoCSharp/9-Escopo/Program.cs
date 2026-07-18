using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9_Escopo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executando projeto 9: Escopo");

            int idade = 16;
            bool acompanhado = false;
            string mensagemAdicional = "Você está desacompanhado";

            if (acompanhado == true)
            {
                mensagemAdicional = "Você está acompanhado";
            }

            if (idade >= 18 || acompanhado)
                Console.WriteLine("Pode entrar");

            else
                Console.WriteLine("Você é menor de idade. Não pode entrar");

            Console.WriteLine(mensagemAdicional);

            Console.WriteLine("Execução finalizada. Tecle enter para sair...");
            Console.ReadLine();
        }
    }
}
