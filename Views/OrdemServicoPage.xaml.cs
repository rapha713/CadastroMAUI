using CadastroClientes.Data;
using CadastroClientes.Helpers;
using CadastroClientes.Models;
using CadastroClientes.Services;
using Microsoft.Maui.Networking;
using Org.BouncyCastle.Crypto.Macs;

namespace CadastroClientes.Views;

public partial class OrdemServicoPage : ContentPage
{
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;
    private readonly BancoLocal _bancoLocal;
    private readonly ApiService _apiService;
    private readonly RelatorioService _relatorioService;
    //private readonly SincronizacaoService _sincronizacao;
    public record ItemLista(int Id, string Texto);
    private List<OsLista> _todasOs = new();
    private List<OsLista> _osFiltradas = new();
    private bool _confirmandoSaida;

    public OrdemServicoPage(BancoLocal bancoLocal, ApiService apiService, RelatorioService relatorioService)
	{
		InitializeComponent();
        _bancoLocal = bancoLocal;
        _apiService = apiService;
        _relatorioService = relatorioService;

        if(Sessao.EhTecnico)
        {
            cBotaoVoltar.IsVisible = false;
            pFiltrosAndamento.ItemsSource = new List<string> { "Todos", "Cadastrado", "Separado p/ Montagem" };
        }
        else
        {
            cBotaoVoltar.IsVisible = true;
            pFiltrosAndamento.ItemsSource = new List<string> { "Todos", "Cadastrado", "Vist.Técnico", "Aprovado", "Reprovado", "Peça Solicitada", 
                "Separado p/ Montagem", "Pronto", "Entregues", "Entregue Aprovadas", "Entregue Reprovadas" };
        }
        //_sincronizacao = sincronizacao;
    }

    #region Exibição
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarListasAsync();
        await ListaClienteAsync(online: false);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

    private async void btnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    protected override bool OnBackButtonPressed()
    {
        if(Sessao.EhTecnico)
        {
            if (!_confirmandoSaida)
                _ = ConfirmarSaidaAsync();

            return true;
        }
        else
        {
            _ = VoltarParaClientesAsync();
            return true;
        }
    }

    private async Task VoltarParaClientesAsync()
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private async Task ConfirmarSaidaAsync()
    {
        _confirmandoSaida = true;
        try
        {
            bool ok = await DisplayAlertAsync("Sair", "Deseja sair e voltar para o login?", "Sim", "Não");
            if (!ok) 
                return;

            Sessao.Encerrar();
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
        finally
        {
            _confirmandoSaida = false;
        }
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
            Conteudo.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Star);
            Conteudo.RowSpacing = 16;
            Conteudo.Padding = new Thickness(15);

            GridMenu.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto);
            GridMenu.ColumnDefinitions = CriarColunas(GridLength.Star, GridLength.Star);
            GridMenu.RowSpacing = 12;
            GridMenu.ColumnSpacing = 10;

            Posicionar(Logo, new(0, 0, 2));
            Logo.HorizontalOptions = LayoutOptions.Center;
            Posicionar(lblFiltro, new(1, 0, 1));
            Posicionar(cBotaoVoltar, new(1, 1, 1));
            Posicionar(cFiltroTipo, new(2, 0, 1));
            Posicionar(cFiltroTexto, new(2, 1, 1));
            Posicionar(cFiltroAndamento, new(3, 0, 1));
            Posicionar(cBotaoImprimirFiltrados, new(3, 1, 1));

            btnImprimirFiltradas.Text = "Imprimir OS";
            eFiltros.Placeholder = "Pesquisar";

            GridOS.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Star);
            GridOS.RowSpacing = 0;

            cvClientes.ItemTemplate = (DataTemplate)Resources["TemplateCard"];
            GridCabecalho.IsVisible = false;
        }
        else
        {
            Conteudo.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Star);
            Conteudo.RowSpacing = 24;
            Conteudo.Padding = new Thickness(30);

            GridMenu.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Auto);
            GridMenu.ColumnDefinitions = CriarColunas(GridLength.Auto, new GridLength(3, GridUnitType.Star),
                GridLength.Star, GridLength.Auto);
            GridMenu.RowSpacing = 12;
            GridMenu.ColumnSpacing = 10;

            Posicionar(Logo, new(0, 0, 1));
            Logo.HorizontalOptions = LayoutOptions.Start;
            Posicionar(cBotaoVoltar, new(0, 2, 2));
            Posicionar(lblFiltro, new(1, 0, 2));
            Posicionar(cFiltroTipo, new(2, 0, 1));
            Posicionar(cFiltroTexto, new(2, 1, 1));
            Posicionar(cFiltroAndamento, new(2, 2, 1));
            Posicionar(cBotaoImprimirFiltrados, new(2, 3, 1));

            btnImprimirFiltradas.Text = "Imprimir OS filtradas";

            GridOS.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Star);
            GridOS.RowSpacing = 0;

            cvClientes.ItemTemplate = (DataTemplate)Resources["TemplateTabela"];
            GridCabecalho.IsVisible = true;

            Posicionar(CabOS, new(0, 0, 1));
            Posicionar(CabNome, new(0, 1, 1));
            Posicionar(CabTel, new(0, 2, 1));
            Posicionar(CabApar, new(0, 3, 1));
            Posicionar(CabAnd, new(0, 4, 1));
            Posicionar(CabEmis, new(0, 5, 1));
            Posicionar(CabAcoes, new(0, 6, 1));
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
    #endregion

    #region Métodos auxiliares
    private void OnFiltroTextoChanged(object? sender, TextChangedEventArgs e) => AplicarFiltro();

    private void OnFiltroSelecionado(object? sender, EventArgs e)
    {
        pFiltros.Title = pFiltros.SelectedIndex >= 0 ? string.Empty : "Filtrar por...";
        eFiltros.Text = null;
        AplicarFiltro();
    }

    private void OnExibirSelecionado(object? sender, EventArgs e)
    {
        pFiltrosAndamento.Title = pFiltrosAndamento.SelectedIndex >= 0 ? string.Empty : "Exibir apenas...";
        AplicarFiltro();
    }

    private async Task CarregarListasAsync()
    {
        var cidades = await _bancoLocal.ObterLocalidadesAsync();
        var aparelhos = await _bancoLocal.ObterAparelhosAsync();
        var marcas = await _bancoLocal.ObterMarcasAsync();

        ListasDados.Carregar(cidades, aparelhos, marcas);
    }

    private async Task ListaClienteAsync(bool online)
    {
        try
        {
            var clientes = (await _bancoLocal.ObterClientesAsync()).ToDictionary(c => c.IdCliente);
            var oss = await _bancoLocal.ObterOSAsync();

            _todasOs = oss.Where(o => clientes.ContainsKey(o.IdCliente)).Select(o => new OsLista(o, clientes[o.IdCliente]))
                .OrderByDescending(x => x.DtaEmissao).ThenByDescending(x => x.OS).ToList();

            AplicarFiltro();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar as OS: {ex.Message}", "OK");
        }
    }

    private void AplicarFiltro()
    {
        string texto = (eFiltros.Text ?? string.Empty).Trim();
        string? campo = pFiltros.SelectedItem as string;
        string? exibicao = pFiltrosAndamento.SelectedItem as string;
        
        var cmp = StringComparison.CurrentCultureIgnoreCase;
        IEnumerable<OsLista> lista = _todasOs;

        if (!string.IsNullOrEmpty(texto) && campo is not null)
        {
            lista = campo switch
            {
                "OS" => lista.Where(c => c.OS.ToString().Contains(texto)),
                "Nome" => lista.Where(c => (c.Nome ?? "").Contains(texto, cmp)),
                "Telefone" => lista.Where(c => SomenteDigitos(c.Telefone).Contains(SomenteDigitos(texto))),
                "Aparelho" => lista.Where(c => c.AparelhoTexto.Contains(texto, cmp)),
                _ => lista
            };
        }

        if (Sessao.EhTecnico && exibicao is null || Sessao.EhTecnico && exibicao == "Todos")
            lista = lista.Where(x => x.Andamento == "Cadastrado" || x.Andamento == "Separado p/ Montagem").OrderByDescending(x => x.DtaEmissao);
        else if (exibicao is null)
            lista = lista.OrderByDescending(x => x.DtaEmissao).ThenBy(x => x.OS).Where(x => x.Andamento != "Entregue" && x.Andamento != "Entregue(Reprovado)"); 
        else if (exibicao is null || exibicao == "Todos")
            lista = lista.OrderByDescending(x => x.DtaEmissao).ThenBy(x => x.OS);
        else if (exibicao is null || exibicao == "Entregues")
            lista = lista.Where(c => c.Andamento == "Entregue" || c.Andamento == "Entregue(Reprovado)");
        else if (exibicao is null || exibicao == "Entregue Aprovadas")
            lista = lista.Where(c => c.Andamento == "Entregue");
        else if (exibicao is null || exibicao == "Entregue Reprovadas")
            lista = lista.Where(c => c.Andamento == "Entregue(Reprovado)");
        else
            lista = lista.Where(c => string.Equals(c.Andamento, exibicao, cmp));

        _osFiltradas = lista.ToList();
        cvClientes.ItemsSource = _osFiltradas;
    }

    private static string SomenteDigitos(string? s) =>
        new string((s ?? "").Where(char.IsDigit).ToArray());
    #endregion

    #region Botões
    private async void btnEditarClicked(object sender, EventArgs e)
    {
        if(Sessao.EhTecnico)
        {
            if (((Button)sender).BindingContext is OsLista item)
            {
                var os = item.Os;
                var cliente = item.Cliente;

                await Navigation.PushAsync(new TecnicoPage(os));
            }
        }
        else
        {
            if (((Button)sender).BindingContext is OsLista item)
            {
                var os = item.Os;
                var cliente = item.Cliente;

                await Navigation.PushAsync(new EditarOsPage(cliente, os));
            }
        }
    }

    private async void btnImprimirClicked(object sender, EventArgs e)
    {
        if (sender is not Button botao || botao.BindingContext is not OsLista item)
            return;
        
        var cliente = item.Cliente;
        var os = item.Os;

        try
        {
            botao.IsEnabled = false;

            string caminho = await _relatorioService.GerarPdfOsAsync(cliente, os);

            await Launcher.Default.OpenAsync(
                new OpenFileRequest($"OS {os.OS}", new ReadOnlyFile(caminho)));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível gerar a OS: {ex.Message}", "OK");
        }
        finally
        {
            botao.IsEnabled = true;
        }
    }

    private async void btnImpressoFiltradas(object sender, EventArgs e)
    {
        if (sender is not Button botao)
            return;

        if (_osFiltradas.Count == 0)
        {
            await DisplayAlertAsync("Aviso", "Não há OS na tela para imprimir.", "OK");
            return;
        }

        try
        {
            botao.IsEnabled = false;

            string caminho = await _relatorioService.GerarOsFiltradaAsync(_osFiltradas.OrderBy(x => x.OS));

            await Launcher.Default.OpenAsync(
                new OpenFileRequest("OS filtradas", new ReadOnlyFile(caminho)));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível gerar as OS: {ex.Message}", "OK");
        }
        finally
        {
            botao.IsEnabled = true;
        }
    }
    #endregion
}