using ContaBancaria.Models;

namespace ContaBancaria.Persistence;

public class BancoDadosDto
{
    public int ProximoNumero { get; set; } = 1;
    public int ProximoIdTransacao { get; set; } = 1;
    public List<ContaDto> Contas { get; set; } = new();
    public List<Transacao> Transacoes { get; set; } = new();
}

public class ContaDto
{
    public int Numero { get; set; }
    public int Agencia { get; set; }
    public TipoConta Tipo { get; set; }
    public string Titular { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public decimal Limite { get; set; }
    public int Aniversario { get; set; }

    public static ContaDto FromModel(Conta conta)
    {
        return conta switch
        {
            ContaCorrente corrente => new ContaDto
            {
                Numero = corrente.Numero,
                Agencia = corrente.Agencia,
                Tipo = corrente.Tipo,
                Titular = corrente.Titular,
                Saldo = corrente.Saldo,
                Limite = corrente.Limite
            },

            ContaPoupanca poupanca => new ContaDto
            {
                Numero = poupanca.Numero,
                Agencia = poupanca.Agencia,
                Tipo = poupanca.Tipo,
                Titular = poupanca.Titular,
                Saldo = poupanca.Saldo,
                Aniversario = poupanca.Aniversario
            },

            _ => throw new InvalidOperationException("Tipo de conta não suportado.")
        };
    }

    public Conta ToModel()
    {
        return Tipo switch
        {
            TipoConta.Corrente => new ContaCorrente(Numero, Agencia, Titular, Saldo, Limite),
            TipoConta.Poupanca => new ContaPoupanca(Numero, Agencia, Titular, Saldo, Aniversario),
            _ => throw new InvalidOperationException("Tipo de conta inválido.")
        };
    }
}