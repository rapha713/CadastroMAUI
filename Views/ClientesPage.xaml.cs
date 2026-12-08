using CadastroClientes.Data;
using CadastroClientes.Helpers;
using CadastroClientes.Models;
using CadastroClientes.Services;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Networking;

namespace CadastroClientes.Views;

public partial class ClientesPage : ContentPage
{
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;
    private List<OsLista> _todasOs = new();
    private readonly BancoLocal _bancoLocal;
    private readonly ApiService _apiService;
    private bool _confirmandoSaida;
    //private readonly SincronizacaoService _sincronizacao;

    public record ItemLista(int Id, string Texto);

    public ClientesPage(BancoLocal bancoLocal, ApiService apiService) //, SincronizacaoService sincronizacao
    {
        InitializeComponent();

        AplicarPermissoes();

        _bancoLocal = bancoLocal;
        _apiService = apiService;
        //_sincronizacao = sincronizacao;
    }

    #region Dados
    private async void AplicarPermissoes()
    {
        cBotaoFuncionarios.IsVisible = Sessao.EhAdministrador;
        if (Sessao.EhTecnico)
        {
            await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
            return;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ListaDadosAsync(online: false);
        await ListaClienteAsync(online: false);

        if (_compacto == true && Menu.IsVisible)
            FecharMenu();
    }

    private async Task ListaDadosAsync(bool online)
    {
        try
        {
            var cidades = await _bancoLocal.ObterLocalidadesAsync();
            var aparelhos = await _bancoLocal.ObterAparelhosAsync();
            var marcas = await _bancoLocal.ObterMarcasAsync();

            ListasDados.Carregar(cidades, aparelhos, marcas);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar os dados: {ex.Message}", "OK");
        }
    }

    private async Task ListaClienteAsync(bool online)
    {
        try
        {
            var ordemServico = (await _bancoLocal.ObterOSAsync()).Where(c => c.Andamento != "Entregue" && c.Andamento != "Entregue(Reprovado)")
                .OrderByDescending(c => c.DtaEmissao).ThenBy(x => x.OS).ToList();
            var clientes = (await _bancoLocal.ObterClientesAsync()).ToDictionary(c => c.IdCliente);

            _todasOs = ordemServico.Where(o => clientes.ContainsKey(o.IdCliente)).Select(o => new OsLista(o, clientes[o.IdCliente]))
                .OrderByDescending(x => x.DtaEmissao).ThenByDescending(x => x.OS).ToList();

            cvClientes.ItemsSource = _todasOs;
            //TotalClientesLabel.Text = clientes.Count.ToString();

            //AtualizarResumoSincronizacao(online, clientes.Count(c => !c.Sincronizado));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar os clientes: {ex.Message}", "OK");
        }
    }
    #endregion

    #region Auxiliares
    protected override bool OnBackButtonPressed()
    {
        if (_compacto == true && Menu.IsVisible)
        {
            FecharMenu();
            return true;
        }

        if (!_confirmandoSaida)
            _ = ConfirmarSaidaAsync();

        return true;
    }

    private async Task ConfirmarSaidaAsync()
    {
        _confirmandoSaida = true;
        try
        {
            bool ok = await DisplayAlertAsync("Sair", "Deseja voltar para o login?", "Sim", "Não");
            if (!ok) return;

            Sessao.Encerrar();
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
        finally
        {
            _confirmandoSaida = false;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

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
            LogoCompacto.IsVisible = false;
            lblElecon.IsVisible = false;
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
            LogoCompacto.IsVisible = false;
            lblElecon.IsVisible = false;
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

    private async void OnNovoClienteClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CadastroClientePage));
    }

    private async void OnOrdemServicoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
    }

    private async void OnConfiguracaoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ConfiguracaoPage));
    }

    private async void OnFuncionarioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FuncionarioPage));
    }

    private async void OnSairClicked(object sender, EventArgs e)
    {
        bool ok = await DisplayAlertAsync("Sair", "Deseja realmente sair?", "Sim", "Não");
        if (!ok) return;

        Sessao.Encerrar();

        await Shell.Current.GoToAsync(nameof(LoginPage));
    }

    //private async void OnSincronizarClienteClicked(object sender, EventArgs e)
    //{
    //    bool online = await _sincronizacao.SincronizarAsync();

    //    if (online)
    //        await ListaClienteAsync(online: true);
    //}
}