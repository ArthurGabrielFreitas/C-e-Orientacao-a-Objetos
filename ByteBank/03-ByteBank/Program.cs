using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente contaGabriela = new ContaCorrente();

            contaGabriela.titular = "Gabriela";
            contaGabriela.agencia = 165;
            contaGabriela.numero = 482496;
            contaGabriela.saldo = 100.0;

            ContaCorrente contaGabrielaCosta = new ContaCorrente();

            contaGabrielaCosta.titular = "Gabriela";
            contaGabrielaCosta.agencia = 165;
            contaGabrielaCosta.numero = 482496;
            contaGabrielaCosta.saldo = 100.0;

            Console.WriteLine("Igualdade de referência: " + (contaGabriela == contaGabrielaCosta));

            int numero = 15;
            int numeroDeNovo = 15;

            Console.WriteLine("Igualdade de tipo de valor: " + (numero == numeroDeNovo));

            contaGabriela = contaGabrielaCosta;

            Console.WriteLine("Conta da Gabriela recebe a referência da outra conta: " + (contaGabriela == contaGabrielaCosta));

            contaGabrielaCosta.saldo = 300.0;

            Console.WriteLine("Alterando saldo da outra conta.\nSaldo da outra conta: " + contaGabrielaCosta.saldo + "\nSaldo da conta da Gabriela: " + contaGabrielaCosta.saldo);

            Console.ReadLine();
        }
    }
}
