using SQLite;

namespace CadastroClientes.Models;

[Table("Clientes")]
public class Cliente
{
    [NotNull]
    public Guid Id { get; set; }
    [PrimaryKey, AutoIncrement]
    public int IdCliente { get; set; }
    [NotNull]
    public string Nome { get; set; }
    [NotNull]
    public string Telefone { get; set; }
    public string? Endereco { get; set; }
    public string? Bairro { get; set; }
    public int Cidade { get; set; }
    public int? CEP { get; set; }
    [Ignore]
    public string CidadeTexto => ListasDados.ObterCidade(Cidade);
}