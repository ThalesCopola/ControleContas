using System;
using System.Collections.Generic;
using System.Text;

namespace ControleClientes
{
    class Cliente
    {
        protected string _nome;
        protected string _cpf;
        protected int _anoNascimento;

        public virtual string Nome
        {
            get => _nome;
            set => _nome = value;
        }

        public virtual string Cpf
        {
            get => _cpf;
            set
            {
                if (value.Length != 11 || !long.TryParse(value, out _))
                    throw new Exception("CPF deve ter 11 dígitos numéricos.");

                _cpf = value;
            }
        }

        public virtual int AnoNascimento
        {
            get => _anoNascimento;
            set
            {
                var dataNascimento = new DateTime(value, 1, 1);
                int idade = (DateTime.Today - dataNascimento).Days / 365;

                if (idade <= 18)
                    throw new Exception("Cliente deve ter mais de 18 anos.");

                _anoNascimento = value;
            }
        }
    }

    class OrcCliente : Cliente
    {
        public override string Cpf
        {
            get => _cpf;
            set => _cpf = value; 
        }

        public override int AnoNascimento
        {
            get => _anoNascimento;
            set
            {
                int idade = DateTime.Today.Year - value;

                if (idade < 18 || idade > 300)
                    throw new Exception("Orc deve ter entre 18 e 300 anos.");

                _anoNascimento = value;
            }
        }
    }
}
