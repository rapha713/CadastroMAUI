using CadastroClientes.Data;
using CadastroClientes.Models;
using CadastroClientes.Services;
using System.Globalization;

namespace CadastroClientes.Views;

public partial class FuncionarioPage : ContentPage
{
    private const double LarguraMinimaDesktop = 700;

    private readonly BancoLocal _bancoLocal;
    private readonly ApiService _apiService;
    //private readonly SincronizacaoService _sincronizacao;
    private List<Funcionarios> _todosFuncionarios = new();
    private List<Funcionarios> _funcionariosFiltrados = new();
    private Funcionarios? _funcionarioNovaEditar;
    private Usuario? _usuarioNovaEditar;
    private bool? _compacto;
    public FuncionarioPage(BancoLocal bancoLocal, ApiService apiService)
    {
        InitializeComponent();
        _bancoLocal = bancoLocal;
        _apiService = apiService;

        var info = DeviceDisplay.Current.MainDisplayInfo;
        double larguraDp = info.Width / info.Density;
        _compacto = larguraDp < LarguraMinimaDesktop;
        AplicarLayout(_compacto.Value);

        AplicarPermissoes();
        //_sincronizacao = sincronizacao;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ListaFuncionarioAsync(online: false);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

    protected override bool OnBackButtonPressed()
    {
        if (_compacto == true && Menu.IsVisible)
        {
            FecharMenu();
            return true;
        }

        _ = VoltarParaClientesAsync();
        return true;
    }

    private async Task VoltarParaClientesAsync()
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private async void AplicarPermissoes()
    {
        if (!Sessao.EhAdministrador)
        {
            await Shell.Current.GoToAsync(nameof(ClientesPage));
            return;
        }
    }

    private void OnDocumentoCompleted(object sender, EventArgs e) => eLogin.Focus();
    private void OnLoginCompleted(object sender, EventArgs e) => eSenha.Focus();

    #region PC/Celular
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0)
            return;

        bool compacto = width < LarguraMinimaDesktop;

        if (compacto == _compacto)
            return;

        _compacto = compacto;
        AplicarLayout(compacto);
    }

    private void AplicarLayout(bool compacto)
    {
        if (compacto)
        {
            Raiz.ColumnDefinitions = CriarColunas(GridLength.Star);
            Raiz.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Star);

            Posicionar(BarraTopo, new(0, 0, 1));
            Posicionar(Conteudo, new(1, 0, 1));

            Posicionar(Menu, new(0, 0, 1));
            Grid.SetRowSpan(Menu, 2);
            Menu.WidthRequest = 260;
            Menu.HorizontalOptions = LayoutOptions.Start;
            Menu.IsVisible = false;

            Posicionar(FundoMenu, new(0, 0, 1));
            Grid.SetRowSpan(FundoMenu, 2);
            FundoMenu.IsVisible = false;

            BarraTopo.IsVisible = true;

            Conteudo.Padding = new Thickness(15);
            Conteudo.RowSpacing = 16;

            MenuItens.Orientation = StackOrientation.Vertical;
            MenuScroll.Orientation = ScrollOrientation.Vertical;

            Logo.IsVisible = true;
            TituloMenu.IsVisible = true;
            lblFuncionario.IsVisible = false;
            LogoFuncionario.IsVisible = true;

            btnAddFunc.Text = "+ Funcionário";
        }
        else
        {
            Raiz.ColumnDefinitions = CriarColunas(new GridLength(240), GridLength.Star);
            Raiz.RowDefinitions = CriarLinhas(GridLength.Star);

            BarraTopo.IsVisible = false;
            FundoMenu.IsVisible = false;

            Posicionar(Menu, new(0, 0, 1));
            Grid.SetRowSpan(Menu, 1);
            Menu.WidthRequest = -1;
            Menu.HorizontalOptions = LayoutOptions.Fill;
            Menu.IsVisible = true;

            Posicionar(Conteudo, new(0, 1, 1));

            Menu.Padding = new Thickness(20);
            Conteudo.Padding = new Thickness(30);
            Conteudo.RowSpacing = 24;

            MenuItens.Orientation = StackOrientation.Vertical;
            MenuScroll.Orientation = ScrollOrientation.Vertical;

            Logo.IsVisible = true;
            TituloMenu.IsVisible = true;
            lblFuncionario.IsVisible = true;
            LogoFuncionario.IsVisible = false;

            btnAddFunc.Text = "+ Novo Funcionário";
        }
    }

    private readonly record struct Posicao(int Linha, int Coluna, int Span);

    private static void Posicionar(View view, Posicao p)
    {
        Grid.SetRow(view, p.Linha);
        Grid.SetColumn(view, p.Coluna);
        Grid.SetColumnSpan(view, p.Span);
    }

    private static RowDefinitionCollection CriarLinhas(params GridLength[] alturas)
    {
        var linhas = new RowDefinitionCollection();
        foreach (var h in alturas)
            linhas.Add(new RowDefinition(h));
        return linhas;
    }

    private static ColumnDefinitionCollection CriarColunas(params GridLength[] larguras)
    {
        var colunas = new ColumnDefinitionCollection();
        foreach (var l in larguras)
            colunas.Add(new ColumnDefinition(l));
        return colunas;
    }

    private void OnAbrirMenuClicked(object sender, EventArgs e)
    {
        FundoMenu.IsVisible = true;
        Menu.IsVisible = true;
    }

    private void OnFecharMenuTapped(object sender, TappedEventArgs e) => FecharMenu();

    private void FecharMenu()
    {
        FundoMenu.IsVisible = false;
        if (_compacto == true)
            Menu.IsVisible = false;
    }
    #endregion

    private async void btnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private async void OnPaginaInicialClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private async void OnOrdemServicoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
    }

    private async void OnConfiguracaoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ConfiguracaoPage));
    }

    private async void OnSairClicked(object sender, EventArgs e)
    {
        bool ok = await DisplayAlertAsync("Sair", "Deseja realmente fechar o programa?", "Sim", "Não");
        if (!ok) return;

        Application.Current?.Quit();
    }

    private async Task ListaFuncionarioAsync(bool online)
    {
        try
        {
            _todosFuncionarios = (await _bancoLocal.ObterFuncionariosAsync())
                .OrderByDescending(c => c.Nome).ToList();

            AplicarFiltro();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar os clientes: {ex.Message}", "OK");
        }
    }

    private void AplicarFiltro()
    {
        //string texto = (eFiltros.Text ?? string.Empty).Trim();
        //string? campo = pFiltros.SelectedItem as string;
        //string? exibicao = pFiltrosAndamento.SelectedItem as string;

        //var cmp = StringComparison.CurrentCultureIgnoreCase;
        IEnumerable<Funcionarios> lista = _todosFuncionarios;

        //if (!string.IsNullOrEmpty(texto) && campo is not null)
        //{
        //    lista = campo switch
        //    {
        //        "OS" => lista.Where(c => c.OS.ToString().Contains(texto)),
        //        "Nome" => lista.Where(c => (c.Nome ?? "").Contains(texto, cmp)),
        //        "Telefone" => lista.Where(c => SomenteDigitos(c.Telefone).Contains(SomenteDigitos(texto))),
        //        "Aparelho" => lista.Where(c => c.AparelhoTexto.Contains(texto, cmp)),
        //        _ => lista
        //    };
        //}

        //if (exibicao is null || exibicao == "Todos")
        //    lista = lista.Where(c => c.Andamento != "Entregue");
        //else
        //    lista = lista.Where(c => string.Equals(c.Andamento, exibicao, cmp));

        _funcionariosFiltrados = lista.ToList();
        cvFuncionario.ItemsSource = _funcionariosFiltrados;
    }

    private void OnAdicionarFuncionarioClicked(object sender, EventArgs e) => AbrirGridModal();

    private async void OnEditarFuncionarioClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Funcionarios funcionario)
        {
            var usuario = await _bancoLocal.ObterUsuarioPorFuncionarioAsync(funcionario.Id);
            AbrirGridModal(funcionario, usuario);
        }
    }

    private void AbrirGridModal(Funcionarios? funcionario = null, Usuario? usuario = null)
    {
        _funcionarioNovaEditar = funcionario;
        _usuarioNovaEditar = usuario;

        lTituloModalFuncionario.Text = funcionario is null ? "Adicionar Funcionário" : "Editar Funcionário";
        eNome.Text = funcionario?.Nome ?? string.Empty;
        pFuncao.SelectedIndex = funcionario is null ? -1 : funcionario.Funcao - 1;
        eDocumento.Text = funcionario?.Documento.ToString() ?? string.Empty;
        eLogin.Text = usuario?.Login ?? string.Empty;
        eSenha.Text = string.Empty;
        pStatus.SelectedIndex = funcionario is null || funcionario.Status == 1 ? 0 : 1;

        GridModal.IsVisible = true;
        eNome.Focus();
    }

    private async void OnSalvarGridModal(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eNome.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o nome do funcionário.", "OK");
            return;
        }
        if (pFuncao.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Atenção", "Informe a função do funcionário.", "OK");
            return;
        }

        try
        {
            var funcionario = _funcionarioNovaEditar ?? new Funcionarios();
            funcionario.Nome = eNome.Text.Trim();
            funcionario.Funcao = pFuncao.SelectedIndex + 1;
            funcionario.Documento = SomenteDigitos(eDocumento.Text);
            funcionario.Status = pStatus.SelectedIndex == 0 ? 1 : 0;

            await _bancoLocal.SalvarFuncionarioAsync(funcionario);

            var usuario = _usuarioNovaEditar ?? new Usuario();
            bool novo = usuario.Id == 0;

            if (novo && string.IsNullOrWhiteSpace(eLogin.Text))
            {
                await DisplayAlertAsync("Atenção", "Informe o login.", "OK");
                return;
            }
            if (novo && string.IsNullOrWhiteSpace(eSenha.Text))
            {
                await DisplayAlertAsync("Atenção", "Informe a senha.", "OK");
                return;
            }

            usuario.IdFuncionario = funcionario.Id;
            usuario.Login = eLogin.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(eSenha.Text))
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(eSenha.Text);
            usuario.Status = pStatus.SelectedIndex == 0 ? 1 : 0;

            await _bancoLocal.SalvarUsuarioAsync(usuario);

            FecharGridModal();
            await ListaFuncionarioAsync(false);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível salvar: {ex.Message}", "OK");
        }
    }

    private static string SomenteDigitos(string? s) =>
        new string((s ?? "").Where(char.IsDigit).ToArray());

    private async void OnAlterarStatusFuncionarioClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Funcionarios funcionario) return;

        bool ativar = funcionario.Status != 1;
        string acao = ativar ? "ativar" : "desativar";

        bool ok = await DisplayAlertAsync("Confirmar", $"Deseja {acao} \"{funcionario.Nome}\"?", "Sim", "Não");
        if (!ok) return;

        var usuario = _usuarioNovaEditar ?? new Usuario();

        funcionario.Status = ativar ? 1 : 0;
        await _bancoLocal.SalvarFuncionarioAsync(funcionario);

        if (usuario is not null)
        {
            usuario.Status = ativar ? 1 : 0;
            await _bancoLocal.SalvarUsuarioAsync(usuario);
        }
        await ListaFuncionarioAsync(false);
    }

    private void OnCancelarGridModal(object sender, EventArgs e)
    {
        FecharGridModal();
    }

    private void FecharGridModal()
    {
        GridModal.IsVisible = false;
        _funcionarioNovaEditar = null;
        _usuarioNovaEditar = null;
    }
}