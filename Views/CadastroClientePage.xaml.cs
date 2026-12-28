using CadastroClientes.Data;
using CadastroClientes.Helpers;
using CadastroClientes.Models;
using CadastroClientes.Services;
using System.Globalization;
using System.Text.RegularExpressions;
using Plugin.Maui.OCR;
using SkiaSharp;

namespace CadastroClientes.Views;

public partial class CadastroClientePage : ContentPage
{
    private readonly BancoLocal _bancoLocal;
    private readonly ApiService _apiService;
    private readonly RelatorioService _relatorioService;
    private Dictionary<DatePicker, Entry> _paresData = null!;
    private List<Cliente> _clientesModal = new();
    private Cliente? _clienteSelecionado;
    private bool _confirmandoSaida;

    public CadastroClientePage(ApiService apiService, RelatorioService relatorioService)
	{
		InitializeComponent();
        _bancoLocal = new BancoLocal();
        _apiService = apiService;
        _relatorioService = relatorioService;
        _paresData = new()
        {
            [pCompra] = eCompra,
            [pEmissao] = eEmissao
        };
        pCompra.MaximumDate = DateTime.Today;
        pEmissao.Date = DateTime.Today;
        eEmissao.Text = DateTime.Today.ToString("dd/MM/yyyy");
        AplicarPermissoes();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ListaDadosAsync(online: false);

        //bool online = await _sincronizacao.SincronizarAsync();

        //if (online)
        //    await ListaDadosAsync(online: true);
    }

    #region Botões
    protected override bool OnBackButtonPressed()
    {
        if(!_confirmandoSaida)
            _ = ConfirmarSaidaAsync();

        return true;
    }

    private async Task ConfirmarSaidaAsync()
    {
        _confirmandoSaida = true;
        try
        {
            bool ok = await DisplayAlertAsync("Sair", "Tem certeza que deseja sair? As alterações não salvas serão perdidas.", "Sim", "Não");
            if (!ok) 
                return;

            await Shell.Current.GoToAsync(nameof(ClientesPage));
        }
        finally
        {
            _confirmandoSaida = false;
        }
    }

    private async void AplicarPermissoes()
    {
        if (Sessao.EhTecnico)
        {
            await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
            return;
        }
    }

    private async Task ListaDadosAsync(bool online)
    {
        try
        {
            var cidades = await _bancoLocal.ObterLocalidadesAsync();
            var aparelhos = await _bancoLocal.ObterAparelhosAsync();
            var marcas = await _bancoLocal.ObterMarcasAsync();

            ListasDados.Carregar(cidades, aparelhos, marcas);

            pCidade.ItemsSource = ListasDados.Cidades.ToList();
            pAparelho.ItemsSource = ListasDados.Aparelhos.ToList();
            pMarca.ItemsSource = ListasDados.Marcas.OrderBy(x => x.Nome).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível carregar os dados: {ex.Message}", "OK");
        }
    }

    public async void OnNovoClienteClicked(object sender, EventArgs e)
    {
        _clienteSelecionado = null;
        HabilitarCamposCliente(true);
        LimparCamposCliente();
    }

    public async void OnSelecionarClienteClicked(object sender, EventArgs e)
    {
        _clientesModal = (await _bancoLocal.ObterClientesAsync()).OrderBy(c => c.Nome).ToList();

        eBuscaModal.Text = string.Empty;
        cvClientesModal.SelectedItem = null;
        btnConfirmarModal.IsEnabled = false;
        cvClientesModal.ItemsSource = _clientesModal;

        GridModal.IsVisible = true;
    }

    private void OnBuscaModalChanged(object sender, TextChangedEventArgs e)
    {
        string texto = (e.NewTextValue ?? string.Empty).Trim();
        var cmp = StringComparison.CurrentCultureIgnoreCase;

        cvClientesModal.ItemsSource = string.IsNullOrEmpty(texto)
            ? _clientesModal
            : _clientesModal.Where(c =>
                  (c.Nome ?? "").Contains(texto, cmp) ||
                  SomenteDigitos(c.Telefone).Contains(SomenteDigitos(texto)) && SomenteDigitos(texto).Length > 0)
              .ToList();
    }

    private void OnClienteModalSelecionado(object sender, SelectionChangedEventArgs e)
    {
        btnConfirmarModal.IsEnabled = e.CurrentSelection.Count > 0;
    }

    private void OnSelecionarGridModal(object sender, EventArgs e)
    {
        if (cvClientesModal.SelectedItem is not Cliente cliente)
            return;

        _clienteSelecionado = cliente;

        eNome.Text = cliente.Nome ?? string.Empty;
        eTelefone.Text = cliente.Telefone ?? string.Empty;
        eEndereco.Text = cliente.Endereco ?? string.Empty;
        eBairro.Text = cliente.Bairro ?? string.Empty;
        pCidade.SelectedItem = (pCidade.ItemsSource as IEnumerable<ItemLista>)?
            .FirstOrDefault(c => c.Id == cliente.Cidade);
        eCep.Text = cliente.CEP.ToString();

        HabilitarCamposCliente(true);
        FecharGridModal();
    }

    private void OnCancelarGridModal(object sender, EventArgs e) => FecharGridModal();

    private void FecharGridModal()
    {
        GridModal.IsVisible = false;
        GridModalImagem.IsVisible = false;
        _fotoEtiqueta = null;
    } 

    private void HabilitarCamposCliente(bool habilitado)
    {
        eNome.IsEnabled = habilitado;
        eNome.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
        eTelefone.IsEnabled = habilitado;
        eTelefone.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
        eEndereco.IsEnabled = habilitado;
        eEndereco.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
        eBairro.IsEnabled = habilitado;
        eBairro.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
        pCidade.IsEnabled = habilitado;
        pCidade.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
        eCep.IsEnabled = habilitado;
        eCep.BackgroundColor = habilitado ? Colors.White : Colors.LightGray;
    }

    private void OnNomeCompleted(object sender, EventArgs e) => eTelefone.Focus();
    private void OnTelefoneCompleted(object sender, EventArgs e) => eEmissao.Focus();
    private void OnEmissaoCompleted(object sender, EventArgs e) => eEndereco.Focus();
    private void OnEnderecoCompleted(object sender, EventArgs e) => eBairro.Focus();
    private void OnCodigoCompleted(object sender, EventArgs e) => eSerie.Focus();
    private void OnSerieCompleted(object sender, EventArgs e) => eDefeito.Focus();
    private void OnDefeitoCompleted(object sender, EventArgs e) => eCondAparelho.Focus();
    private void OnRevendaCompleted(object sender, EventArgs e) => eNroNf.Focus();
    private void OnNroNfCompleted(object sender, EventArgs e) => eCompra.Focus();

    private void LimparCamposCliente()
    {
        eNome.Text = string.Empty;
        eTelefone.Text = string.Empty;
        eEndereco.Text = string.Empty;
        eBairro.Text = string.Empty;
        pCidade.SelectedItem = null;
        eCep.Text = string.Empty;
    }

    private static string SomenteDigitos(string? s) =>
        new string((s ?? "").Where(char.IsDigit).ToArray());

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        bool externo = cbExterno.IsChecked;
        string nome = eNome.Text?.Trim() ?? string.Empty;
        string telefone = Mascara.SomenteDigitos(eTelefone.Text);
        string cep = Mascara.SomenteDigitos(eCep.Text);
        DateTime emissao = eEmissao.Text != null && DateTime.TryParse(eEmissao.Text, out var parsedEmissao) ? parsedEmissao : DateTime.Now;
        DateTime compra = eCompra.Text != null && DateTime.TryParse(eCompra.Text, out var parsedCompra) ? parsedCompra : DateTime.MinValue;

        bool garantia = cbGarantia.IsChecked;
        bool caboAc = cbCabo.IsChecked;
        bool controle = cbControle.IsChecked;
        bool baseT = cbBase.IsChecked;
        bool suporte = cbSuporte.IsChecked;
        bool caixaAc = cbCaixaAc.IsChecked;
        string outroAcessorio = eOutroAcess.Text?.Trim() ?? string.Empty;

        bool acessorio = false;

        if (string.IsNullOrWhiteSpace(nome))
        {
            await DisplayAlertAsync("Erro", "Informe o nome do cliente.", "OK");
            eNome.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(telefone))
        {
            await DisplayAlertAsync("Erro", "Informe o telefone do cliente.", "OK");
            eTelefone.Focus();
            return;
        }

        if (pCidade.SelectedItem is not ItemLista cidade)
        {
            await DisplayAlertAsync("Erro", "Informe a cidade.", "OK");
            pCidade.Focus();
            return;
        }

        if (pAparelho.SelectedItem is not ItemLista aparelho)
        {
            await DisplayAlertAsync("Erro", "Informe o aparelho.", "OK");
            pAparelho.Focus();
            return;
        }

        if (pMarca.SelectedItem is not ItemLista marca)
        {
            await DisplayAlertAsync("Erro", "Informe a marca.", "OK");
            pMarca.Focus();
            return;
        }

        if (emissao == DateTime.MinValue)
        {
            await DisplayAlertAsync("Erro", "Informe a data de emissão.", "OK");
            eEmissao.Focus();
            return;
        }

        if (caboAc || controle || baseT || suporte || caixaAc || !string.IsNullOrWhiteSpace(outroAcessorio))
            acessorio = true;

        int idCidade = cidade.Id;
        int idAparelho = aparelho.Id;
        int idMarca = marca.Id;

        MostrarCarregando(true);
        try
        {
            int idCli = _clienteSelecionado?.IdCliente ?? 0;

            if (idCli == 0)
            {
                var existente = await _bancoLocal.ObterClientePorNomeTelefoneAsync(nome, telefone);
                idCli = existente?.IdCliente ?? 0;
            }

            if (idCli == 0)
            {
                var cliente = new Cliente
                {
                    Id = Guid.NewGuid(),
                    Nome = nome,
                    Telefone = telefone,
                    Endereco = eEndereco.Text?.Trim(),
                    Bairro = eBairro.Text?.Trim(),
                    Cidade = idCidade,
                    CEP = int.TryParse(cep, out var c) ? c : null,
                };

                await _bancoLocal.SalvarClienteAsync(cliente);
                idCli = cliente.IdCliente;
            }

            var ordemServico = new Os
            {
                IdCliente = idCli,
                DtaEmissao = emissao,
                Aparelho = idAparelho,
                Marca = idMarca,
                Codigo = eCodigo.Text?.Trim(),
                NroSerie = eSerie.Text?.Trim(),
                Defeito = eDefeito.Text?.Trim(),
                CondAparelho = eCondAparelho.Text?.Trim(),
                Garantia = garantia,
                Revenda = eRevenda.Text?.Trim(),
                NroNf = eNroNf.Text?.Trim(),
                DtaCompra = compra,
                Acessorio = acessorio,
                CaboAc = caboAc,
                CR = controle,
                Base = baseT,
                Suporte = suporte,
                CaixaAcust = caixaAc,
                Outros = outroAcessorio,
                Externo = externo,
                Andamento = "Cadastrado"
            };

            int numeroOs = ordemServico.OS;

            await DisplayAlertAsync("Sucesso", $"Cliente salvo com a OS {numeroOs}!", "OK");
            btnCadastrar.IsEnabled = true;

            try
            {
                string caminho = await _relatorioService.GerarNroOsAsync(ordemServico);

                await Launcher.Default.OpenAsync(
                    new OpenFileRequest($"OS {ordemServico.OS}", new ReadOnlyFile(caminho)));
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Erro", $"Não foi possível gerar a OS: {ex.Message}", "OK");
            }

            LimparCampos();
            await Shell.Current.GoToAsync(nameof(ClientesPage));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"Não foi possível cadastrar o cliente: {ex.Message}", "OK");
        }
        finally
        {
            MostrarCarregando(false);
        }
    }

    private void MostrarCarregando(bool carregando)
    {
        spCadastrar.IsVisible = carregando;
        spCadastrar.IsRunning = carregando;

        btnCadastrar.IsEnabled = !carregando;
        btnCadastrar.Text = carregando ? string.Empty : "Cadastrar";
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClientesPage));
    }

    private void LimparCampos()
    {
        cbExterno.IsChecked = false;
        eNome.Text = string.Empty;
        eTelefone.Text = string.Empty;
        eCep.Text = string.Empty;
        pAparelho.SelectedItem = null;
        eTelefone.Text = string.Empty;
        eEndereco.Text = string.Empty;
        eBairro.Text = string.Empty;
        pAparelho.SelectedItem = null;
        eCodigo.Text = string.Empty;
        eSerie.Text = string.Empty;
        eDefeito.Text = string.Empty;
        eCondAparelho.Text = string.Empty;
        eRevenda.Text = string.Empty;
        eNroNf.Text = string.Empty;
        cbCabo.IsChecked = false;
        cbControle.IsChecked = false;
        cbBase.IsChecked = false;
        cbSuporte.IsChecked = false;
        cbCaixaAc.IsChecked = false;
        eOutroAcess.Text = string.Empty;
        _clienteSelecionado = null;
    }
    #endregion

    #region Exibição
    private const double LarguraMinimaDesktop = 700;
    private bool? _compacto;

    private readonly record struct Posicao(int Linha, int Coluna, int Span);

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
            GridCampos.RowDefinitions = CriarLinhas(17);
            GridCampos.RowSpacing = 18;
            Formulario.Padding = new Thickness(15);

            lblTitulo.FontSize = 24;
            lblTitulo.Margin = new Thickness(0, 15, 0, 0);

            Posicionar(cOs, new(0, 0, 6)); //Linha, Coluna e Tamanho (Span)
            Posicionar(cExterno, new(0, 6, 6));

            Posicionar(cClienteExistente, new(1, 0, 6));
            Posicionar(cNovoCliente, new(1, 6, 6));

            lCliExistente.Text = "Cliente exis.";

            Posicionar(cNome, new(2, 0, 12));

            Posicionar(cTelefone, new(3, 0, 6));
            Posicionar(cEmissao, new(3, 6, 6));

            //eEmissao.Margin = new Thickness(10, 0, 0, 0);

            Posicionar(cCep, new(4, 0, 5));
            Posicionar(cCidade, new(4, 5, 7));
            Posicionar(cEndereco, new(5, 0, 12));
            Posicionar(cBairro, new(6, 0, 12));

            cFoto.IsVisible = true;
            Posicionar(cFoto, new(7, 0, 3));
            bdPhoto.HorizontalOptions = LayoutOptions.Start;
            bdPhoto.WidthRequest = 50;
            bdPhoto.HeightRequest = 45;
            icPhoto.WidthRequest = 30;
            icPhoto.HeightRequest = 45;

            lblAddAp.Text = "+ Aparelho";
            Posicionar(cAddAp, new(7, 3, 4));
            lblRemAp.Text = "- Aparelho";
            Posicionar(cRemAp, new(7, 7, 4));

            Posicionar(cAparelho, new(8, 0, 6));
            Posicionar(cMarca, new(8, 6, 6));

            Posicionar(cCodigo, new(9, 0, 6));
            Posicionar(cSerie, new(9, 6, 6));

            Posicionar(cDefeito, new(10, 0, 12));

            Posicionar(cCondAparelho, new(11, 0, 12));

            Posicionar(cGarantia, new(12, 0, 4));
            Posicionar(cRevenda, new(12, 4, 8));

            Posicionar(cNroNf, new(13, 0, 6));
            Posicionar(cCompra, new(13, 6, 6));

            Posicionar(cCabo, new(14, 0, 3));
            Posicionar(cControle, new(14, 3, 3));
            Posicionar(cBase, new(14, 6, 3));
            Posicionar(cSuporte, new(14, 9, 3));

            Posicionar(cCaixaAc, new(15, 0, 4));
            Posicionar(cOutroAcess, new(15, 4, 8));

            lCabo.Text = "Cabo";
            lControle.Text = "CR";
            lSuporte.Text = "Sup.";
            lCaixa.Text = "Cx Acus";
            lOutroAcess.Text = "Outros";
            eOutroAcess.Placeholder = "Outros";

            Posicionar(cBotoes, new(16, 0, 12));
            cBotoes.HorizontalOptions = LayoutOptions.Start;

            bEmissao.WidthRequest = 130;
            bEmissao.HorizontalOptions = LayoutOptions.Start;
            eEmissao.Margin = new Thickness(0, 0, 0, 0);
            eEmissao.WidthRequest = 100;
            grIconeData.WidthRequest = 25;
            lblIconeData.HorizontalOptions = LayoutOptions.Start;
            lblIconeData.VerticalOptions = LayoutOptions.Center;

            bCompra.WidthRequest = 130;
            bCompra.HorizontalOptions = LayoutOptions.Start;
            eCompra.Margin = new Thickness(0, 0, 0, 0);
            eCompra.WidthRequest = 100;
            grIconeCompra.WidthRequest = 25;
            lblIconeCompra.HorizontalOptions = LayoutOptions.Start;
            lblIconeCompra.VerticalOptions = LayoutOptions.Center;
        }
        else
        {
            GridCampos.RowDefinitions = CriarLinhas(10);
            GridCampos.RowSpacing = 35;
            Formulario.Padding = new Thickness(50);

            lblTitulo.FontSize = 30;
            lblTitulo.Margin = new Thickness(0, 30, 0, 0);

            Posicionar(cOs, new(0, 0, 2));
            Posicionar(cExterno, new(0, 2, 2));
            Posicionar(cClienteExistente, new(0, 4, 4));
            Posicionar(cNovoCliente, new(0, 8, 4));

            Posicionar(cNome, new(1, 0, 6));
            Posicionar(cTelefone, new(1, 6, 3));
            Posicionar(cEmissao, new(1, 9, 3));
            
            Posicionar(cCep, new(2, 0, 1));
            Posicionar(cEndereco, new(2, 1, 6));
            Posicionar(cBairro, new(2, 7, 3));
            Posicionar(cCidade, new(2, 10, 2));

            Posicionar(cAddAp, new(3, 0, 6));
            Posicionar(cRemAp, new(3, 6, 12));

            Posicionar(cAparelho, new(4, 0, 2));
            Posicionar(cMarca, new(4, 2, 2));
            Posicionar(cCodigo, new(4, 4, 4));
            Posicionar(cSerie, new(4, 8, 4));

            Posicionar(cDefeito, new(5, 0, 12));
            Posicionar(cCondAparelho, new(6, 0, 12));

            Posicionar(cGarantia, new(7, 0, 2));
            Posicionar(cRevenda, new(7, 2, 3));
            Posicionar(cNroNf, new(7, 5, 4));
            Posicionar(cCompra, new(7, 9, 3));
            Posicionar(cCabo, new(8, 0, 1));

            Posicionar(cControle, new(8, 1, 1));
            Posicionar(cBase, new(8, 2, 1));
            Posicionar(cSuporte, new(8, 3, 1));
            Posicionar(cCaixaAc, new(8, 4, 2));
            Posicionar(cOutroAcess, new(8, 5, 5));

            Posicionar(cBotoes, new(9, 0, 12));
            cBotoes.HorizontalOptions = LayoutOptions.End;

            cFoto.IsVisible = false;

            lCliExistente.Text = "Cliente existente";
            eEmissao.Margin = new Thickness(50, 0, 0, 0);
            lCabo.Text = "Cabo AC";
            lControle.Text = "Controle";
            lSuporte.Text = "Suporte";
            lCaixa.Text = "Caixa Acus";
            lOutroAcess.Text = "Outros Acessórios";
            eOutroAcess.Placeholder = "Outros Acessórios";

            bEmissao.WidthRequest = 150;
            bEmissao.HorizontalOptions = LayoutOptions.Start;
            eEmissao.Margin = new Thickness(50, 0, 0, 0);
            eEmissao.WidthRequest = 145;
            grIconeData.WidthRequest = 40;
            lblIconeData.HorizontalOptions = LayoutOptions.Center;
            lblIconeData.VerticalOptions = LayoutOptions.Center;

            bCompra.WidthRequest = 150;
            bCompra.HorizontalOptions = LayoutOptions.Start;
            eCompra.WidthRequest = 145;

            bCompra.WidthRequest = 150;
            bCompra.HorizontalOptions = LayoutOptions.Start;
            eCompra.Margin = new Thickness(50, 0, 0, 0);
            eCompra.WidthRequest = 145;
            grIconeCompra.WidthRequest = 40;
            lblIconeCompra.HorizontalOptions = LayoutOptions.Center;
            lblIconeCompra.VerticalOptions = LayoutOptions.Center;
        }
    }
    #endregion

    #region Metodos Auxiliares
    private void onGarantia_Changed(object sender, CheckedChangedEventArgs e)
    {
        bool garantia = e.Value;
        var fundo = garantia ? Colors.White : Colors.LightGray;

        eRevenda.IsEnabled = garantia;
        eRevenda.BackgroundColor = fundo;

        eNroNf.IsEnabled = garantia;
        eNroNf.BackgroundColor = fundo;

        eCompra.IsEnabled = garantia;
        pCompra.IsEnabled = garantia;
        bCompra.BackgroundColor = fundo;
        lblIconeCompra.Opacity = garantia ? 1 : 0.4;

        if (!garantia)
        {
            eRevenda.Text = string.Empty;
            eNroNf.Text = string.Empty;
            eCompra.Text = string.Empty;
            pCompra.Date = null;
        }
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

    private static void Posicionar(View view, Posicao p)
    {
        Grid.SetRow(view, p.Linha);
        Grid.SetColumn(view, p.Coluna);
        Grid.SetColumnSpan(view, p.Span);
    }

    private static RowDefinitionCollection CriarLinhas(int quantidade)
    {
        var linhas = new RowDefinitionCollection();
        for (int i = 0; i < quantidade; i++)
            linhas.Add(new RowDefinition(GridLength.Auto));
        return linhas;
    }
    #endregion

    #region Imagem
    private byte[]? _fotoEtiqueta;

    private async void OnCapturarFotoClicked(object? sender, EventArgs e)
    {
        var opcao = await DisplayActionSheetAsync("Foto da etiqueta", "Cancelar", null, "Tirar foto", "Escolher da galeria");
        if (opcao is not ("Tirar foto" or "Escolher da galeria"))
            return;

        var camera = opcao == "Tirar foto";
        try
        {
            if (camera && !await PodeUsarCameraAsync())
                return;

            var foto = camera ? await MediaPicker.Default.CapturePhotoAsync() 
                : (await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 })).FirstOrDefault();

            if (foto is not null)
                await CarregarFotoAsync(foto, apagarArquivoTemporario: camera);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Foto", $"Não foi possível carregar a foto: {ex.Message}", "OK");
        }
    }

    private async Task<bool> PodeUsarCameraAsync()
    {
        if (MediaPicker.Default.IsCaptureSupported &&
            await Permissions.RequestAsync<Permissions.Camera>() == PermissionStatus.Granted)
            return true;

        await DisplayAlertAsync("Câmera", "Câmera indisponível ou sem permissão de acesso.", "OK");
        return false;
    }

    private async Task CarregarFotoAsync(FileResult foto, bool apagarArquivoTemporario)
    {
        try
        {
            using var origem = await foto.OpenReadAsync();
            using var memoria = new MemoryStream();
            await origem.CopyToAsync(memoria);
            var termos = await _bancoLocal.ObterTermosAsync();

            var chaves = termos.Where(t => t.Tipo == TipoTermo.Chave)
                   .Select(t => t.Texto)
                   .Concat(pMarca.ItemsSource?.OfType<ItemLista>().Select(m => m.Nome)
                           ?? Enumerable.Empty<string>())
                   .Where(t => !string.IsNullOrWhiteSpace(t))
                   .Select(Normalizar)
                   .Distinct()
                   .ToList();

            var imagem = await EndireitarAsync(memoria.ToArray(), chaves);
            _fotoEtiqueta = imagem;

            imgPreview.Source = ImageSource.FromStream(() => new MemoryStream(imagem));
            imgPreview.IsVisible = GridModalImagem.IsVisible = true;
        }
        finally
        {
            if (apagarArquivoTemporario)
            {
                try { File.Delete(foto.FullPath); } catch { }
            }
        }
    }

    private async void OnConfirmarFotoClicked(object? sender, EventArgs e)
    {
        if (_fotoEtiqueta is null || sender is not Button botao)
            return;

        botao.IsEnabled = false;
        try
        {
            await OcrPlugin.Default.InitAsync();
            var resultado = await OcrPlugin.Default.RecognizeTextAsync(_fotoEtiqueta, tryHard: true);

            if (!resultado.Success || string.IsNullOrWhiteSpace(resultado.AllText))
            {
                await DisplayAlertAsync("Leitura", "Não consegui ler a etiqueta. Tire outra foto.", "OK");
                return;
            }

            var termos = await _bancoLocal.ObterTermosAsync();

            PreencherCampos(resultado.AllText, resultado.Lines.ToList(), termos);
            GridModalImagem.IsVisible = false;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Leitura", $"Erro ao ler a etiqueta: {ex.Message}", "OK");
        }
        finally
        {
            botao.IsEnabled = true;
        }
    }

    private void PreencherCampos(string texto, List<string> linhas, IEnumerable<TermoEtiqueta> termos)
    {
        var textoNormalizado = Normalizar(texto);

        var marca = pMarca.ItemsSource?.OfType<ItemLista>().FirstOrDefault(m =>
            !string.IsNullOrWhiteSpace(m.Nome) &&
            ContemPalavra(textoNormalizado, Normalizar(m.Nome).Split(' ')[0]));

        if (marca is not null)
            pMarca.SelectedItem = marca;

        eCodigo.Text = BuscarPorTermos(linhas, termos, TipoTermo.Codigo) ?? eCodigo.Text;
        eSerie.Text = BuscarPorTermos(linhas, termos, TipoTermo.Serie) ?? eSerie.Text;
    }

    private static bool ContemPalavra(string texto, string palavra) =>
        Regex.IsMatch(texto, $@"(?<!\w){Regex.Escape(palavra)}(?!\w)");

    private static string Normalizar(string texto)
    {
        var decomposto = texto.ToUpperInvariant().Replace('Λ', 'A').Normalize(System.Text.NormalizationForm.FormD);

        return string.Concat(decomposto.Where(c =>
            CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).Trim();
    }

    private static string? BuscarPorTermos(List<string> linhas, IEnumerable<TermoEtiqueta> termos, TipoTermo tipo)
    {
        var opcoes = termos.Where(t => t.Tipo == tipo && !string.IsNullOrWhiteSpace(t.Texto))
            .Select(t => Regex.Escape(Normalizar(t.Texto))).OrderByDescending(t => t.Length).ToList();

        if (opcoes.Count == 0)
            return null;

        var rotulo = $@"(?<!\w)({string.Join("|", opcoes)})(?!\w)";
        return BuscarValor(linhas.Select(Normalizar).ToList(), rotulo);
    }


    private static string? BuscarValor(List<string> linhas, string rotulo)
    {
        for (var i = 0; i < linhas.Count; i++)
        {
            var match = Regex.Match(linhas[i], rotulo, RegexOptions.IgnoreCase);
            if (!match.Success)
                continue;

            var valor = PrimeiroCodigo(linhas[i][(match.Index + match.Length)..])
                        ?? PrimeiroCodigo(linhas.ElementAtOrDefault(i + 1) ?? "");

            if (valor is not null)
                return valor;
        }
        return null;
    }

    private static string? PrimeiroCodigo(string trecho) =>
        Regex.Matches(trecho, @"[A-Za-z0-9][A-Za-z0-9\-/\.]{3,}")
             .Select(m => m.Value.TrimEnd('.', '-', '/'))
             .FirstOrDefault(v => v.Any(char.IsDigit));

    private static async Task<byte[]> EndireitarAsync(byte[] original, List<string> chaves)
    {
        using var bitmap = Decodificar(original);
        var melhorImagem = original;
        var melhorNota = -1;

        foreach (var angulo in new[] { 0, 90, 180, 270 })
        {
            using var girado = Girar(bitmap, angulo);
            using var dados = girado.Encode(SKEncodedImageFormat.Jpeg, 90);
            var bytes = dados.ToArray();

            var resultado = await OcrPlugin.Default.RecognizeTextAsync(bytes, tryHard: true);
            var nota = resultado.Success ? Pontuar(resultado.AllText, chaves) : 0;

            if (nota > melhorNota)
                (melhorNota, melhorImagem) = (nota, bytes);
        }

        return melhorImagem;
    }

    private static int Pontuar(string texto, List<string> chaves)
    {
        var t = Normalizar(texto);

        return chaves.Count(c => ContemPalavra(t, c)) * 10 + Regex.Matches(t, @"\b[A-Z]{4,}\b").Count;
    }

    private static SKBitmap Decodificar(byte[] bytes)
    {
        using var dados = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(dados);
        using var bitmap = SKBitmap.Decode(codec);

        return Girar(bitmap, codec.EncodedOrigin switch
        {
            SKEncodedOrigin.RightTop => 90,
            SKEncodedOrigin.BottomRight => 180,
            SKEncodedOrigin.LeftBottom => 270,
            _ => 0
        });
    }

    private static SKBitmap Girar(SKBitmap origem, int angulo)
    {
        var deitado = angulo is 90 or 270;
        var destino = new SKBitmap(deitado ? origem.Height : origem.Width,
                                   deitado ? origem.Width : origem.Height);

        using var canvas = new SKCanvas(destino);
        canvas.Translate(destino.Width / 2f, destino.Height / 2f);
        canvas.RotateDegrees(angulo);
        canvas.Translate(-origem.Width / 2f, -origem.Height / 2f);
        canvas.DrawBitmap(origem, 0, 0, SKSamplingOptions.Default);

        return destino;
    }
    #endregion
}