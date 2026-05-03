namespace ContaBancaria.Models;

public abstract class Conta
{
    public int Numero { get; set; }
    public int Agencia { get; set; }
    public TipoConta Tipo { get; protected set; }
    public string Titular { get; set; }
    public decimal Saldo { get; protected set; }

    protected Conta(int numero, int agencia, TipoConta tipo, string titular, decimal saldo)
    {
        Numero = numero;
        Agencia = agencia;
        Tipo = tipo;
        Titular = titular;
        Saldo = saldo;
    }

    public virtual bool Depositar(decimal valor)
    {
        if (valor <= 0) return false;

        Saldo += valor;
        return true;
    }

    public virtual bool Sacar(decimal valor)
    {
        if (valor <= 0 || Saldo < valor) return false;

        Saldo -= valor;
        return true;
    }

    public virtual string Visualizar()
    {
        return $"Conta: {Numero}\nAgencia: {Agencia}\nTipo: {Tipo}\nTitular: {Titular}\nSaldo: {Saldo:C}";
    }
}