using _05_ByteBank;

namespace _05_ByteBank
{

    public class ContaCorrente
    {
        public Cliente titular;
        public int agencia;
        public int numero;
        public double saldo = 100.0;

        // Função (tem retorno)
        public bool Sacar(double valor)
        {
            if (this.saldo <= valor)
            {
                return false;
            }
            this.saldo -= valor;
            return true;
        }

        // Método (não tem retorno)
        public void Depositar(double valor)
        {
            this.saldo += valor;
        }

        public bool Transferir(double valor, ContaCorrente contaDestino)
        {
            if (this.saldo < valor)
            {
                return false;
            }
            this.saldo -= valor;
            contaDestino.Depositar(valor);
            return true;
        }
    }
}