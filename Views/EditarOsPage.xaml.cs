using CadastroClientes.Data;
using CadastroClientes.Helpers;
using CadastroClientes.Models;
using CadastroClientes.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CadastroClientes.Views;

public partial class EditarOsPage : ContentPage
{
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;
    private readonly Cliente _cliente;
    private readonly Os _ordemServico = new();
    private readonly ObservableCollection<Peca> _pecas = new();
    private readonly BancoLocal _bancoLocal = new();
    private Peca? _pecaNovaEditar;
    private Peca? _pecaParaExcluir;
    private int _tipoData;
    private Dictionary<DatePicker, Entry> _paresData = null!;
    private bool _preenchendo;
    private readonly RelatorioService _relatorioService;
    private bool _alterandoStatus;
    private bool _confirmandoSaida;

    public EditarOsPage(Cliente cliente, Os ordemServico, RelatorioService? relatorioService = null, Peca? peca = null, BancoLocal bancoLocal = null)
	{
		InitializeComponent();
        _cliente = cliente;
        _ordemServico = ordemServico;
        _bancoLocal = bancoLocal ?? new BancoLocal();
        _relatorioService = relatorioService ?? new RelatorioService(_bancoLocal);
        _paresData = new()
        {
            [pCompra] = eCompra,
            [pEmissao] = eEmissao,
            [pDtaAprovacao] = eDtaAprovacao,
            [pDtaReprovacao] = eDtaReprovacao,
            [pEntregaData] = eEntregaData
        };

        pAparelho.ItemsSource = ListasDados.Aparelhos.ToList();
        pAparelho.ItemDisplayBinding = new Binding(nameof(ItemLista.Nome));

        pMarca.ItemsSource = ListasDados.Marcas.ToList();
        pMarca.ItemDisplayBinding = new Binding(nameof(ItemLista.Nome));

        pDtaAprovacao.Date = DateTime.Today;
        eDtaAprovacao.Text = DateTime.Today.ToString("dd/MM/yyyy");
        pDtaReprovacao.Date = DateTime.Today;
        eDtaReprovacao.Text = DateTime.Today.ToString("dd/MM/yyyy");
        pEntregaData.Date = DateTime.Today;
        eEntregaData.Text = DateTime.Today.ToString("dd/MM/yyyy");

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
    private async Task CarregarPecasAsync()
    {
        _pecas.Clear();
        foreach (var p in await _bancoLocal.ObterPecasAsync(_ordemServico.OS))
            _pecas.Add(p);

        cvPecas.ItemsSource = _pecas;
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

            GridCampos.RowDefinitions = CriarLinhas(Enumerable.Repeat(GridLength.Auto, 17).ToArray());
            GridCampos.ColumnDefinitions = CriarColunas(GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star, 
                GridLength.Star, GridLength.Star);
            GridCampos.RowSpacing = 12;
            GridCampos.ColumnSpacing = 5;

            Posicionar(cOs, new(0, 0, 3));
            Posicionar(cExterno, new(0, 3, 3));

            Posicionar(cCabo, new(1, 0, 2));
            Posicionar(cControle, new(1, 2, 2));
            Posicionar(cBase, new(1, 4, 2));
            Posicionar(cSuporte, new(1, 6, 2));

            lCabo.Text = "Cabo";
            cCabo.Margin = new Thickness(0, 0, 0, 0);
            lCabo.Margin = new Thickness(0, 0, 0, 0);
            
            lControle.Text = "CR";
            cControle.Margin = new Thickness(-30, 0, 0, 0);
            lControle.Margin = new Thickness(5, 0, 0, 0);
            
            cBase.Margin = new Thickness(-60, 0, 0, 0);
            
            cSuporte.Margin = new Thickness(-50, 0, 0, 0);

            Posicionar(cCaixaAc, new(2, 0, 2));
            Posicionar(cOutroAcess, new(2, 2, 4));

            lCaixaAc.Text = "Cxa Acus";
            lOutroAcess.Text = "Outro";

            Posicionar(cNome, new(3, 0, 6));

            Posicionar(cTelefone, new(4, 0, 3));
            Posicionar(cEmissao, new(4, 3, 3));
            grIconeData.WidthRequest = 25;

            Posicionar(cGarantia, new(5, 0, 3));
            Posicionar(cBtnGarantia, new(5, 3, 3));

            Posicionar(cAparelho, new(6, 0, 3));
            Posicionar(cMarca, new(6, 3, 3));

            Posicionar(cCodigo, new(7, 0, 3));
            Posicionar(cSerie, new(7, 3, 3));

            Posicionar(cDefeito, new(8, 0, 6));
            Posicionar(cCondAparelho, new(9, 0, 6));

            Posicionar(cGridDados, new(10, 0, 6));
            btnAdicionarPeca.Text = "+ Peça";
            cGridDados.Padding = new Thickness(10);
            GridPecasCads.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Star);
            GridPecasCads.RowSpacing = 0;

            cvPecas.ItemTemplate = (DataTemplate)Resources["TemplateCard"];
            GridCabecalho.IsVisible = false;

            Posicionar(cCadastro, new(11, 0, 3));
            Posicionar(cTecnico, new(11, 3, 3));

            Posicionar(cAprovado, new(12, 0, 3));
            Posicionar(cReprovado, new(12, 3, 3));

            Posicionar(cSolicitado, new(13, 0, 3));
            Posicionar(cSeparado, new(13, 3, 3));
            
            Posicionar(cPronto, new(14, 0, 3));
            Posicionar(cEntregue, new(14, 3, 3));

            cBotaoConfirmar.WidthRequest = -1;
            cBotaoConfirmar.HorizontalOptions = LayoutOptions.Fill;
            cBotaoVoltar.WidthRequest = -1;
            cBotaoVoltar.HorizontalOptions = LayoutOptions.Fill;
            Posicionar(cBotaoConfirmar, new(15, 0, 3));
            Posicionar(cBotaoVoltar, new(15, 3, 3));
        }
        else
        {
            GridCampos.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto, 
                GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto);
            GridCampos.ColumnDefinitions = CriarColunas(GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star,
                GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star, GridLength.Star);
            GridCampos.RowSpacing = 25;
            GridCampos.ColumnSpacing = 10;

            Posicionar(cOs, new(0, 0, 2));
            Posicionar(cExterno, new(0, 2, 3));
            Posicionar(cCabo, new(0, 3, 1));
            Posicionar(cControle, new(0, 4, 1));
            Posicionar(cBase, new(0, 5, 1));
            Posicionar(cSuporte, new(0, 6, 1));
            Posicionar(cCaixaAc, new(0, 7, 2));
            Posicionar(cOutroAcess, new(0, 8, 6));

            lCabo.Text = "Cabo AC";
            lControle.Text = "Controle";
            lCaixaAc.Text = "Caixa Acus";
            lOutroAcess.Text = "Outros Acessorios";

            cCabo.Margin = new Thickness(0, 0, 0, 0);
            lCabo.Margin = new Thickness(0, 0, 0, 0);
            cControle.Margin = new Thickness(0, 0, 0, 0);
            lControle.Margin = new Thickness(0, 0, 0, 0);
            cBase.Margin = new Thickness(0, 0, 0, 0);
            cSuporte.Margin = new Thickness(0, 0, 0, 0);

            Posicionar(cNome, new(1, 0, 8));
            Posicionar(cTelefone, new(1, 8, 2));
            Posicionar(cGarantia, new(1, 10, 1));
            Posicionar(cBtnGarantia, new(1, 11, 2));

            Posicionar(cAparelho, new(2, 0, 2));
            Posicionar(cMarca, new(2, 2, 2));
            Posicionar(cCodigo, new(2, 4, 2));
            Posicionar(cSerie, new(2, 6, 4));
            Posicionar(cEmissao, new(2, 10, 2));
            grIconeData.WidthRequest = 40;

            Posicionar(cDefeito, new(3, 0, 12));

            Posicionar(cCondAparelho, new(4, 0, 12));

            Posicionar(cGridDados, new(5, 0, 12));
            btnAdicionarPeca.Text = "+ Adicionar peça";
            GridPecasCads.RowDefinitions = CriarLinhas(GridLength.Auto, GridLength.Auto, GridLength.Star);
            GridPecasCads.RowSpacing = 0;

            cvPecas.ItemTemplate = (DataTemplate)Resources["TemplateTabela"];
            GridCabecalho.IsVisible = true;

            Posicionar(cCadastro, new(6, 0, 1));
            Posicionar(cTecnico, new(6, 1, 1));
            Posicionar(cAprovado, new(6, 2, 1));
            Posicionar(cReprovado, new(6, 3, 1));
            Posicionar(cSolicitado, new(6, 4, 1));
            Posicionar(cSeparado, new(6, 5, 1));
            Posicionar(cPronto, new(6, 6, 1));
            Posicionar(cEntregue, new(6, 7, 1));
            Posicionar(cBotaoConfirmar, new(6, 8, 2));
            Posicionar(cBotaoVoltar, new(6, 10, 2));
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

    private void CarregarCampos()
    {
        _preenchendo = true;
        try
        {
            lblTitulo.Text = $"Ordem de Serviço {_ordemServico.OS}";

            eOs.Text = _ordemServico.OS.ToString();
            cbExterno.IsChecked = _ordemServico.Externo;

            eNome.Text = _cliente.Nome;
            eTelefone.Text = _cliente.Telefone;
            eEmissao.Text = _ordemServico.DtaEmissao.ToString("dd/MM/yyyy");

            pAparelho.SelectedItem = ListasDados.Aparelhos.FirstOrDefault(a => a.Id == _ordemServico.Aparelho);
            pMarca.SelectedItem = ListasDados.Marcas.FirstOrDefault(a => a.Id == _ordemServico.Marca);
            eCodigo.Text = _ordemServico.Codigo;
            eSerie.Text = _ordemServico.NroSerie;
            cbGarantia.IsChecked = _ordemServico.Garantia;

            eDefeito.Text = _ordemServico.Defeito;
            eCondAparelho.Text = _ordemServico.CondAparelho;

            cbCabo.IsChecked = _ordemServico.CaboAc;
            cbControle.IsChecked = _ordemServico.CR;
            cbBase.IsChecked = _ordemServico.Base;
            cbSuporte.IsChecked = _ordemServico.Suporte;
            cbCaixaAc.IsChecked = _ordemServico.CaixaAcust;
            eOutroAcess.Text = _ordemServico.Outros;

            eRevenda.Text = _ordemServico.Revenda;
            eNroNF.Text = _ordemServico.NroNf;
            eCompra.Text = _ordemServico.DtaCompra.ToString("dd/MM/yyyy");

            string andamento = _ordemServico.Andamento ?? "";

            if (andamento == "Entregue(Reprovado)")
            {
                cbTecnico.IsChecked = true;
                cbAprovado.IsChecked = false;
                cbSolicitado.IsChecked = false;
                cbPronto.IsChecked = false;
                cbReprovado.IsChecked = true;
                cbEntregue.IsChecked = true;
            }
            else
            {
                string[] fluxo = { "Vist. Técnico", "Aprovado", "Peça Solicitada", "Pronto", "Entregue" };
                int atual = Array.IndexOf(fluxo, andamento);

                cbTecnico.IsChecked = atual >= 0;
                cbAprovado.IsChecked = atual >= 1;
                cbSolicitado.IsChecked = atual >= 2;
                cbPronto.IsChecked = atual >= 3;
                cbEntregue.IsChecked = atual >= 4;
                cbReprovado.IsChecked = andamento == "Reprovado";
            }

            if (andamento == "Entregue" || andamento == "Entregue(Reprovado)")
            {
                cbTecnico.IsEnabled = false;
                cbAprovado.IsEnabled = false;
                cbReprovado.IsEnabled = false;
                cbSolicitado.IsEnabled = false;
                cbPronto.IsEnabled = false;
            }
            else
            {
                cbTecnico.IsEnabled = true;
                cbAprovado.IsEnabled = true;
                cbReprovado.IsEnabled = true;
                cbSolicitado.IsEnabled = true;
                cbPronto.IsEnabled = true;
            }

        }
        finally
        {
            _preenchendo = false;
        }
    }

    private void OnNomeCompleted(object sender, EventArgs e) => eTelefone.Focus();
    private void OnTelefoneCompleted(object sender, EventArgs e) => eEmissao.Focus();
    private void OnEmissaoCompleted(object sender, EventArgs e) => eCodigo.Focus();
    private void OnCodigoCompleted(object sender, EventArgs e) => eSerie.Focus();
    private void OnSerieCompleted(object sender, EventArgs e) => eDefeito.Focus();
    private void OnDefeitoCompleted(object sender, EventArgs e) => eCondAparelho.Focus();
    private void OnPecaCompleted(object sender, EventArgs e) => ePecaCodigo.Focus();
    private void OnPecaCodigoCompleted(object sender, EventArgs e) => ePecaQtde.Focus();
    private void OnQtdeCompleted(object sender, EventArgs e) => ePecaValor.Focus();
    private void OnRevendaCompleted(object sender, EventArgs e) => eNroNF.Focus();
    private void OnNroNFCompleted(object sender, EventArgs e) => eCompra.Focus();

    #region Botoes
    private async void OnClickedSalvarOs(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(eNome.Text))
        {
            await DisplayAlertAsync("Erro", "Informe o nome do cliente.", "OK");
            eNome.Focus();
            return;
        }

        if (!DateTime.TryParseExact(eEmissao.Text, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var dataEmissao))
        {
            await DisplayAlertAsync("Erro", "Informe a data de emissão.", "OK");
            eEmissao.Focus();
            return;
        }

        bool garantia = cbGarantia.IsChecked;
        string outroAcessorio = eOutroAcess.Text?.Trim() ?? string.Empty;

        string andamento =
            cbPronto.IsChecked ? "Pronto" :
            cbSeparado.IsChecked ? "Separado p/ Montagem" :
            cbSolicitado.IsChecked ? "Peça Solicitada" :
            cbReprovado.IsChecked ? "Reprovado" :
            cbAprovado.IsChecked ? "Aprovado" :
            cbTecnico.IsChecked ? "Vist. Técnico" :
                                      "Cadastrado";

        _cliente.Nome = eNome.Text.Trim();
        _cliente.Telefone = eTelefone.Text?.Trim();
        _ordemServico.DtaEmissao = dataEmissao;

        if (pAparelho.SelectedItem is ItemLista ap)
            _ordemServico.Aparelho = ap.Id;

        if (pMarca.SelectedItem is ItemLista mc)
            _ordemServico.Marca = mc.Id;

        _ordemServico.Codigo = eCodigo.Text?.Trim();
        _ordemServico.NroSerie = eSerie.Text?.Trim();
        _ordemServico.Defeito = eDefeito.Text?.Trim();
        _ordemServico.CondAparelho = eCondAparelho.Text?.Trim();

        _ordemServico.Garantia = garantia;
        if (garantia)
        {
            _ordemServico.Revenda = eRevenda.Text?.Trim();
            _ordemServico.NroNf = eNroNF.Text?.Trim();
            _ordemServico.DtaCompra = DateTime.TryParseExact(eCompra.Text, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var compra)
                ? compra : DateTime.MinValue;
        }
        else
        {
            _ordemServico.Revenda = null;
            _ordemServico.NroNf = null;
            _ordemServico.DtaCompra = DateTime.MinValue;
        }

        _ordemServico.CaboAc = cbCabo.IsChecked;
        _ordemServico.CR = cbControle.IsChecked;
        _ordemServico.Base = cbBase.IsChecked;
        _ordemServico.Suporte = cbSuporte.IsChecked;
        _ordemServico.CaixaAcust = cbCaixaAc.IsChecked;
        _ordemServico.Outros = outroAcessorio;
        _ordemServico.Acessorio = _ordemServico.CaboAc || _ordemServico.CR || _ordemServico.Base
                          || _ordemServico.Suporte || _ordemServico.CaixaAcust
                          || !string.IsNullOrWhiteSpace(outroAcessorio);

        _ordemServico.Externo = cbExterno.IsChecked;
        _ordemServico.Andamento = andamento;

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
    #endregion

    #region Add/Editar Peças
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
        ePecaValor.Text = peca?.Valor.ToString("0.00", CultureInfo.GetCultureInfo("pt-BR")) ?? string.Empty;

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

        decimal valor = LerMoeda(ePecaValor.Text);
        if (valor <= 0)
        {
            await DisplayAlertAsync("Atenção", "Valor inválido.", "OK");
            return;
        }

        var peca = _pecaNovaEditar ?? new Peca { OS = _ordemServico.OS };

        peca.Nome = ePecaNome.Text.Trim();
        peca.CodigoPeca = (ePecaCodigo.Text ?? string.Empty).Trim();
        peca.Qtde = qtde;
        peca.Valor = valor;

        await _bancoLocal.SalvarPecasAsync(peca);

        FecharGridModal();
        await CarregarPecasAsync();
    }
    #endregion

    #region Apagar Peças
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

    #region Nota Fiscal
    private void OnNotaFiscalClicked(object sender, EventArgs e)
    {
        GridNfModal.IsVisible = true;
    }

    private void OnSalvarNfModal(object sender, EventArgs e)
    {
        _ordemServico.Revenda = eRevenda.Text;
        _ordemServico.NroNf = eNroNF.Text;
        if (DateTime.TryParseExact(eCompra.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
            _ordemServico.DtaCompra = data;
        GridNfModal.IsVisible = false;
    }
    #endregion

    #region Datas
    private void OnAprovarChk(object sender, CheckedChangedEventArgs e)
    {
        if (_preenchendo || !e.Value) return;

        if (_alterandoStatus) return;

        if (e.Value && cbReprovado.IsChecked)
        {
            _alterandoStatus = true;
            cbReprovado.IsChecked = false;
            _alterandoStatus = false;
        }

        var peca = _pecaNovaEditar ?? new Peca { OS = _ordemServico.OS };
        AbrirGridDatas(peca, 1);
    }

    private void OnReprovarChk(object sender, CheckedChangedEventArgs e)
    {
        if (_preenchendo || !e.Value) return;

        if (_alterandoStatus) return;

        if (e.Value && cbAprovado.IsChecked)
        {
            _alterandoStatus = true;
            cbAprovado.IsChecked = false;
            _alterandoStatus = false;
        }

        var peca = _pecaNovaEditar ?? new Peca { OS = _ordemServico.OS };
        AbrirGridDatas(peca, 2);
    }

    private void AbrirGridDatas(Peca? peca, int tipo)
    {
        _pecaNovaEditar = peca;

        lblDatasDefinir.Text = tipo == 1 ? "Data Aprovação" : "Data Reprovação";

        _tipoData = tipo;

        GridDataModal.IsVisible = true;
        ModalDatas.IsVisible = true;
        if(tipo == 1)
        {
            bDtaAprovacao.IsVisible = true;
            bDtaReprovacao.IsVisible = false;
            eDtaAprovacao.Focus();
        }
        else
        {
            bDtaAprovacao.IsVisible = false;
            bDtaReprovacao.IsVisible = true;
            eDtaReprovacao.Focus();
        }
    }

    private async void OnSalvarDatasModal(object sender, EventArgs e)
    {
        if (_cliente is null) return;

        bool aprovacao = _tipoData == 1;
        string nomeData = aprovacao ? "Aprovação" : "Reprovação";
        string? texto = aprovacao ? eDtaAprovacao.Text : eDtaReprovacao.Text;

        if (!DateTime.TryParse(texto, CultureInfo.GetCultureInfo("pt-BR"),
                               DateTimeStyles.None, out var data))
        {
            await DisplayAlertAsync("Atenção", "Informe uma data válida (dd/MM/aaaa).", "OK");
            return;
        }

        try
        {
            int alteradas = await _bancoLocal.AtualizarDatasPecasAsync(_ordemServico.OS, 
                aprovacao ? data : null, aprovacao ? null : data);

            if (alteradas == 0)
            {
                await DisplayAlertAsync("Atenção", "Esta OS não tem peças para receber a data.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", $"Data de {nomeData} definida.", "OK");
            FecharGridModal();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível salvar a data: {ex.Message}", "OK");
        }
    }
    #endregion

    #region Entregue
    private void OnEntregueChk(object sender, CheckedChangedEventArgs e)
    {
        if (_preenchendo || !e.Value) return;

        GridEntregaModal.IsVisible = true;
    }

    private async void OnSalvarEntregaModal(object sender, EventArgs e)
    {
        if (_cliente is null) return;

        if (!DateTime.TryParse(eEntregaData.Text, CultureInfo.GetCultureInfo("pt-BR"),
                               DateTimeStyles.None, out var data))
        {
            await DisplayAlertAsync("Atenção", "Informe uma data válida!", "OK");
            return;
        }

        decimal valorPago = LerMoeda(eEntregaValor.Text);
        if (eEntregaValor.Text == "" || eEntregaValor.Text == null)
        {
            await DisplayAlertAsync("Atenção", "Informe o valor pago!", "OK");
            return;
        }

        string? forma = pEntregaPagamento.SelectedItem.ToString();
        if(forma is null || forma == "")
        {
            await DisplayAlertAsync("Atenção", "Informe a forma do pagamento!", "OK");
            return;
        }


        try
        {
            bool chkAprova = cbAprovado.IsChecked;

            bool andamento = false;

            if (chkAprova)
                andamento = true;

            int alteradas = await _bancoLocal.AtualizarEntregaAsync(_ordemServico.OS, data, valorPago, forma, andamento);

            if (alteradas == 0)
            {
                await DisplayAlertAsync("Atenção", "Esta OS não tem peças para receber a data.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", $"Aparelho entregue!", "OK");
            FecharGridModal();
            await Shell.Current.GoToAsync(nameof(OrdemServicoPage));

            string caminho = await _relatorioService.GerarPdfOsAsync(_cliente, _ordemServico);

            await Launcher.Default.OpenAsync(
                new OpenFileRequest($"OS {_ordemServico.OS}", new ReadOnlyFile(caminho)));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível salvar a data: {ex.Message}", "OK");
        }
    }
    #endregion

    #region Metodos Auxiliares
    private void FecharGridModal()
    {
        GridModal.IsVisible = false;
        GridNfModal.IsVisible = false;
        GridDataModal.IsVisible = false;
        GridEntregaModal.IsVisible = false;
        _pecaNovaEditar = null;
    }

    private void OnCancelarGridModal(object sender, EventArgs e)
    {
        _pecaParaExcluir = null;
        FecharGridModal();
    }

    private static decimal LerMoeda(string? texto)
    {
        var digitos = new string((texto ?? "").Where(char.IsDigit).ToArray());
        return digitos.Length == 0 ? 0m : long.Parse(digitos) / 100m;
    }

    private void OnDataSelecionada(object? sender, DateChangedEventArgs e)
    {
        if (sender is not DatePicker picker)
            return;

        DateTime? nova = e.NewDate;

        if (nova is null)
            return;

        if (_paresData.TryGetValue(picker, out var entry))
            entry.Text = nova.Value.ToString("dd/MM/yyyy");
    }

    private void OnDataTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry)
            return;

        var picker = _paresData.FirstOrDefault(p => p.Value == entry).Key;

        if (picker is null)
            return;

        if (DateTime.TryParseExact(e.NewTextValue, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            && data >= picker.MinimumDate
            && data <= picker.MaximumDate)
        {
            picker.Date = data;
        }
    }

    private void OnExibirSelecionado(object? sender, EventArgs e)
    {
        pEntregaPagamento.Title = pEntregaPagamento.SelectedIndex >= 0 ? string.Empty : "Escolha";
    }
    #endregion
}