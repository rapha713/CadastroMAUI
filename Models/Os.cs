using SQLite;

namespace CadastroClientes.Models
{
    [Table("OS")]
    public class Os
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int OS { get; set; }
        [NotNull]
        public int IdCliente { get; set; }
        [NotNull]
        public DateTime DtaEmissao { get; set; } = DateTime.Now;
        [NotNull]
        public int Aparelho { get; set; }
        public int Marca { get; set; }
        public string? Codigo { get; set; }
        public string? NroSerie { get; set; }
        public string? Defeito { get; set; }
        public string? CondAparelho { get; set; }
        public bool Garantia { get; set; }
        public string? Revenda { get; set; }
        public string? NroNf { get; set; }
        public DateTime DtaCompra { get; set; }
        public bool Acessorio { get; set; }
        public bool CaboAc { get; set; }
        public bool CR { get; set; }
        public bool Base { get; set; }
        public bool Suporte { get; set; }
        public bool CaixaAcust { get; set; }
        public string? Outros { get; set; }
        public bool Externo { get; set; }
        public string? Andamento { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public DateTime DtaRetirada { get; set; }
        public decimal ValorPago { get; set; }
        public string FormaPagamento { get; set; } = string.Empty;

        [Ignore]
        public string AcessoriosTexto
        {
            get
            {
                var itens = new List<string>();

                if (CaboAc) itens.Add("Cabo AC");
                if (CR) itens.Add("CR");
                if (Base) itens.Add("Base");
                if (Suporte) itens.Add("Suporte");
                if (CaixaAcust) itens.Add("Caixa Acústica");
                if (!string.IsNullOrWhiteSpace(Outros)) itens.Add(Outros.Trim());

                return itens.Count > 0 ? string.Join(", ", itens) : "S/Acessório";
            }
        }

        [Ignore]
        public string MarcaTexto => ListasDados.ObterMarca(Marca);

        [Ignore]
        public string AparelhoTexto
        {
            get
            {
                var aparelho = ListasDados.ObterAparelho(Aparelho);
                return string.IsNullOrWhiteSpace(Codigo) ? aparelho : $"{aparelho}  - {Codigo.Trim()}";
            }
        }

        [Ignore]
        public string MarcaAparelhoTexto
        {
            get
            {
                var aparelho = ListasDados.ObterAparelho(Aparelho);
                var marca = ListasDados.ObterMarca(Marca);

                return string.IsNullOrWhiteSpace(Codigo) ? aparelho : $"{aparelho} {marca} - {Codigo.Trim()}";
            }
        }

        [Ignore]
        public string AparelhoMarcaTexto
        {
            get
            {
                var aparelho = ListasDados.ObterAparelho(Aparelho);
                var marca = ListasDados.ObterMarca(Marca);

                return string.IsNullOrWhiteSpace(Codigo) ? aparelho : $"{aparelho} {marca}";
            }
        }
    }
    public class OsLista
    {
        public Os Os { get; }
        public Cliente Cliente { get; }

        public OsLista(Os os, Cliente cliente)
        {
            Os = os;
            Cliente = cliente;
        }

        public int OS => Os.OS;
        public int IdCliente => Os.IdCliente;
        public string Nome => Cliente.Nome;
        public string? Telefone => Cliente.Telefone;
        public DateTime DtaEmissao => Os.DtaEmissao;
        public string? Andamento => Os.Andamento;
        public string AparelhoTexto => Os.AparelhoTexto;
        public string MarcaAparelhoTexto => Os.MarcaAparelhoTexto;
        public string? Codigo => Os.Codigo;
        public string? NroSerie => Os.NroSerie;
        public string? Defeito => Os.Defeito;
        public DateTime DtaRetirada => Os.DtaRetirada;
        public string CidadeTexto => Cliente.CidadeTexto;
        public string AcessoriosTexto => Os.AcessoriosTexto;
    }
}
