using ContaBancaria.Controller;
using ContaBancaria.Models;
using ContaBancaria.Persistence;
using Xunit;

namespace ContaBancaria.Tests;

public class ContaControllerTests
{
    private static ContaController CriarControllerTeste()
    {
        var arquivo = Path.Combine(
            Path.GetTempPath(),
            $"contas-test-{Guid.NewGuid()}.json");

        return new ContaController(new ContaDataStore(arquivo));
    }

    [Fact]
    public void DeveCadastrarContaCorrente()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Ana", 100, 50));

        Assert.Equal(1, conta.Numero);
        Assert.Single(controller.ListarTodas());
    }

    [Fact]
    public void DeveCadastrarContaPoupanca()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaPoupanca(0, 456, "Bruno", 200, 10));

        Assert.Equal(1, conta.Numero);
        Assert.Equal(TipoConta.Poupanca, conta.Tipo);
        Assert.Single(controller.ListarTodas());
    }

    [Fact]
    public void NaoDeveCadastrarContaComTitularVazio()
    {
        var controller = CriarControllerTeste();

        var erro = Assert.Throws<ArgumentException>(() =>
            controller.Cadastrar(new ContaCorrente(0, 123, "", 100, 50)));

        Assert.Equal("O titular da conta é obrigatório.", erro.Message);
    }

    [Fact]
    public void NaoDeveCadastrarContaComSaldoNegativo()
    {
        var controller = CriarControllerTeste();

        var erro = Assert.Throws<ArgumentException>(() =>
            controller.Cadastrar(new ContaPoupanca(0, 123, "Caio", -100, 10)));

        Assert.Equal("O saldo inicial não pode ser negativo.", erro.Message);
    }

    [Fact]
    public void DeveBuscarContaPorNumero()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Dani", 100, 50));

        var contaEncontrada = controller.ProcurarPorNumero(conta.Numero);

        Assert.NotNull(contaEncontrada);
        Assert.Equal("Dani", contaEncontrada.Titular);
    }

    [Fact]
    public void DeveAtualizarContaExistente()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Eva", 100, 50));

        var contaAtualizada = new ContaCorrente(
            conta.Numero,
            999,
            "Eva Atualizada",
            conta.Saldo,
            200);

        var sucesso = controller.Atualizar(contaAtualizada);

        Assert.True(sucesso);

        var contaEncontrada = controller.ProcurarPorNumero(conta.Numero);

        Assert.NotNull(contaEncontrada);
        Assert.Equal(999, contaEncontrada.Agencia);
        Assert.Equal("Eva Atualizada", contaEncontrada.Titular);
    }

    [Fact]
    public void DeveDeletarContaExistente()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Felipe", 100, 50));

        var sucesso = controller.Deletar(conta.Numero);

        Assert.True(sucesso);
        Assert.Empty(controller.ListarTodas());
    }

    [Fact]
    public void DeveDepositarValorValido()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaPoupanca(0, 123, "Giovana", 100, 10));

        var sucesso = controller.Depositar(conta.Numero, 25);

        Assert.True(sucesso);
        Assert.Equal(125, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void NaoDeveDepositarValorNegativo()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaPoupanca(0, 123, "Helena", 100, 10));

        var sucesso = controller.Depositar(conta.Numero, -50);

        Assert.False(sucesso);
        Assert.Equal(100, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void DeveSacarComSaldoSuficiente()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaPoupanca(0, 123, "Igor", 100, 10));

        var sucesso = controller.Sacar(conta.Numero, 40);

        Assert.True(sucesso);
        Assert.Equal(60, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void ContaCorrenteDeveSacarUsandoLimite()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Julia", 100, 50));

        var sucesso = controller.Sacar(conta.Numero, 130);

        Assert.True(sucesso);
        Assert.Equal(-30, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void NaoDeveSacarSemSaldoSuficiente()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaPoupanca(0, 123, "Kaua", 100, 10));

        var sucesso = controller.Sacar(conta.Numero, 150);

        Assert.False(sucesso);
        Assert.Equal(100, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void DeveTransferirEntreContasExistentes()
    {
        var controller = CriarControllerTeste();

        var origem = controller.Cadastrar(
            new ContaCorrente(0, 123, "Laura", 200, 0));

        var destino = controller.Cadastrar(
            new ContaPoupanca(0, 123, "Mateus", 50, 15));

        var sucesso = controller.Transferir(origem.Numero, destino.Numero, 80);

        Assert.True(sucesso);
        Assert.Equal(120, controller.ProcurarPorNumero(origem.Numero)!.Saldo);
        Assert.Equal(130, controller.ProcurarPorNumero(destino.Numero)!.Saldo);
    }

    [Fact]
    public void NaoDeveTransferirParaMesmaConta()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Nina", 200, 0));

        var sucesso = controller.Transferir(conta.Numero, conta.Numero, 50);

        Assert.False(sucesso);
        Assert.Equal(200, controller.ProcurarPorNumero(conta.Numero)!.Saldo);
    }

    [Fact]
    public void DeveGerarExtratoAposMovimentacoes()
    {
        var controller = CriarControllerTeste();

        var conta = controller.Cadastrar(
            new ContaCorrente(0, 123, "Otavio", 100, 0));

        controller.Depositar(conta.Numero, 50);
        controller.Sacar(conta.Numero, 20);

        var extrato = controller.ExibirExtrato(conta.Numero);

        Assert.Equal(2, extrato.Count);
    }

    [Fact]
    public void DevePersistirContasEmArquivoJson()
    {
        var arquivo = Path.Combine(
            Path.GetTempPath(),
            $"contas-persistencia-{Guid.NewGuid()}.json");

        var primeiroController = new ContaController(new ContaDataStore(arquivo));

        var conta = primeiroController.Cadastrar(
            new ContaCorrente(0, 123, "Paula", 100, 50));

        primeiroController.Depositar(conta.Numero, 25);

        var segundoController = new ContaController(new ContaDataStore(arquivo));

        var contaCarregada = segundoController.ProcurarPorNumero(conta.Numero);

        Assert.NotNull(contaCarregada);
        Assert.Equal("Paula", contaCarregada.Titular);
        Assert.Equal(125, contaCarregada.Saldo);
    }
}