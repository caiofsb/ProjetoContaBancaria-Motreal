using ContaBancaria.Models;
using ContaBancaria.Persistence;
using ContaBancaria.Repository;

namespace ContaBancaria.Controller;

public class ContaController : ContaRepository
{
    private readonly List<Conta> _contas = new();
    private readonly List<Transacao> _transacoes = new();
    private readonly ContaDataStore _dataStore;

    private int _proximoNumero = 1;
    private int _proximoIdTransacao = 1;

    public ContaController(ContaDataStore? dataStore = null)
    {
        _dataStore = dataStore ?? new ContaDataStore();
        CarregarDados();
    }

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

        SalvarDados();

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

        SalvarDados();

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

        _transacoes.RemoveAll(transacao =>
            transacao.ContaOrigem == numero ||
            transacao.ContaDestino == numero);

        SalvarDados();

        return true;
    }

    public bool Sacar(int numero, decimal valor)
    {
        var conta = ProcurarPorNumero(numero);

        if (conta is null)
        {
            return false;
        }

        var sucesso = conta.Sacar(valor);

        if (!sucesso)
        {
            return false;
        }

        RegistrarTransacao(
            TipoTransacao.Saque,
            valor,
            numero,
            null,
            "Saque realizado");

        SalvarDados();

        return true;
    }

    public bool Depositar(int numero, decimal valor)
    {
        var conta = ProcurarPorNumero(numero);

        if (conta is null)
        {
            return false;
        }

        var sucesso = conta.Depositar(valor);

        if (!sucesso)
        {
            return false;
        }

        RegistrarTransacao(
            TipoTransacao.Deposito,
            valor,
            numero,
            null,
            "Depósito realizado");

        SalvarDados();

        return true;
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

        RegistrarTransacao(
            TipoTransacao.TransferenciaEnviada,
            valor,
            numeroOrigem,
            numeroDestino,
            "Transferência enviada");

        RegistrarTransacao(
            TipoTransacao.TransferenciaRecebida,
            valor,
            numeroDestino,
            numeroOrigem,
            "Transferência recebida");

        SalvarDados();

        return true;
    }

    public IReadOnlyList<Transacao> ExibirExtrato(int numero)
    {
        return _transacoes
            .Where(transacao =>
                transacao.ContaOrigem == numero ||
                transacao.ContaDestino == numero)
            .OrderBy(transacao => transacao.Data)
            .ToList()
            .AsReadOnly();
    }

    private int GerarNumero()
    {
        return _proximoNumero++;
    }

    private void RegistrarTransacao(
        TipoTransacao tipo,
        decimal valor,
        int contaOrigem,
        int? contaDestino,
        string descricao)
    {
        _transacoes.Add(new Transacao
        {
            Id = _proximoIdTransacao++,
            Data = DateTime.Now,
            Tipo = tipo,
            Valor = valor,
            ContaOrigem = contaOrigem,
            ContaDestino = contaDestino,
            Descricao = descricao
        });
    }

    private void CarregarDados()
    {
        var banco = _dataStore.Carregar();

        _proximoNumero = Math.Max(1, banco.ProximoNumero);
        _proximoIdTransacao = Math.Max(1, banco.ProximoIdTransacao);

        _contas.Clear();
        _contas.AddRange(banco.Contas.Select(dto => dto.ToModel()));

        _transacoes.Clear();
        _transacoes.AddRange(banco.Transacoes);
    }

    private void SalvarDados()
    {
        _dataStore.Salvar(
            _proximoNumero,
            _proximoIdTransacao,
            _contas,
            _transacoes);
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