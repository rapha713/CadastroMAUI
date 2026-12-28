using System.Diagnostics.CodeAnalysis;
using SQLite;

namespace CadastroClientes.Models;

public class Localidades : IComStatus
{
    [PrimaryKey]
    public int Id { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string UF { get; set; } = "SP";
    public string Pais { get; set; } = "Brasil";
    public int Status { get; set; }

    [Ignore] public string CidadeUF => $"{Cidade} - {UF}";
    [Ignore] public bool Ativo => Status == 1;
    [Ignore] public bool Inativo => Status != 1;
    [Ignore] public string StatusTexto => Ativo ? "Ativo" : "Inativo";
}