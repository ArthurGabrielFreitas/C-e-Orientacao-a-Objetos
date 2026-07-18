using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente gabriela = new Cliente();

            // Populando
            // gabriela.nome = "Gabriela";
            // gabriela.cpf = "493.165.862-56";
            // gabriela.profissao = "Desenvolvedora C#";

            ContaCorrente conta = new ContaCorrente();

            // conta.titular = gabriela;
            // conta.titular = new Cliente();
            // conta.titular.nome = "Gabriela Costa";
            // conta.titular.cpf = "493.165.862-56";
            // conta.titular.profissao = "Desenvolvedora C#";

            if(conta.titular == null)
            {
                Console.WriteLine("Ops, a referência em conta.titular é NULL");
            }

            conta.saldo = 500.0;
            conta.agencia = 165;
            conta.numero = 154802;

            // Console.WriteLine(gabriela.nome);
            // Console.WriteLine(conta.titular.nome);

            Console.ReadLine();
        }
    }
}
