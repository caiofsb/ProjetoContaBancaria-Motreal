using ContaBancaria.Models;

namespace ContaBancaria.Repository;

public interface ContaRepository
{
    Conta? ProcurarPorNumero(int numero);

    IReadOnlyList<Conta> ListarTodas();

    Conta Cadastrar(Conta conta);

    bool Atualizar(Conta conta);

    bool Deletar(int numero);

    bool Sacar(int numero, decimal valor);

    bool Depositar(int numero, decimal valor);

    bool Transferir(int numeroOrigem, int numeroDestino, decimal valor);

    IReadOnlyList<Transacao> ExibirExtrato(int numero);
}