using System.Text.Json;
using ContaBancaria.Models;

namespace ContaBancaria.Persistence;

public class ContaDataStore
{
    private readonly string _arquivo;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public ContaDataStore(string arquivo = "Data/contas.json")
    {
        _arquivo = arquivo;
    }

    public BancoDadosDto Carregar()
    {
        if (!File.Exists(_arquivo))
        {
            return new BancoDadosDto();
        }

        var json = File.ReadAllText(_arquivo);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new BancoDadosDto();
        }

        return JsonSerializer.Deserialize<BancoDadosDto>(json, _jsonOptions)
            ?? new BancoDadosDto();
    }

    public void Salvar(
        int proximoNumero,
        int proximoIdTransacao,
        IEnumerable<Conta> contas,
        IEnumerable<Transacao> transacoes)
    {
        var pasta = Path.GetDirectoryName(_arquivo);

        if (!string.IsNullOrWhiteSpace(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        var banco = new BancoDadosDto
        {
            ProximoNumero = proximoNumero,
            ProximoIdTransacao = proximoIdTransacao,
            Contas = contas.Select(ContaDto.FromModel).ToList(),
            Transacoes = transacoes.ToList()
        };

        var json = JsonSerializer.Serialize(banco, _jsonOptions);
        File.WriteAllText(_arquivo, json);
    }
}