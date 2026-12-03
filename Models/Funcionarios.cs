using SQLite;

namespace CadastroClientes.Models
{
    public class Funcionarios
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int Funcao { get; set; }
        public string Nome { get; set; }
        public string Documento { get; set; } = string.Empty;
        public int Status { get; set; }

        [Ignore] public bool Ativo => Status == 1;
        [Ignore] public bool Inativo => Status != 1;
        [Ignore] public string StatusTexto => Ativo ? "Ativo" : "Inativo";

        [Ignore]
        public string FuncaoTexto => Funcao switch
        {
            1 => "Administrador",
            2 => "Técnico",
            3 => "Externo",
            4 => "Atendente",
            _ => string.Empty
        };
    }
}