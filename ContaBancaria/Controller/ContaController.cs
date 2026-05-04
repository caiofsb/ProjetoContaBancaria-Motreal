using ContaBancaria.Models;
using ContaBancaria.Repository;

namespace ContaBancaria.Controller;

public class ContaController : ContaRepository
{
    private readonly List<Conta> _contas = new();
    private int _proximoNumero = 1;

    public Conta? ProcurarPorNumero(int numero)
    {
        return _contas.FirstOrDefault(conta => conta.Numero == numero);
    }

    public IReadOnlyList<Conta> ListarTodas()
    {
        return _contas.AsReadOnly();
    }

    public Conta Cadastrar(Conta conta)
    {
        ValidarContaParaCadastro(conta);

        conta.Numero = GerarNumero();
        _contas.Add(conta);

        return conta;
    }

    public bool Atualizar(Conta contaAtualizada)
    {
        return false;
    }

    public bool Deletar(int numero)
    {
        return false;
    }

    public bool Sacar(int numero, decimal valor)
    {
        return false;
    }

    public bool Depositar(int numero, decimal valor)
    {
        return false;
    }

    public bool Transferir(int numeroOrigem, int numeroDestino, decimal valor)
    {
        return false;
    }

    private int GerarNumero()
    {
        return _proximoNumero++;
    }

    private static void ValidarContaParaCadastro(Conta conta)
    {
        if (conta.Agencia <= 0)
        {
            throw new ArgumentException("A agência deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(conta.Titular))
        {
            throw new ArgumentException("O titular da conta é obrigatório.");
        }

        if (conta.Saldo < 0)
        {
            throw new ArgumentException("O saldo inicial não pode ser negativo.");
        }
    }
}