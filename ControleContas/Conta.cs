using ControleClientes;
using ControleContas;
using System;
using System.Collections.Generic;
using System.Text;

namespace controleContas
{
    class Conta
    {
        private string _numero;
        private decimal _saldo;
        private Cliente _titular;

        public Conta(string numero, Cliente titular, decimal saldoInicial)
        {
            if (titular == null)
                throw new Exception("Conta precisa de um titular.");

            if (saldoInicial < 10.00m)
                throw new Exception("Saldo inicial deve ser maior que R$10,00.");

            _numero = numero;
            _titular = titular;
            _saldo = saldoInicial;
        }

        public string Numero => _numero;
        public decimal Saldo
        {
            get => _saldo;
            private set
            {
                if (value >= 0)
                    _saldo = value;
                else
                    throw new Exception("Saldo não pode ser negativo.");
            }
        }

        public Cliente Titular => _titular;

        public void Deposito(decimal valor)
        {
            if (valor <= 0)
                throw new Exception("O valor do depósito deve ser maior que zero.");

            _saldo += valor;
        }

        public void Saque(decimal valor)
        {
            decimal taxa = 10.10m;
            decimal total = valor + taxa;

            if (valor <= 0)
                throw new Exception("O valor do saque deve ser maior que zero.");

            if (total > _saldo)
                throw new Exception("Saldo insuficiente para saque com taxa.");

            _saldo -= total;
        }

        public void Transferir(decimal valor, Conta destino)
        {
            if (valor <= 0)
                throw new Exception("Valor da transferência deve ser positivo.");

            if (valor > _saldo)
                throw new Exception("Saldo insuficiente para transferência.");

            _saldo -= valor;
            destino.Deposito(valor);
        }

        public Conta(string numero, Cliente titular, decimal saldoInicial, Agencia agencia)
        {
            if (titular == null)
                throw new Exception("Conta precisa de um titular.");
            if (agencia == null)
                throw new Exception("Conta precisa pertencer a uma agência.");
            if (saldoInicial < 10.00m)
                throw new Exception("Saldo inicial deve ser maior que R$10,00.");

            _numero = numero;
            _titular = titular;
            _saldo = saldoInicial;
            Agencia = agencia;
        }

        public Agencia Agencia { get; private set; }

        public static string IdadeEmRomanos(int anoNascimento)
        {
            int idade = DateTime.Today.Year - anoNascimento;
            return ParaRomano(idade);
        }

        private static string ParaRomano(int numero)
        {
            if (numero <= 0) return "N/A";

        var mapa = new Dictionary<int, string> {

        {1000, "M"}, {900, "CM"}, {500, "D"}, {400, "CD"},
        {100, "C"}, {90, "XC"}, {50, "L"}, {40, "XL"},
        {10, "X"}, {9, "IX"}, {5, "V"}, {4, "IV"}, {1, "I"}
    };

            var romano = new StringBuilder();
            foreach (var item in mapa)
            {
                while (numero >= item.Key)
                {
                    romano.Append(item.Value);
                    numero -= item.Key;
                }
            }
            return romano.ToString();
        }
    }
}
