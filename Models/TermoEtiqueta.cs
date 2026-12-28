using SQLite;

namespace CadastroClientes.Models;

public enum TipoTermo { Codigo, Serie, Chave }

public class TermoEtiqueta
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public TipoTermo Tipo { get; set; }
    public string Texto { get; set; } = "";
}