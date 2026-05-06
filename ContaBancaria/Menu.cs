using ContaBancaria.Controller;
using ContaBancaria.Models;
using ContaBancaria.Util;

namespace ContaBancaria;

public class Menu
{
    private static readonly ContaController Controller = new();

    public static void Main(string[] args)
    {
        int opcao;

        do
        {
            ExibirCabecalho();

            Console.WriteLine("1 - Criar conta");
            Console.WriteLine("2 - Listar contas");
            Console.WriteLine("3 - Buscar conta por número");
            Console.WriteLine("4 - Atualizar conta");
            Console.WriteLine("5 - Apagar conta");
            Console.WriteLine("6 - Sacar");
            Console.WriteLine("7 - Depositar");
            Console.WriteLine("8 - Transferir");
            Console.WriteLine("9 - Ver extrato");
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha uma opção: ");
            opcao = LerInteiro();

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    CriarConta();
                    break;

                case 2:
                    ListarContas();
                    break;

                case 3:
                    BuscarConta();
                    break;

                case 4:
                    AtualizarConta();
                    break;

                case 5:
                    ApagarConta();
                    break;

                case 6:
                    Sacar();
                    break;

                case 7:
                    Depositar();
                    break;

                case 8:
                    Transferir();
                    break;

                case 0:
                    Console.WriteLine("Sistema finalizado.");
                    break;

                case 9:
                    VerExtrato();
                    break;

                default:
                    ExibirErro("Opção inválida.");
                    break;
            }

            if (opcao != 0)
            {
                Pausar();
            }

        } while (opcao != 0);
    }

    private static void CriarConta()
    {
        Console.WriteLine("CRIAR CONTA\n");

        Console.Write("Agência: ");
        var agencia = LerInteiro();

        Console.Write("Titular: ");
        var titular = Console.ReadLine() ?? string.Empty;

        Console.Write("Saldo inicial: ");
        var saldo = LerDecimal();

        Console.Write("Tipo da conta (1 - Corrente | 2 - Poupança): ");
        var tipo = LerInteiro();

        Conta conta;

        if (tipo == (int)TipoConta.Corrente)
        {
            Console.Write("Limite: ");
            var limite = LerDecimal();

            conta = new ContaCorrente(0, agencia, titular, saldo, limite);
        }
        else if (tipo == (int)TipoConta.Poupanca)
        {
            Console.Write("Dia de aniversário da poupança: ");
            var aniversario = LerInteiro();

            conta = new ContaPoupanca(0, agencia, titular, saldo, aniversario);
        }
        else
        {
            ExibirErro("Tipo de conta inválido.");
            return;
        }

        try
        {
            var contaCriada = Controller.Cadastrar(conta);
            ExibirSucesso($"Conta criada com sucesso. Número: {contaCriada.Numero}");
        }
        catch (ArgumentException erro)
        {
            ExibirErro(erro.Message);
        }
    }

    private static void ListarContas()
    {
        Console.WriteLine("LISTAR CONTAS\n");

        var contas = Controller.ListarTodas();

        if (!contas.Any())
        {
            Console.WriteLine("Nenhuma conta cadastrada.");
            return;
        }

        foreach (var conta in contas)
        {
            Console.WriteLine(conta.Visualizar());
            Console.WriteLine("----------------------------------------");
        }
    }

    private static void BuscarConta()
    {
        Console.Write("Digite o número da conta: ");
        var numero = LerInteiro();

        var conta = Controller.ProcurarPorNumero(numero);

        if (conta is null)
        {
            ExibirErro("Conta não encontrada.");
            return;
        }

        Console.WriteLine(conta.Visualizar());
    }

    private static void AtualizarConta()
    {
        Console.Write("Número da conta que deseja atualizar: ");
        var numero = LerInteiro();

        var contaExistente = Controller.ProcurarPorNumero(numero);

        if (contaExistente is null)
        {
            ExibirErro("Conta não encontrada.");
            return;
        }

        Console.Write("Nova agência: ");
        var agencia = LerInteiro();

        Console.Write("Novo titular: ");
        var titular = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(titular))
        {
            titular = contaExistente.Titular;
        }

        Conta contaAtualizada;

        if (contaExistente is ContaCorrente corrente)
        {
            Console.Write("Novo limite: ");
            var limite = LerDecimal();

            contaAtualizada = new ContaCorrente(
                numero,
                agencia,
                titular,
                corrente.Saldo,
                limite);
        }
        else if (contaExistente is ContaPoupanca poupanca)
        {
            Console.Write("Novo aniversário da poupança: ");
            var aniversario = LerInteiro();

            contaAtualizada = new ContaPoupanca(
                numero,
                agencia,
                titular,
                poupanca.Saldo,
                aniversario);
        }
        else
        {
            ExibirErro("Tipo de conta inválido.");
            return;
        }

        try
        {
            var sucesso = Controller.Atualizar(contaAtualizada);

            if (sucesso)
            {
                ExibirSucesso("Conta atualizada com sucesso.");
            }
            else
            {
                ExibirErro("Não foi possível atualizar a conta.");
            }
        }
        catch (ArgumentException erro)
        {
            ExibirErro(erro.Message);
        }
    }

    private static void ApagarConta()
    {
        Console.Write("Número da conta que deseja apagar: ");
        var numero = LerInteiro();

        var sucesso = Controller.Deletar(numero);

        if (sucesso)
        {
            ExibirSucesso("Conta apagada com sucesso.");
        }
        else
        {
            ExibirErro("Conta não encontrada.");
        }
    }
    private static void Sacar()
    {
        Console.Write("Número da conta: ");
        var numero = LerInteiro();

        Console.Write("Valor do saque: ");
        var valor = LerDecimal();

        var sucesso = Controller.Sacar(numero, valor);

        if (sucesso)
        {
            ExibirSucesso("Saque realizado com sucesso.");
        }
        else
        {
            ExibirErro("Saque não realizado. Verifique conta, valor e saldo.");
        }
    }

    private static void Depositar()
    {
        Console.Write("Número da conta: ");
        var numero = LerInteiro();

        Console.Write("Valor do depósito: ");
        var valor = LerDecimal();

        var sucesso = Controller.Depositar(numero, valor);

        if (sucesso)
        {
            ExibirSucesso("Depósito realizado com sucesso.");
        }
        else
        {
            ExibirErro("Depósito não realizado. Verifique conta e valor.");
        }
    }

    private static void Transferir()
    {
        Console.Write("Conta de origem: ");
        var origem = LerInteiro();

        Console.Write("Conta de destino: ");
        var destino = LerInteiro();

        Console.Write("Valor da transferência: ");
        var valor = LerDecimal();

        var sucesso = Controller.Transferir(origem, destino, valor);

        if (sucesso)
        {
            ExibirSucesso("Transferência realizada com sucesso.");
        }
        else
        {
            ExibirErro("Transferência não realizada. Verifique contas, valor e saldo.");
        }
    }
    private static void VerExtrato()
    {
        Console.Write("Número da conta: ");
        var numero = LerInteiro();

        if (Controller.ProcurarPorNumero(numero) is null)
        {
            ExibirErro("Conta não encontrada.");
            return;
        }

        var extrato = Controller.ExibirExtrato(numero);

        Console.WriteLine($"EXTRATO DA CONTA {numero}\n");

        if (!extrato.Any())
        {
            Console.WriteLine("Nenhuma transação encontrada.");
            return;
        }

        foreach (var transacao in extrato)
        {
            Console.WriteLine(transacao);
        }
    }

    private static int LerInteiro()
    {
        while (true)
        {
            var entrada = Console.ReadLine();

            if (int.TryParse(entrada, out var valor))
            {
                return valor;
            }

            ExibirErro("Digite um número inteiro válido: ", manterNaLinha: true);
        }
    }

    private static decimal LerDecimal()
    {
        while (true)
        {
            var entrada = Console.ReadLine();

            if (decimal.TryParse(entrada, out var valor))
            {
                return valor;
            }

            ExibirErro("Digite um valor decimal válido: ", manterNaLinha: true);
        }
    }

    private static void ExibirCabecalho()
    {
        Console.Clear();

        Console.WriteLine(Cores.Ciano + "========================================" + Cores.Reset);
        Console.WriteLine(Cores.Ciano + "       SISTEMA CONTA BANCÁRIA           " + Cores.Reset);
        Console.WriteLine(Cores.Ciano + "========================================" + Cores.Reset);
    }

    private static void ExibirSucesso(string mensagem)
    {
        Console.WriteLine(Cores.Verde + mensagem + Cores.Reset);
    }

    private static void ExibirErro(string mensagem, bool manterNaLinha = false)
    {
        if (manterNaLinha)
        {
            Console.Write(Cores.Vermelho + mensagem + Cores.Reset);
        }
        else
        {
            Console.WriteLine(Cores.Vermelho + mensagem + Cores.Reset);
        }
    }

    private static void Pausar()
    {
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }
}