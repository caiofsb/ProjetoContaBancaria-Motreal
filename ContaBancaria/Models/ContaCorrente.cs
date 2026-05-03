namespace ContaBancaria.Models;

public class ContaCorrente : Conta
{
    public decimal Limite { get; set; }

    public ContaCorrente(int numero, int agencia, string titular, decimal saldo, decimal limite)
        : base(numero, agencia, TipoConta.Corrente, titular, saldo)
    {
        Limite = limite;
    }

    public override bool Sacar(decimal valor)
    {
        if (valor <= 0 || Saldo + Limite < valor) return false;

        Saldo -= valor;
        return true;
    }

    public override string Visualizar()
    {
        return base.Visualizar() + $"\nLimite: {Limite:C}";
    }
}