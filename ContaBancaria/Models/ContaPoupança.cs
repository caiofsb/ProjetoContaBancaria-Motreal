namespace ContaBancaria.Models;

public class ContaPoupanca : Conta
{
    public int Aniversario { get; set; }

    public ContaPoupanca(int numero, int agencia, string titular, decimal saldo, int aniversario)
        : base(numero, agencia, TipoConta.Poupanca, titular, saldo)
    {
        Aniversario = aniversario;
    }

    public override string Visualizar()
    {
        return base.Visualizar() + $"\nAniversario: dia {Aniversario}";
    }
}