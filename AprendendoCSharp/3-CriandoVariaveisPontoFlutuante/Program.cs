using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_CriandoVariaveisPontoFlutuante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executando projeto 3: Criando variáveis de ponto flutuante");

            double salario = 2299.90;

            Console.WriteLine("Seu salário é " + salario);

            double valor;
            valor = 15 / 2.0;
            Console.WriteLine(valor);

            valor = 5 / 3;
            Console.WriteLine("5 / 3 = " + valor);

            valor = 5.0 / 3;
            Console.WriteLine("5.0 / 3 = " + valor);


            Console.WriteLine("Execução finalizada. Tecle enter para sair...");
            Console.ReadLine();
        }
    }
}
