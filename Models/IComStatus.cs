namespace CadastroClientes.Models
{
    public interface IComStatus
    {
        int Status { get; set; }
        bool Ativo { get; }
    }
}