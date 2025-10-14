using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleContas
{
    class Banco
    {
        public string Nome { get; set; }
        public string Numero { get; set; }

        public Banco(string nome, string numero)
        {
            Nome = nome;
            Numero = numero;
        }
    }

    class Agencia
    {
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Telefone { get; set; }
        public Banco Banco { get; set; }

        public Agencia(string numero, string cep, string telefone, Banco banco)
        {
            Numero = numero;
            Cep = cep;
            Telefone = telefone;
            Banco = banco;
        }
    }
}
