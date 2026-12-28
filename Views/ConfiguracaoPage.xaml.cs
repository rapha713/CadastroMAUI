using CadastroClientes.Data;
using CadastroClientes.Models;
using CadastroClientes.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CadastroClientes.Views;

public partial class ConfiguracaoPage : ContentPage
{
    private readonly BancoLocal _bancoLocal;
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;

    public ConfiguracaoPage(BancoLocal bancoLocal)
	{
		_bancoLocal = bancoLocal;
        InitializeComponent();
        AplicarPermissoes();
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

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ListaDadosAsync(online: false);

        //bool online = await _sincronizacao.SincronizarAsync();

        //if (online)
        //    await ListaClienteAsync(online: true);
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

    private void OnCidadeCompleted(object sender, EventArgs e) => eUF.Focus();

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

    #region Exibição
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
            lblConfiguracao.IsVisible = false;
            LogoConfig.IsVisible = true;

            GridBotao.Padding = new Thickness(15);
            GridBotao.ColumnDefinitions = CriarColunas(GridLength.Star);
            GridBotao.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto);

            Posicionar(gCidade, new(0, 0, 1));
            Posicionar(gAparelho, new(1, 0, 1));
            Posicionar(gMarca, new(2, 0, 1));
            Posicionar(gOpcao, new(3, 0, 1));

            btnAddCidade.Text = "Cidade";
            btnAddCidade.WidthRequest = 110;
            btnAddAparelho.Text = "Aparelho";
            btnAddAparelho.WidthRequest = 110;
            btnAddMarca.Text = "Marca";
            btnAddMarca.WidthRequest = 110;
            btnAddOpcao.Text = "Opção";
            btnAddOpcao.WidthRequest = 110;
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
            lblConfiguracao.IsVisible = true;
            LogoConfig.IsVisible = false;

            GridBotao.Padding = new Thickness(15);
            GridBotao.ColumnDefinitions = CriarColunas(GridLength.Star, GridLength.Star);
            GridBotao.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto);

            Posicionar(gCidade, new(0, 0, 0));
            Posicionar(gAparelho, new(0, 1, 0));
            Posicionar(gMarca, new(1, 0, 0));
            Posicionar(gOpcao, new(1, 1, 0));

            btnAddCidade.Text = "Cidade";
            btnAddAparelho.Text = "Aparelho";
            btnAddMarca.Text = "Marca";
            btnAddOpcao.Text = "Opção";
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

    #region Dados
    private async Task ListaDadosAsync(bool online)
    {
        try
        {
            var cidades = (await _bancoLocal.ObterLocalidadesAsync())
                .OrderByDescending(c => c.Id).ToList();

            var aparelhos = (await _bancoLocal.ObterAparelhosAsync())
                .OrderByDescending(a => a.Id).ToList();

            var marcas = (await _bancoLocal.ObterMarcasAsync()).OrderBy(a => a.Nome).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar as cidades: {ex.Message}", "OK");
        }
    }

    private async void OnPaginaInicialClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private async void OnOrdemServicoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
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
    #endregion

    #region Modal
    public enum TipoCadastro { Cidade, Aparelho, Marca, Opcao }

    public class ItemLista
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Detalhe { get; set; }
        public bool Ativo { get; set; } = true;
        public bool PodeDesativar { get; set; } = true;
        public object? Origem { get; set; }

        public string TextoAtivacao => Ativo ? "Desativar" : "Ativar";
        public double Opacidade => Ativo ? 1 : 0.5;

        public Color CorFundo { get; set; } = Colors.White;
    }

    private TipoCadastro _tipoAtual;
    private List<ItemLista> _itensModal = [];
    private ItemLista? _itemEdicao;

    private async void OnAdicionarCidadeClicked(object? s, EventArgs e) => await AbrirModalAsync(TipoCadastro.Cidade);
    private async void OnAdicionarAparelhoClicked(object? s, EventArgs e) => await AbrirModalAsync(TipoCadastro.Aparelho);
    private async void OnAdicionarMarcaClicked(object? s, EventArgs e) => await AbrirModalAsync(TipoCadastro.Marca);
    private async void OnAdicionarOpcaoClicked(object? s, EventArgs e) => await AbrirModalAsync(TipoCadastro.Opcao);

    private async Task AbrirModalAsync(TipoCadastro tipo)
    {
        _tipoAtual = tipo;
        lTituloModal.Text = tipo switch
        {
            TipoCadastro.Cidade => "Cidades",
            TipoCadastro.Aparelho => "Aparelhos",
            TipoCadastro.Marca => "Marcas",
            _ => "Opções"
        };

        eBuscaModal.Text = string.Empty;
        await CarregarItensModalAsync();
        GridModal.IsVisible = true;
    }

    private async Task CarregarItensModalAsync()
    {
        _itensModal = _tipoAtual switch
        {
            TipoCadastro.Cidade => (await _bancoLocal.ObterLocalidadesAsync()).Select(c => new ItemLista { 
                Id = c.Id, Titulo = c.Cidade, Detalhe = c.UF, Ativo = c.Ativo, Origem = c }).ToList(),

            TipoCadastro.Aparelho => (await _bancoLocal.ObterAparelhosAsync()).Select(a => new ItemLista { 
                Id = a.Id, Titulo = a.Nome, Ativo = a.Ativo, Origem = a }).ToList(),

            TipoCadastro.Marca => (await _bancoLocal.ObterMarcasAsync()).Select(m => new ItemLista { 
                Id = m.Id, Titulo = m.Nome, Detalhe = m.Autorizada == 1 ? "Autorizada" : "Não autorizada", 
                Ativo = m.Ativo, CorFundo = m.Autorizada == 1 ? Color.FromArgb("#DCFCE7") : Colors.White, Origem = m }).ToList(),

            TipoCadastro.Opcao => (await _bancoLocal.ObterOpcaoAsync()).OrderBy(x => x.Tipo).Select(o => new ItemLista 
            { Id = o.Id, Titulo = o.Texto, Detalhe = o.Tipo.ToString(), PodeDesativar = false, CorFundo = CorDoTermo(o.Tipo), Origem = o }).ToList(),

            _ => []
        };

        AplicarFiltro();
    }

    private static Color CorDoTermo(TipoTermo tipo) => tipo switch
    {
        TipoTermo.Codigo => Color.FromArgb("#DBEAFE"),
        TipoTermo.Serie => Color.FromArgb("#FEF3C7"),
        TipoTermo.Chave => Color.FromArgb("#F3E8FF"),
        _ => Colors.White
    };

    private void AplicarFiltro()
    {
        var termo = eBuscaModal.Text?.Trim() ?? string.Empty;

        var filtrados = _itensModal
        .Where(i => i.Titulo.Contains(termo, StringComparison.CurrentCultureIgnoreCase));

        cvDetalhesModal.ItemsSource = (_tipoAtual == TipoCadastro.Opcao ? filtrados : filtrados.OrderBy(i => i.Titulo)).ToList();


        btnConfirmarModal.IsEnabled = false;
    }

    private void OnBuscaModalChanged(object? sender, TextChangedEventArgs e) => AplicarFiltro();

    private void OnItemSelecionadoModal(object? sender, SelectionChangedEventArgs e)
    {
        btnConfirmarModal.IsEnabled = e.CurrentSelection.FirstOrDefault() is ItemLista { Ativo: true };
    }
    #endregion

    #region ModalDetalhes
    private void OnNovoItemClicked(object? sender, EventArgs e) => AbrirForm(null);

    private void OnEditarItemClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is ItemLista item)
            AbrirForm(item);
    }

    private void AbrirForm(ItemLista? item)
    {
        _itemEdicao = item;
        bool novo = item is null;

        ModalCidade.IsVisible = _tipoAtual == TipoCadastro.Cidade;
        ModalAparelho.IsVisible = _tipoAtual == TipoCadastro.Aparelho;
        ModalMarca.IsVisible = _tipoAtual == TipoCadastro.Marca;
        ModalOpcao.IsVisible = _tipoAtual == TipoCadastro.Opcao;

        switch (_tipoAtual)
        {
            case TipoCadastro.Cidade:
                lTituloModalCidade.Text = novo ? "Adicionar Cidade" : "Editar Cidade";
                eCidade.Text = item?.Titulo ?? string.Empty;
                eUF.Text = item?.Detalhe ?? "SP";
                break;

            case TipoCadastro.Aparelho:
                lTituloModalAparelho.Text = novo ? "Adicionar Aparelho" : "Editar Aparelho";
                eAparelho.Text = item?.Titulo ?? string.Empty;
                pStatus.SelectedIndex = item is null || item.Ativo ? 0 : 1;
                break;

            case TipoCadastro.Marca:
                var marca = item?.Origem as Marcas;
                lTituloModalMarca.Text = novo ? "Adicionar Marca" : "Editar Marca";
                eMarca.Text = marca?.Nome ?? string.Empty;
                pStatusMarca.SelectedIndex = marca is null || marca.Ativo ? 0 : 1;
                cbAutorizada.IsChecked = marca?.Autorizada == 1;
                break;

            case TipoCadastro.Opcao:
                var opcao = item?.Origem as TermoEtiqueta;
                lTituloModalOpcao.Text = novo ? "Adicionar Opção" : "Editar Opção";
                pTipo.SelectedItem = opcao?.Tipo.ToString();
                if (pTipo.SelectedIndex < 0)
                    pTipo.SelectedIndex = 0;
                eTexto.Text = opcao?.Texto ?? string.Empty;
                break;
        }

        GridModalDet.IsVisible = true;
    }

    private void OnCancelarForm(object? sender, EventArgs e) => GridModalDet.IsVisible = false;

    private async void OnSalvarGridCidade(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eCidade.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o nome da cidade.", "OK");
            return;
        }

        var uf = (eUF.Text ?? string.Empty).Trim().ToUpperInvariant();
        if (uf.Length != 2)
        {
            await DisplayAlertAsync("Atenção", "Informe a UF com 2 letras.", "OK");
            return;
        }

        var localidade = _itemEdicao?.Origem as Localidades ?? new Localidades();
        localidade.Cidade = eCidade.Text.Trim();
        localidade.UF = uf;

        await _bancoLocal.SalvarLocalidadeAsync(localidade);

        GridModalDet.IsVisible = false;
        await CarregarItensModalAsync();
    }

    private async void OnSalvarGridAparelho(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eAparelho.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o aparelho.", "OK");
            return;
        }

        int status = pStatus.SelectedIndex == 1 ? 0 : 1;

        var aparelho = _itemEdicao?.Origem as Aparelhos ?? new Aparelhos();
        aparelho.Nome = eAparelho.Text.Trim();

        await _bancoLocal.SalvarAparelhoAsync(aparelho);

        GridModalDet.IsVisible = false;
        await CarregarItensModalAsync();
    }

    private async void OnSalvarGridMarca(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eMarca.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o aparelho.", "OK");
            return;
        }

        var marca = _itemEdicao?.Origem as Marcas ?? new Marcas();
        marca.Nome = eMarca.Text.Trim();
        int status = pStatusMarca.SelectedIndex == 1 ? 0 : 1;
        int autorizada = cbAutorizada.IsChecked ? 1 : 0;

        await _bancoLocal.SalvarMarcaAsync(marca);

        GridModalDet.IsVisible = false;
        await CarregarItensModalAsync();
    }

    private async void OnSalvarGridOpcao(object? sender, EventArgs e)
    {
        if (pTipo.SelectedItem is not string tipoTexto)
        {
            await DisplayAlertAsync("Atenção", "Selecione o tipo.", "OK");
            return;
        }

        var texto = eTexto.Text?.Trim();
        if (string.IsNullOrWhiteSpace(texto))
        {
            await DisplayAlertAsync("Atenção", "Informe o texto.", "OK");
            return;
        }

        var termo = _itemEdicao?.Origem as TermoEtiqueta ?? new TermoEtiqueta();
        termo.Tipo = Enum.Parse<TipoTermo>(tipoTexto);
        termo.Texto = texto;

        await _bancoLocal.SalvarOpcaoAsync(termo);
        GridModalDet.IsVisible = false;
        await CarregarItensModalAsync();
    }

    private async void OnAlternarAtivoClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not ItemLista item)
            return;

        var acao = item.Ativo ? "desativar" : "ativar";
        if (!await DisplayAlertAsync("Confirmar", $"Deseja {acao} \"{item.Titulo}\"?", "Sim", "Não"))
            return;

        await DefinirAtivoAsync(item, !item.Ativo);
        await CarregarItensModalAsync();
    }

    private async Task DefinirAtivoAsync(ItemLista item, bool ativo)
    {
        if (item.Origem is not IComStatus registro)
            return;

        registro.Status = ativo ? 1 : 0;

        switch (item.Origem)
        {
            case Aparelhos aparelho: await _bancoLocal.SalvarAparelhoAsync(aparelho); break;
            case Marcas marca: await _bancoLocal.SalvarMarcaAsync(marca); break;
            case Localidades cidade: await _bancoLocal.SalvarLocalidadeAsync(cidade); break;
        }
    }
    #endregion

    #region Metodos genericos
    private void OnCancelarGridModal(object sender, EventArgs e)
    {
        GridModal.IsVisible = false;
    }

    private void OnCancelarGridModalDet(object sender, EventArgs e)
    {
        _itemEdicao = null;
        ModalAparelho.IsVisible = false;
        ModalCidade.IsVisible = false;
        ModalMarca.IsVisible = false;
        ModalOpcao.IsVisible = false;

        GridModalDet.IsVisible = false;
    }
    #endregion
}