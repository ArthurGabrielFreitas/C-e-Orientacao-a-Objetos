using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_ConversoesEOutrosTiposNumericos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executando projeto 4: Conversões e outros tipos numéricos");

            double salario = 2399.90;
            Console.WriteLine("Salário: " + salario);

            // Int é um tipo de variável que suporta valores até 32 bits
            int salarioEmInteiro;
            salarioEmInteiro = (int)salario;

            Console.WriteLine("Salário em inteiro: " + salarioEmInteiro);

            // Long é um tipo de variável de 64 bits
            long idade = 13000000000;
            Console.WriteLine(idade);

            // Short é um tipo de variável de 16 bits
            short quantidade = 150;
            Console.WriteLine(quantidade);

            // Float é um tipo de variável de 32 bits
            float altura = 1.80f;
            Console.WriteLine(altura);

            // Double é um tipo de variável de 64 bits
            double numeroDoubleInteiro = 4;
            Console.WriteLine("Double com valor inteiro: " + numeroDoubleInteiro);

            double valor1 = 0.2;
            double valor2 = 0.1;
            double total = valor1 + valor2;

            Console.WriteLine(total);

            Console.WriteLine("Execução finalizada. Tecle enter para sair...");
            Console.ReadLine();
        }
    }
}
