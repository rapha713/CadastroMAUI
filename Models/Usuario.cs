using SQLite;

namespace CadastroClientes.Models
{
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int IdFuncionario { get; set; }
        public string Login { get; set; }
        public string Senha { get; set; }
        public int Status { get; set; }

        [Ignore] public bool Ativo => Status == 1;
        [Ignore] public bool Inativo => Status != 1;
        [Ignore] public string StatusTexto => Ativo ? "Ativo" : "Inativo";

    }
}