using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente contaBruno = new ContaCorrente();

            contaBruno.titular = "Gabriela";
            contaBruno.agencia = 165;
            contaBruno.numero = 482496;
            contaBruno.saldo = 100.0;
            Console.WriteLine(contaBruno.saldo);

            contaBruno.Depositar(600);
            Console.WriteLine("Depósito: " + contaBruno.saldo);

            bool resultado = contaBruno.Sacar(500);
            Console.WriteLine("Saque: " + contaBruno.saldo);
            Console.WriteLine("Conseguiu sacar: " + resultado);

            ContaCorrente contaGabriela = new ContaCorrente();

            contaGabriela.titular = "Bruno";
            contaGabriela.agencia = 165;
            contaGabriela.numero = 894520;

            contaBruno.Transferir(100.0, contaGabriela);

            Console.WriteLine("\nTransferência de 100.0 da conta do Bruno para a conta da Gabriela\n");

            Console.WriteLine("Saldo do Bruno: " + contaBruno.saldo);
            Console.WriteLine("Saldo da Gabriela: " + contaGabriela.saldo);


            Console.ReadLine();
        }
    }
}
