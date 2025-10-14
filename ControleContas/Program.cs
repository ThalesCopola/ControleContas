using ControleClientes;
using controleContas;
using ControleContas;
using System;

class Program
{
    static void Main(string[] args)
    {
        // banco e agência
        Banco banco1 = new Banco("Banco Central", "001");
        Agencia agencia1 = new Agencia("123", "27260-000", "(24) 99999-9999", banco1);

        // clientes humanos
        Cliente cliente1 = new Cliente();
        cliente1.Nome = "Maria Silva";
        cliente1.Cpf = "12345678901";
        cliente1.AnoNascimento = 1990;

        Cliente cliente2 = new Cliente();
        cliente2.Nome = "João Souza";
        cliente2.Cpf = "98765432100";
        cliente2.AnoNascimento = 1985;

        // cliente Orc 
        OrcCliente orc = new OrcCliente();
        orc.Nome = "Mario";
        orc.Cpf = "orc001"; 
        orc.AnoNascimento = 1725; 

        // contas com saldo inicial e agência
        Conta conta1 = null;
        Conta conta2 = null;
        Conta contaOrc = null;

        try
        {
            conta1 = new Conta("1234", cliente1, 1234.5m, agencia1);
            conta2 = new Conta("654321", cliente2, 2341.42m, agencia1);
            contaOrc = new Conta("9999", orc, 3000m, agencia1);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao criar conta: " + ex.Message);
            return;
        }

        // operações 
        try
        {
            conta1.Deposito(500);
            conta2.Saque(1000);
            contaOrc.Saque(500);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro em operação bancária: " + ex.Message);
        }

        // saldos
        Console.WriteLine($"\nSaldo da conta {conta1.Numero}: R${conta1.Saldo}");
        Console.WriteLine($"Saldo da conta {conta2.Numero}: R${conta2.Saldo}");
        Console.WriteLine($"Saldo da conta {contaOrc.Numero}: R${contaOrc.Saldo}");

        // saldo total
        decimal saldoTotal = conta1.Saldo + conta2.Saldo + contaOrc.Saldo;
        Console.WriteLine($"\nSaldo total das contas: R${saldoTotal}");

        // conta com maior saldo
        string maiorSaldoConta = (conta1.Saldo > conta2.Saldo && conta1.Saldo > contaOrc.Saldo) ? conta1.Numero :
                                 (conta2.Saldo > contaOrc.Saldo) ? conta2.Numero : contaOrc.Numero;
        Console.WriteLine($"Conta com maior saldo: {maiorSaldoConta}");

        // transferência
        try
        {
            conta1.Transferir(250, conta2);
            Console.WriteLine($"\nTransferência realizada com sucesso.");
            Console.WriteLine($"Saldo da conta origem ({conta1.Numero}): R${conta1.Saldo}");
            Console.WriteLine($"Saldo da conta destino ({conta2.Numero}): R${conta2.Saldo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro na transferência: " + ex.Message);
        }

        // exibindo dados  
        Console.WriteLine($"\nTitular da conta1: {conta1.Titular.Nome}");
        Console.WriteLine($"Titular da conta2: {conta2.Titular.Nome}");
        Console.WriteLine($"Titular da contaOrc: {contaOrc.Titular.Nome}");

        // idades em romanos
        Console.WriteLine($"\nIdade de {cliente1.Nome} em romanos: {Conta.IdadeEmRomanos(cliente1.AnoNascimento)}");
        Console.WriteLine($"Idade de {cliente2.Nome} em romanos: {Conta.IdadeEmRomanos(cliente2.AnoNascimento)}");
        Console.WriteLine($"Idade de {orc.Nome} em romanos: {Conta.IdadeEmRomanos(orc.AnoNascimento)}");
    }
}
