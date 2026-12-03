using CadastroClientes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CadastroClientes.Services
{
    public static class Sessao
    {
        public static int IdUsuario { get; private set; }
        public static int IdFuncionario { get; private set; }
        public static string Nome { get; private set; } = string.Empty;
        public static int Funcao { get; private set; }

        public static bool EstaLogado => IdUsuario > 0;

        public static bool EhAdministrador => Funcao == (int)FuncaoFuncionario.Administrador;
        public static bool EhTecnico => Funcao == (int)FuncaoFuncionario.Tecnico;
        public static bool EhExterno => Funcao == (int)FuncaoFuncionario.Externo;
        public static bool EhAtendente => Funcao == (int)FuncaoFuncionario.Atendente;

        public static void Iniciar(Usuario usuario, Funcionarios funcionario)
        {
            IdUsuario = usuario.Id;
            IdFuncionario = funcionario.Id;
            Nome = funcionario.Nome;
            Funcao = funcionario.Funcao;
        }

        public static void Encerrar()
        {
            IdUsuario = 0;
            IdFuncionario = 0;
            Nome = string.Empty;
            Funcao = 0;
        }
    }
}
