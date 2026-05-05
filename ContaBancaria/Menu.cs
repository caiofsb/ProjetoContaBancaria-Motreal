using ContaBancaria.Controller;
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
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha uma opção: ");
            opcao = LerInteiro();

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 2:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 3:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 4:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 5:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 6:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 7:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 8:
                    Console.WriteLine("Funcionalidade a implementar.");
                    break;

                case 0:
                    Console.WriteLine("Sistema finalizado.");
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

    private static void ExibirCabecalho()
    {
        Console.Clear();

        Console.WriteLine(Cores.Ciano + "========================================" + Cores.Reset);
        Console.WriteLine(Cores.Ciano + "       SISTEMA CONTA BANCÁRIA           " + Cores.Reset);
        Console.WriteLine(Cores.Ciano + "========================================" + Cores.Reset);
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