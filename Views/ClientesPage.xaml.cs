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
            Raiz.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(GridLength.Star)
            };
            Raiz.RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star)
            };

            Grid.SetRow(Menu, 0); Grid.SetColumn(Menu, 0);
            Grid.SetRow(Conteudo, 1); Grid.SetColumn(Conteudo, 0);

            Menu.Padding = new Thickness(10);
            Conteudo.Padding = new Thickness(15);
            Conteudo.RowSpacing = 16;

            MenuItens.Orientation = StackOrientation.Horizontal;
            MenuScroll.Orientation = ScrollOrientation.Horizontal;

            Logo.IsVisible = false;
            TituloMenu.IsVisible = false;
            LogoCompacto.IsVisible = true;
            lblElecon.IsVisible = false;
        }
        else
        {
            Raiz.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(new GridLength(240)),
                new ColumnDefinition(GridLength.Star)
            };
            Raiz.RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Star)
            };

            Grid.SetRow(Menu, 0); Grid.SetColumn(Menu, 0);
            Grid.SetRow(Conteudo, 0); Grid.SetColumn(Conteudo, 1);

            Menu.Padding = new Thickness(20);
            Conteudo.Padding = new Thickness(30);
            Conteudo.RowSpacing = 24;

            MenuItens.Orientation = StackOrientation.Vertical;
            MenuScroll.Orientation = ScrollOrientation.Vertical;

            Logo.IsVisible = true;
            TituloMenu.IsVisible = true;
            LogoCompacto.IsVisible = false;
            lblElecon.IsVisible = true;
        }
    }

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