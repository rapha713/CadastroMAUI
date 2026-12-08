using CadastroClientes.Data;
using CadastroClientes.Models;
using CadastroClientes.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CadastroClientes.Views;

public partial class ConfiguracaoPage : ContentPage
{
    private readonly BancoLocal _bancoLocal;

    private Localidades? _localidadesNovaEditar;
    private Localidades? _localidadesParaExcluir;

    private Aparelhos? _aparelhosNovaEditar;
    private Marcas? _marcasNovaEditar;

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

    #region PC/Android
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

            btnAddCidade.Text = "+ Cidade";
            btnAddCidade.WidthRequest = 110;
            btnAddAparelho.Text = "+ Aparelho";
            btnAddAparelho.WidthRequest = 110;
            btnAddMarca.Text = "+ Marca";
            btnAddMarca.WidthRequest = 110;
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

            btnAddCidade.Text = "Adicionar Cidade";
            btnAddAparelho.Text = "Adicionar Aparelho";
            btnAddMarca.Text = "Adicionar Marca";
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

            cvLocalidades.ItemsSource = cidades;
            TotalCidadesSpan.Text = cidades.Count.ToString();
            //AtualizarResumoSincronizacao(online, cidades.Count(c => !c.Sincronizado));

            var aparelhos = (await _bancoLocal.ObterAparelhosAsync())
                .OrderByDescending(a => a.Id).ToList();

            cvAparelhos.ItemsSource = aparelhos;
            TotalAparelhosSpan.Text = aparelhos.Count.ToString();
            //AtualizarResumoSincronizacao(online, aparelhos.Count(a => !a.Sincronizado));

            var marcas = (await _bancoLocal.ObterMarcasAsync()).OrderBy(a => a.Nome).ToList();

            cvMarcas.ItemsSource = marcas;
            TotalMarcasSpan.Text = marcas.Count.ToString();
            //AtualizarResumoSincronizacao(online, aparelhos.Count(a => !a.Sincronizado));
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

    #region Localidades
    private void OnAdicionarCidadeClicked(object sender, EventArgs e) => AbrirCidadeModal();
    private void OnEditarCidadeClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Localidades localidade)
            AbrirCidadeModal(localidade);
    }
    private void AbrirCidadeModal(Localidades? localidades = null)
    {
        _localidadesNovaEditar = localidades;

        lTituloModalCidade.Text = localidades is null ? "Adicionar cidade" : "Editar cidade";
        eCidade.Text = localidades?.Cidade ?? string.Empty;
        eUF.Text = localidades?.UF ?? "SP";

        GridModal.IsVisible = true;
        ModalCidade.IsVisible = true;
        ModalAparelho.IsVisible = false;
        ModalMarca.IsVisible = false;
        ModalExcluirCidade.IsVisible = false;
        eCidade.Focus();
    }

    private async void OnSalvarGridCidade(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eCidade.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o nome da cidade.", "OK");
            return;
        }

        string cidade = eCidade.Text.Trim();
        string uf = (eUF.Text ?? string.Empty).Trim().ToUpper();

        if (_localidadesNovaEditar is null)
        {
            await _bancoLocal.SalvarLocalidadeAsync(new Localidades { Cidade = cidade, UF = uf });
        }
        else
        {
            _localidadesNovaEditar.Cidade = cidade;
            _localidadesNovaEditar.UF = uf;
            await _bancoLocal.SalvarLocalidadeAsync(_localidadesNovaEditar);
        }

        FecharGridModal();
        await ListaDadosAsync(false);
    }
    private void OnExcluirCidadeClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Localidades localidade) return;

        _localidadesParaExcluir = localidade;
        lConfirmaExclusaoCidade.Text = $"Deseja realmente excluir \"{localidade.Cidade}\"?";

        ModalCidade.IsVisible = false;
        ModalAparelho.IsVisible = false;
        ModalExcluirCidade.IsVisible = true;
        GridModal.IsVisible = true;
    }

    private async void OnConfirmarExcluirCidade(object sender, EventArgs e)
    {
        if (_localidadesParaExcluir is not null)
            await _bancoLocal.RemoverLocalidadeAsync(_localidadesParaExcluir);

        FecharGridModal();
        await ListaDadosAsync(false);
    }


    #endregion

    #region Aparelhos
    private void OnAdicionarAparelhoClicked(object sender, EventArgs e) => AbrirAparelhoModal();

    private void OnEditarAparelhoClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Aparelhos aparelho)
            AbrirAparelhoModal(aparelho);
    }
    private void AbrirAparelhoModal(Aparelhos? aparelhos = null)
    {
        _aparelhosNovaEditar = aparelhos;

        lTituloModalAparelho.Text = aparelhos is null ? "Adicionar aparelho" : "Editar aparelho";
        eAparelho.Text = aparelhos?.Nome ?? string.Empty;
        pStatus.SelectedIndex = aparelhos is null || aparelhos.Status == 1 ? 0 : 1;

        GridModal.IsVisible = true;
        ModalAparelho.IsVisible = true;
        ModalMarca.IsVisible = false;
        ModalCidade.IsVisible = false;
        eAparelho.Focus();
    }
    private async void OnSalvarGridAparelho(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eAparelho.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o aparelho.", "OK");
            return;
        }

        int status = pStatus.SelectedIndex == 1 ? 0 : 1;

        if (_aparelhosNovaEditar is null)
        {
            await _bancoLocal.SalvarAparelhoAsync(new Aparelhos { Nome = eAparelho.Text.Trim(), Status = status });
        }
        else
        {
            _aparelhosNovaEditar.Nome = eAparelho.Text.Trim();
            _aparelhosNovaEditar.Status = status;
            await _bancoLocal.SalvarAparelhoAsync(_aparelhosNovaEditar);
        }

        FecharGridModal();
        await ListaDadosAsync(false);
    }
    private async void OnAlterarStatusAparelhoClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Aparelhos aparelho) return;

        bool ativar = aparelho.Status != 1;
        string acao = ativar ? "ativar" : "desativar";

        bool ok = await DisplayAlertAsync("Confirmar", $"Deseja {acao} \"{aparelho.Nome}\"?", "Sim", "Não");
        if (!ok) return;

        aparelho.Status = ativar ? 1 : 0;
        await _bancoLocal.SalvarAparelhoAsync(aparelho);
        await ListaDadosAsync(false);
    }

    #endregion

    #region Marcas
    private void OnAdicionarMarcaClicked(object sender, EventArgs e) => AbrirMarcaModal();

    private void OnEditarMarcaClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Marcas marca)
            AbrirMarcaModal(marca);
    }
    private void AbrirMarcaModal(Marcas? marcas = null)
    {
        _marcasNovaEditar = marcas;

        lTituloModalMarca.Text = marcas is null ? "Adicionar marca" : "Editar marca";
        eMarca.Text = marcas?.Nome ?? string.Empty;
        pStatusMarca.SelectedIndex = marcas is null || marcas.Status == 1 ? 0 : 1;

        cbAutorizada.IsChecked = marcas?.Autorizada == 1;

        GridModal.IsVisible = true;
        ModalMarca.IsVisible = true;
        ModalAparelho.IsVisible = false;
        ModalCidade.IsVisible = false;
        eMarca.Focus();
    }
    private async void OnSalvarGridMarca(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eMarca.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o aparelho.", "OK");
            return;
        }

        int status = pStatusMarca.SelectedIndex == 1 ? 0 : 1;
        int autorizada = cbAutorizada.IsChecked ? 1 : 0;

        if (_marcasNovaEditar is null)
        {
            await _bancoLocal.SalvarMarcaAsync(new Marcas { Nome = eMarca.Text.Trim(), Status = status, Autorizada = autorizada });
        }
        else
        {
            _marcasNovaEditar.Nome = eMarca.Text.Trim();
            _marcasNovaEditar.Status = status;
            _marcasNovaEditar.Autorizada = status;
            await _bancoLocal.SalvarMarcaAsync(_marcasNovaEditar);
        }

        FecharGridModal();
        await ListaDadosAsync(false);
    }
    private async void OnAlterarStatusMarcaClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Marcas marca) return;

        bool ativar = marca.Status != 1;
        string acao = ativar ? "ativar" : "desativar";

        bool ok = await DisplayAlertAsync("Confirmar", $"Deseja {acao} \"{marca.Nome}\"?", "Sim", "Não");
        if (!ok) return;

        marca.Status = ativar ? 1 : 0;
        await _bancoLocal.SalvarMarcaAsync(marca);
        await ListaDadosAsync(false);
    }
    #endregion

    #region Metodos genericos
    private void OnCancelarGridModal(object sender, EventArgs e)
    {
        FecharGridModal();
    }

    private void FecharGridModal()
    {
        GridModal.IsVisible = false;
        _localidadesNovaEditar = null;
        _localidadesParaExcluir = null;
        _aparelhosNovaEditar = null;
    }
    #endregion
}