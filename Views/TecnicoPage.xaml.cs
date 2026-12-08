using CadastroClientes.Data;
using CadastroClientes.Models;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CadastroClientes.Views;

public partial class TecnicoPage : ContentPage
{
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;
    private readonly Os _ordemServico;
    private readonly ObservableCollection<Peca> _pecas = new();
    private readonly BancoLocal _bancoLocal = new();
    private Peca? _pecaNovaEditar;
    private Peca? _pecaParaExcluir;
    private Os? _ordemServicoNovaEditar;
    private bool _confirmandoSaida;

    public TecnicoPage(Os os, Peca? peca = null, BancoLocal bancoLocal = null)
    {
        InitializeComponent();
        _bancoLocal = bancoLocal ?? new BancoLocal();
        _ordemServico = os;

        pAparelho.ItemsSource = ListasDados.Aparelhos.ToList();
        pAparelho.ItemDisplayBinding = new Binding(nameof(ItemLista.Nome));

        pMarca.ItemsSource = ListasDados.Marcas.ToList();
        pMarca.ItemDisplayBinding = new Binding(nameof(ItemLista.Nome));

        cvPecas.ItemsSource = _pecas;
        CarregarCampos();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ListaDadosAsync(online: false);
        await CarregarPecasAsync();
    }

    private async Task ListaDadosAsync(bool online)
    {
        try
        {
            var pecas = await _bancoLocal.ObterPecasCadastradasAsync();

            cvPecas.ItemsSource = pecas;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar os dados: {ex.Message}", "OK");
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (!_confirmandoSaida)
            _ = ConfirmarSaidaAsync();

        return true;
    }

    private async Task ConfirmarSaidaAsync()
    {
        _confirmandoSaida = true;
        try
        {
            bool ok = await DisplayAlertAsync("Sair", "Tem certeza que deseja sair? As alterações não salvas serão perdidas.", "Sim", "Não");
            if (!ok) return;

            await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
        }
        finally
        {
            _confirmandoSaida = false;
        }
    }

    #region Celular/PC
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
            Campos.Padding = new Thickness(15);

            GridCampos.RowDefinitions = CriarLinhas(Enumerable.Repeat(GridLength.Auto, 9).ToArray());
            GridCampos.RowSpacing = 12;
            GridCampos.ColumnDefinitions = CriarColunas(GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star);
            GridCampos.ColumnSpacing = 5;

            cOs.IsVisible = false;

            Posicionar(cEmissao, new(0, 0, 2));
            Posicionar(cGarantia, new(0, 2, 2));

            Posicionar(cAparelho, new(1, 0, 2));
            Posicionar(cMarca, new(1, 2, 2));

            Posicionar(cCodigo, new(2, 0, 2));
            Posicionar(cSerie, new(2, 2, 2));

            Posicionar(cDefeito, new(3, 0, 4));
            Posicionar(cCondAparelho, new(4, 0, 4));
            
            Posicionar(cCabo, new(5, 0, 1));
            Posicionar(cControle, new(5, 1, 1));
            Posicionar(cBase, new(5, 2, 1));
            Posicionar(cSuporte, new(5, 3, 1));
            lCabo.Text = "Cabo";
            lControle.Text = "CR";
            lBase.Text = "Base";
            lSuporte.Text = "Suporte";

            Posicionar(cCaixaAc, new(6, 0, 1));
            Posicionar(cOutroAcess, new(6, 1, 3));
            Posicionar(cObservacao, new(6, 3, 1));
            lCaixaAc.Text = "Cx Acust";
            lOutroAcess.Text = "Outros";
            lObservacao.Text = "Obs.";
            btnAddObs.Text = "+ Obs";

            Posicionar(cGridDados, new(7, 0, 6));
            cGridDados.Padding = new Thickness(10);
            GridPecasCads.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Star);
            GridPecasCads.RowSpacing = 0;

            cvPecas.ItemTemplate = (DataTemplate)Resources["TemplateCard"];
            GridCabecalho.IsVisible = false;

            cBotaoConfirmar.WidthRequest = -1;
            cBotaoConfirmar.HorizontalOptions = LayoutOptions.Fill;
            cBotaoVoltar.WidthRequest = -1;
            cBotaoVoltar.HorizontalOptions = LayoutOptions.Fill;
            Posicionar(cBotaoConfirmar, new(8, 0, 2));
            Posicionar(cBotaoVoltar, new(8, 2, 2));
        }
        else
        {
            GridCampos.RowDefinitions = CriarLinhas(Enumerable.Repeat(GridLength.Auto, 10).ToArray());
            GridCampos.RowSpacing = 25;
            GridCampos.ColumnDefinitions = CriarColunas(Enumerable.Repeat(GridLength.Star, 12).ToArray());
            GridCampos.ColumnSpacing = 10;

            Posicionar(cOs, new(0, 0, 2));
            Posicionar(cGarantia, new(0, 3, 1));
            Posicionar(cEmissao, new(0, 5, 2));

            Posicionar(cAparelho, new(1, 0, 2));
            Posicionar(cMarca, new(1, 2, 2));
            Posicionar(cCodigo, new(1, 4, 2));
            Posicionar(cSerie, new(1, 6, 4));

            Posicionar(cDefeito, new(2, 0, 12));

            Posicionar(cCondAparelho, new(3, 0, 12));

            Posicionar(cCabo, new(4, 0, 1));
            Posicionar(cControle, new(4, 1, 1));
            Posicionar(cBase, new(4, 2, 1));
            Posicionar(cSuporte, new(4, 3, 1));
            Posicionar(cCaixaAc, new(4, 4, 2));
            Posicionar(cOutroAcess, new(4, 5, 4));
            Posicionar(cObservacao, new(4, 9, 4));
            lCaixaAc.Text = "Caixa Acust";
            lOutroAcess.Text = "Outro Acessório";
            lObservacao.Text = "Observação.";
            btnAddObs.Text = "+ Adicionar observação";

            Posicionar(cGridDados, new(5, 0, 12));
            GridPecasCads.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Star);
            GridPecasCads.RowSpacing = 0;

            cvPecas.ItemTemplate = (DataTemplate)Resources["TemplateTabela"];
            GridCabecalho.IsVisible = true;
            
            Posicionar(cBotaoConfirmar, new(6, 7, 3));
            Posicionar(cBotaoVoltar, new(6, 10, 3));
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

    private void OnCodigoCompleted(object sender, EventArgs e) => eSerie.Focus();
    private void OnSerieCompleted(object sender, EventArgs e) => eDefeito.Focus();
    private void OnDefeitoCompleted(object sender, EventArgs e) => eCondAparelho.Focus();
    private void OnPecaCompleted(object sender, EventArgs e) => ePecaCodigo.Focus();
    private void OnPecaCodigoCompleted(object sender, EventArgs e) => ePecaQtde.Focus();

    private void CarregarCampos()
    {
        lblTitulo.Text = $"Ordem de Serviço {_ordemServico.OS}";

        eOs.Text = _ordemServico.OS.ToString();
        cbGarantia.IsChecked = _ordemServico.Garantia;
        eEmissao.Text = _ordemServico.DtaEmissao.ToString("dd/MM/yyyy");

        pAparelho.SelectedItem = ListasDados.Aparelhos.FirstOrDefault(a => a.Id == _ordemServico.Aparelho);
        pMarca.SelectedItem = ListasDados.Marcas.FirstOrDefault(a => a.Id == _ordemServico.Marca);
        eCodigo.Text = _ordemServico.Codigo;
        eSerie.Text = _ordemServico.NroSerie;

        eDefeito.Text = _ordemServico.Defeito;

        eCondAparelho.Text = _ordemServico.CondAparelho;

        cbCabo.IsChecked = _ordemServico.CaboAc;
        cbControle.IsChecked = _ordemServico.CR;
        cbBase.IsChecked = _ordemServico.Base;
        cbSuporte.IsChecked = _ordemServico.Suporte;
        cbCaixaAc.IsChecked = _ordemServico.CaixaAcust;
        eOutroAcess.Text = _ordemServico.Outros;
    }

    private async void OnClickedSalvarOs(object sender, EventArgs e)
    {
        bool garantia = cbGarantia.IsChecked;
        string outroAcessorio = eOutroAcess.Text?.Trim() ?? string.Empty;
        string andamento = _ordemServico.Andamento;

        if (pAparelho.SelectedItem is ItemLista ap)
            _ordemServico.Aparelho = ap.Id;

        if (pMarca.SelectedItem is ItemLista mc)
            _ordemServico.Marca = mc.Id;

        _ordemServico.Codigo = eCodigo.Text?.Trim();
        _ordemServico.NroSerie = eSerie.Text?.Trim();
        _ordemServico.Defeito = eDefeito.Text?.Trim();
        _ordemServico.CondAparelho = eCondAparelho.Text?.Trim();
        _ordemServico.Garantia = garantia;

        _ordemServico.CaboAc = cbCabo.IsChecked;
        _ordemServico.CR = cbControle.IsChecked;
        _ordemServico.Base = cbBase.IsChecked;
        _ordemServico.Suporte = cbSuporte.IsChecked;
        _ordemServico.CaixaAcust = cbCaixaAc.IsChecked;
        _ordemServico.Outros = outroAcessorio;
        _ordemServico.Acessorio = _ordemServico.CaboAc || _ordemServico.CR || _ordemServico.Base
                          || _ordemServico.Suporte || _ordemServico.CaixaAcust
                          || !string.IsNullOrWhiteSpace(outroAcessorio);

        if (andamento == "Cadastrado")
            _ordemServico.Andamento = "Vist. Técnico";
        else
            _ordemServico.Andamento = "Pronto";

        int totalPecas = (cvPecas.ItemsSource as IEnumerable<Peca>)?.Count() ?? 0;

        if (totalPecas == 0)
        {
            await DisplayAlertAsync("Alerta", "Nenhuma peça cadastrada! Cadastre alguma informação", "OK");
            return;
        }

        try
        {
            await _bancoLocal.AtualizarOSAsync(_ordemServico);
            await DisplayAlertAsync("Sucesso", $"OS {_ordemServico.OS} alterada!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível salvar: {ex.Message}", "OK");
        }
    }

    private async void btnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
    }

    #region Modal Peças
    private void OnAdicionarPecaClicked(object sender, EventArgs e) => AbrirGridModal();

    private void OnEditarPecaClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Peca peca)
            AbrirGridModal(peca);
    }

    private void AbrirGridModal(Peca? peca = null)
    {
        _pecaNovaEditar = peca;

        lTituloGridModal.Text = peca is null ? "Adicionar peça" : "Editar peça";
        ePecaNome.Text = peca?.Nome ?? string.Empty;
        ePecaCodigo.Text = peca?.CodigoPeca ?? string.Empty;
        ePecaQtde.Text = peca?.Qtde.ToString() ?? "1";

        GridModal.IsVisible = true;
        ConfirmacaoExclusaoBorder.IsVisible = false;
        ModalBorderEdicao.IsVisible = true;
        ePecaNome.Focus();
    }

    private async void OnSalvarGridModal(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ePecaNome.Text))
        {
            await DisplayAlertAsync("Atenção", "Informe o nome da peça.", "OK");
            return;
        }
        if (!int.TryParse(ePecaQtde.Text, out int qtde) || qtde <= 0)
        {
            await DisplayAlertAsync("Atenção", "Quantidade inválida.", "OK");
            return;
        }

        var peca = _pecaNovaEditar ?? new Peca { OS = _ordemServico.OS };

        peca.Nome = ePecaNome.Text.Trim();
        peca.CodigoPeca = (ePecaCodigo.Text ?? string.Empty).Trim();
        peca.Qtde = qtde;
        peca.Tecnico = 1;

        await _bancoLocal.SalvarPecasAsync(peca);

        FecharGridModal();
        await CarregarPecasAsync();
    }

    private async Task CarregarPecasAsync()
    {
        _pecas.Clear();
        foreach (var p in await _bancoLocal.ObterPecasAsync(_ordemServico.OS))
            _pecas.Add(p);

        cvPecas.ItemsSource = _pecas;
    }
    
    private void OnApagarPecaClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Peca peca) return;

        _pecaParaExcluir = peca;
        ModalBorderEdicao.IsVisible = false;
        ConfirmacaoExclusaoBorder.IsVisible = true;
        GridModal.IsVisible = true;
    }

    private async void OnExcluirPeca(object sender, EventArgs e)
    {
        if (_pecaParaExcluir is not null)
        {
            await _bancoLocal.RemoverPecasAsync(_pecaParaExcluir);
            _pecas.Remove(_pecaParaExcluir);
        }

        _pecaParaExcluir = null;
        FecharGridModal();
    }
    #endregion

    #region Modal Obs
    private void OnAdicionarObservacaoClicked(object sender, EventArgs e)
    {
        var ordemServico = (sender as BindableObject)?.BindingContext as Os ?? _ordemServico;

        AbrirGridModalObs(ordemServico);
    }

    private void AbrirGridModalObs(Os? ordemServico = null)
    {
        _ordemServicoNovaEditar = ordemServico;

        bool temObservacao = !string.IsNullOrWhiteSpace(ordemServico?.Observacao);

        lTituloGridModalObs.Text = temObservacao ? "Editar observação" : "Adicionar observação";
        eObservacao.Text = ordemServico?.Observacao ?? string.Empty;

        GridModalObs.IsVisible = true;
        ModalBorderObs.IsVisible = true;
        eObservacao.Focus();
    }

    private async void OnSalvarGridModalObs(object sender, EventArgs e)
    {
        var ordemServico = _ordemServicoNovaEditar ?? _ordemServico;
        if (ordemServico is null) return;

        string observacao = (eObservacao.Text ?? string.Empty).Trim();

        try
        {
            await _bancoLocal.AtualizarObservacaoAsync(ordemServico.OS, observacao);

            ordemServico.Observacao = observacao;
            FecharGridModalObs();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível salvar a observação: {ex.Message}", "OK");
        }
    }

    private void FecharGridModalObs()
    {
        GridModalObs.IsVisible = false;
        _pecaNovaEditar = null;
    }

    private void OnCancelarGridModalObs(object sender, EventArgs e)
    {
        _pecaParaExcluir = null;
        FecharGridModalObs();
    }
    #endregion

    #region Metodos Auxiliares
    private void FecharGridModal()
    {
        GridModal.IsVisible = false;
        _pecaNovaEditar = null;
    }

    private void OnCancelarGridModal(object sender, EventArgs e)
    {
        _pecaParaExcluir = null;
        FecharGridModal();
    }
    #endregion
}