using System.Globalization;
using CadastroClientes.Models;

namespace CadastroClientes.Views;

public partial class AparelhoView : ContentView
{
    public event EventHandler? FotoSolicitada;

    public AparelhoView(List<ItemLista> aparelhos, List<ItemLista> marcas)
    {
        InitializeComponent();
        pAparelho.ItemsSource = aparelhos;
        pMarca.ItemsSource = marcas;
        pCompra.MaximumDate = DateTime.Today;
    }

    public Picker CampoMarca => pMarca;
    public Entry CampoCodigo => eCodigo;
    public Entry CampoSerie => eSerie;

    public string? Validar()
    {
        if (pAparelho.SelectedItem is null) return "Informe o aparelho.";
        if (pMarca.SelectedItem is null) return "Informe a marca.";
        return null;
    }

    public Os CriarOs(int idCliente, DateTime emissao, bool externo)
    {
        var outros = eOutroAcess.Text?.Trim() ?? string.Empty;
        DateTime.TryParseExact(eCompra.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var compra);

        return new Os
        {
            IdCliente = idCliente,
            DtaEmissao = emissao,
            Externo = externo,
            Aparelho = ((ItemLista)pAparelho.SelectedItem!).Id,
            Marca = ((ItemLista)pMarca.SelectedItem!).Id,
            Codigo = eCodigo.Text?.Trim(),
            NroSerie = eSerie.Text?.Trim(),
            Defeito = eDefeito.Text?.Trim(),
            CondAparelho = eCondAparelho.Text?.Trim(),
            Garantia = cbGarantia.IsChecked,
            Revenda = eRevenda.Text?.Trim(),
            NroNf = eNroNf.Text?.Trim(),
            DtaCompra = compra,
            CaboAc = cbCabo.IsChecked,
            CR = cbControle.IsChecked,
            Base = cbBase.IsChecked,
            Suporte = cbSuporte.IsChecked,
            CaixaAcust = cbCaixaAc.IsChecked,
            Outros = outros,
            Acessorio = cbCabo.IsChecked || cbControle.IsChecked || cbBase.IsChecked ||
                        cbSuporte.IsChecked || cbCaixaAc.IsChecked || outros.Length > 0,
            Andamento = "Cadastrado"
        };
    }

    private void OnFotoClicked(object? sender, EventArgs e) => FotoSolicitada?.Invoke(this, EventArgs.Empty);

    private void OnGarantiaChanged(object? sender, CheckedChangedEventArgs e)
    {
        var fundo = e.Value ? Colors.White : Colors.LightGray;

        eRevenda.IsEnabled = eNroNf.IsEnabled = eCompra.IsEnabled = pCompra.IsEnabled = e.Value;
        eRevenda.BackgroundColor = eNroNf.BackgroundColor = bCompra.BackgroundColor = fundo;
        lblIconeCompra.Opacity = e.Value ? 1 : 0.4;

        if (!e.Value)
        {
            eRevenda.Text = eNroNf.Text = eCompra.Text = string.Empty;
            pCompra.Date = null;
        }
    }

    private void OnDataSelecionada(object? sender, DateChangedEventArgs e)
    {
        if (e.NewDate is DateTime data)
            eCompra.Text = data.ToString("dd/MM/yyyy");
    }

    private void OnDataTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DateTime.TryParseExact(e.NewTextValue, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var data)
            && data >= pCompra.MinimumDate && data <= pCompra.MaximumDate)
            pCompra.Date = data;
    }

    private void OnCodigoCompleted(object? sender, EventArgs e) => eSerie.Focus();
    private void OnSerieCompleted(object? sender, EventArgs e) => eDefeito.Focus();
    private void OnDefeitoCompleted(object? sender, EventArgs e) => eCondAparelho.Focus();
    private void OnRevendaCompleted(object? sender, EventArgs e) => eNroNf.Focus();
    private void OnNroNfCompleted(object? sender, EventArgs e) => eCompra.Focus();

    private static void Posicionar(View view, int linha, int coluna, int span)
    {
        Grid.SetRow(view, linha);
        Grid.SetColumn(view, coluna);
        Grid.SetColumnSpan(view, span);
    }

    public void AplicarLayout(bool compacto)
    {
        GridAparelho.RowDefinitions.Clear();
        for (var i = 0; i < (compacto ? 10 : 6); i++)
            GridAparelho.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        GridAparelho.RowSpacing = compacto ? 18 : 35;
        cFoto.IsVisible = compacto;

        if (compacto)
        {
            Posicionar(cFoto, 0, 0, 3);
            Posicionar(cAparelho, 1, 0, 6); Posicionar(cMarca, 1, 6, 6);
            Posicionar(cCodigo, 2, 0, 6); Posicionar(cSerie, 2, 6, 6);
            Posicionar(cDefeito, 3, 0, 12);
            Posicionar(cCondAparelho, 4, 0, 12);
            Posicionar(cGarantia, 5, 0, 4); Posicionar(cRevenda, 5, 4, 8);
            Posicionar(cNroNf, 6, 0, 6); Posicionar(cCompra, 6, 6, 6);
            Posicionar(cCabo, 7, 0, 3); Posicionar(cControle, 7, 3, 3);
            Posicionar(cBase, 7, 6, 3); Posicionar(cSuporte, 7, 9, 3);
            Posicionar(cCaixaAc, 8, 0, 4); Posicionar(cOutroAcess, 8, 4, 8);
            Posicionar(bvSeparador, 9, 0, 12);
        }
        else
        {
            Posicionar(cAparelho, 0, 0, 2); Posicionar(cMarca, 0, 2, 2);
            Posicionar(cCodigo, 0, 4, 4); Posicionar(cSerie, 0, 8, 4);
            Posicionar(cDefeito, 1, 0, 12);
            Posicionar(cCondAparelho, 2, 0, 12);
            Posicionar(cGarantia, 3, 0, 2); Posicionar(cRevenda, 3, 2, 3);
            Posicionar(cNroNf, 3, 5, 4); Posicionar(cCompra, 3, 9, 3);
            Posicionar(cCabo, 4, 0, 1); Posicionar(cControle, 4, 1, 1);
            Posicionar(cBase, 4, 2, 1); Posicionar(cSuporte, 4, 3, 1);
            Posicionar(cCaixaAc, 4, 4, 2); Posicionar(cOutroAcess, 4, 6, 6);
            Posicionar(bvSeparador, 5, 0, 12);
        }

        bdPhoto.HorizontalOptions = LayoutOptions.Start;
        bdPhoto.WidthRequest = 50;
        bdPhoto.HeightRequest = 45;
        icPhoto.WidthRequest = 30;
        icPhoto.HeightRequest = 45;

        lCabo.Text = compacto ? "Cabo" : "Cabo AC";
        lControle.Text = compacto ? "CR" : "Controle";
        lSuporte.Text = compacto ? "Sup." : "Suporte";
        lCaixa.Text = compacto ? "Cx Acus" : "Caixa Acus";
        lOutroAcess.Text = eOutroAcess.Placeholder = compacto ? "Outros" : "Outros Acessórios";

        bCompra.WidthRequest = compacto ? 130 : 150;
        bCompra.HorizontalOptions = LayoutOptions.Start;
        eCompra.Margin = new Thickness(compacto ? 0 : 50, 0, 0, 0);
        eCompra.WidthRequest = compacto ? 100 : 145;
        grIconeCompra.WidthRequest = compacto ? 25 : 40;
        lblIconeCompra.HorizontalOptions = compacto ? LayoutOptions.Start : LayoutOptions.Center;
        bvSeparador.WidthRequest = compacto ? 250 : 950;
    }
}