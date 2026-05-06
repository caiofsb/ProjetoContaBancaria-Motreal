namespace ContaBancaria.Models;

public class Transacao
{
    public int Id { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public int ContaOrigem { get; set; }
    public int? ContaDestino { get; set; }
    public string Descricao { get; set; } = string.Empty;

    public override string ToString()
    {
        var destino = ContaDestino.HasValue
            ? $" | Destino: {ContaDestino}"
            : string.Empty;

        return $"#{Id} | {Data:dd/MM/yyyy HH:mm} | {Tipo} | Valor: {Valor:C} | Origem: {ContaOrigem}{destino} | {Descricao}";
    }
}