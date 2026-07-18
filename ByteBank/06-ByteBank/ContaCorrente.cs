using _06_ByteBank;

namespace _06_ByteBank
{

    public class ContaCorrente
    {

        public Cliente Titular { get; set; }
        public int Agencia { get; set; }
        public int Numero { get; set; }

        private double _saldo = 100.0;
        public double Saldo
        {
            get
            {
                return _saldo;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }
                this._saldo = value;
            }
        }


        // Função (tem retorno)
        public bool Sacar(double valor)
        {
            if (_saldo <= valor)
            {
                return false;
            }
            _saldo -= valor;
            return true;
        }

        // Método (não tem retorno)
        public void Depositar(double valor)
        {
            _saldo += valor;
        }

        public bool Transferir(double valor, ContaCorrente contaDestino)
        {
            if (_saldo < valor)
            {
                return false;
            }
            _saldo -= valor;
            contaDestino.Depositar(valor);
            return true;
        }
    }
}