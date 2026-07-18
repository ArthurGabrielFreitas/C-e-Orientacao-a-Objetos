using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByteBankRH.Funcionarios
{
    public class Diretor : Funcionario
    {
        // Diretor sempre começa com salário de R$5000.00
        public Diretor(string cpf) : base(5000.0, cpf)
        {
            Console.WriteLine("Criando Diretor...");
        }

        public override void AumentarSalario()
        {
            Salario *= 1.15;
        }

        public override double GetBonificacao()
        {
            return Salario * 0.5;
        }
    }
}
