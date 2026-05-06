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
        ValidarConta(conta);

        conta.Numero = GerarNumero();
        _contas.Add(conta);

        return conta;
    }

    public bool Atualizar(Conta contaAtualizada)
    {
        ValidarConta(contaAtualizada);

        var indice = _contas.FindIndex(conta => conta.Numero == contaAtualizada.Numero);

        if (indice < 0)
        {
            return false;
        }

        _contas[indice] = contaAtualizada;

        return true;
    }

    public bool Deletar(int numero)
    {
        var conta = ProcurarPorNumero(numero);

        if (conta is null)
        {
            return false;
        }

        _contas.Remove(conta);

        return true;
    }

    public bool Sacar(int numero, decimal valor)
    {
        var conta = ProcurarPorNumero(numero);

        if (conta is null)
        {
            return false;
        }

        return conta.Sacar(valor);
    }

    public bool Depositar(int numero, decimal valor)
    {
        var conta = ProcurarPorNumero(numero);

        if (conta is null)
        {
            return false;
        }

        return conta.Depositar(valor);
    }

    public bool Transferir(int numeroOrigem, int numeroDestino, decimal valor)
    {
        if (numeroOrigem == numeroDestino)
        {
            return false;
        }

        var origem = ProcurarPorNumero(numeroOrigem);
        var destino = ProcurarPorNumero(numeroDestino);

        if (origem is null || destino is null)
        {
            return false;
        }

        var saqueRealizado = origem.Sacar(valor);

        if (!saqueRealizado)
        {
            return false;
        }

        var depositoRealizado = destino.Depositar(valor);

        if (!depositoRealizado)
        {
            origem.Depositar(valor);
            return false;
        }

        return true;
    }

    private int GerarNumero()
    {
        return _proximoNumero++;
    }

    private static void ValidarConta(Conta conta)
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