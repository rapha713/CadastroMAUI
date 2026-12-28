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
    private List<ItemLista> _aparelhos = new();
    private List<ItemLista> _marcas = new();
    private AparelhoView? _aparelhoFoto;
    private IEnumerable<AparelhoView> Aparelhos => listaAparelhos.Children.OfType<AparelhoView>();

    public CadastroClientePage(ApiService apiService, RelatorioService relatorioService)
	{
		InitializeComponent();
        _bancoLocal = new BancoLocal();
        _apiService = apiService;
        _relatorioService = relatorioService;
        _paresData = new()
        {
            [pEmissao] = eEmissao
        };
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
        if (listaAparelhos.Count > 0)
            return;

        try
        {
            var cidades = await _bancoLocal.ObterLocalidadesAsync();
            var aparelhos = await _bancoLocal.ObterAparelhosAsync();
            var marcas = await _bancoLocal.ObterMarcasAsync();

            ListasDados.Carregar(cidades, aparelhos, marcas);

            pCidade.ItemsSource = ListasDados.Cidades.ToList();
            _aparelhos = ListasDados.Aparelhos.ToList();
            _marcas = ListasDados.Marcas.OrderBy(x => x.Nome).ToList();
            AdicionarAparelho();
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
        DateTime emissao = DateTime.TryParseExact(eEmissao.Text, "dd/MM/yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var data) ? data : DateTime.Now;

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

        foreach (var view in Aparelhos)
        {
            if (view.Validar() is string erro)
            {
                await DisplayAlertAsync("Erro", erro, "OK");
                return;
            }
        }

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
                    Cidade = cidade.Id,
                    CEP = int.TryParse(cep, out var c) ? c : null,
                };

                await _bancoLocal.SalvarClienteAsync(cliente);
                idCli = cliente.IdCliente;
            }

            var ordens = Aparelhos.Select(view => view.CriarOs(idCli, emissao, externo)).ToList();

            int numeroOs = await _bancoLocal.SalvarOSAsync(ordens);

            await DisplayAlertAsync("Sucesso", $"Cliente salvo com a OS {numeroOs}!", "OK");
            btnCadastrar.IsEnabled = true;

            try
            {
                var caminho = await _relatorioService.GerarNroOsAsync(ordens);
                await Launcher.Default.OpenAsync(
                    new OpenFileRequest($"OS {numeroOs}", new ReadOnlyFile(caminho)));
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Erro", $"Não foi possível gerar a OS: {ex.Message}", "OK");
            }

            await DisplayAlertAsync("Sucesso", "Cadastro concluído!", "OK");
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
        LimparCamposCliente();
        _clienteSelecionado = null;
        listaAparelhos.Clear();
        AdicionarAparelho();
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
        GridCampos.RowDefinitions = CriarLinhas(compacto ? 10 : 6);
        GridCampos.RowSpacing = compacto ? 18 : 35;
        Formulario.Padding = new Thickness(compacto ? 15 : 50);
        lblTitulo.FontSize = compacto ? 24 : 30;
        lblTitulo.Margin = new Thickness(0, compacto ? 15 : 30, 0, 0);

        if (compacto)
        {
            Posicionar(cOs, new(0, 0, 6));
            Posicionar(cExterno, new(0, 6, 6));
            Posicionar(cClienteExistente, new(1, 0, 6));
            Posicionar(cNovoCliente, new(1, 6, 6));
            Posicionar(cNome, new(2, 0, 12));
            Posicionar(cTelefone, new(3, 0, 6));
            Posicionar(cEmissao, new(3, 6, 6));
            Posicionar(cCep, new(4, 0, 5));
            Posicionar(cCidade, new(4, 5, 7));
            Posicionar(cEndereco, new(5, 0, 12));
            Posicionar(cBairro, new(6, 0, 12));
            Posicionar(cAddAp, new(7, 0, 6));
            Posicionar(cRemAp, new(7, 6, 6));
            Posicionar(listaAparelhos, new(8, 0, 12));
            Posicionar(cBotoes, new(9, 0, 12));
        }
        else
        {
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
            Posicionar(cRemAp, new(3, 6, 6));
            Posicionar(listaAparelhos, new(4, 0, 12));
            Posicionar(cBotoes, new(5, 0, 12));
        }

        lCliExistente.Text = compacto ? "Cliente exis." : "Cliente existente";
        lblAddAp.Text = compacto ? "+ Aparelho" : "Adicionar Aparelho";
        lblRemAp.Text = compacto ? "- Aparelho" : "Remover Aparelho";
        cBotoes.HorizontalOptions = compacto ? LayoutOptions.Start : LayoutOptions.End;

        bEmissao.WidthRequest = compacto ? 130 : 150;
        bEmissao.HorizontalOptions = LayoutOptions.Start;
        eEmissao.Margin = new Thickness(compacto ? 0 : 50, 0, 0, 0);
        eEmissao.WidthRequest = compacto ? 100 : 145;
        grIconeData.WidthRequest = compacto ? 25 : 40;
        lblIconeData.HorizontalOptions = compacto ? LayoutOptions.Start : LayoutOptions.Center;
        lblIconeData.VerticalOptions = LayoutOptions.Center;

        foreach (var view in Aparelhos)
            view.AplicarLayout(compacto);
    }
    #endregion

    #region Metodos Auxiliares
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
                   .Concat(_marcas.Select(m => m.Nome))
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

    private void AdicionarAparelho()
    {
        var view = new AparelhoView(_aparelhos, _marcas);
        view.FotoSolicitada += (s, e) =>
        {
            _aparelhoFoto = view;
            OnCapturarFotoClicked(s, e);
        };
        view.AplicarLayout(_compacto ?? false);
        listaAparelhos.Add(view);
        btnRemAp.IsEnabled = listaAparelhos.Count > 1;
    }

    private void OnAdicionarAparelho(object? sender, EventArgs e) => AdicionarAparelho();

    private async void OnRemoverAparelho(object? sender, EventArgs e)
    {
        if (listaAparelhos.Count <= 1 ||
            !await DisplayAlertAsync("Remover", "Remover o último aparelho?", "Sim", "Não"))
            return;

        listaAparelhos.RemoveAt(listaAparelhos.Count - 1);
        btnRemAp.IsEnabled = listaAparelhos.Count > 1;
    }

    private void PreencherCampos(string texto, List<string> linhas, IEnumerable<TermoEtiqueta> termos)
    {
        if (_aparelhoFoto is null)
            return;

        var normalizado = Normalizar(texto);
        var marca = _marcas.FirstOrDefault(m => !string.IsNullOrWhiteSpace(m.Nome) &&
            ContemPalavra(normalizado, Normalizar(m.Nome).Split(' ')[0]));

        if (marca is not null)
            _aparelhoFoto.CampoMarca.SelectedItem = marca;

        var codigo = _aparelhoFoto.CampoCodigo;
        var serie = _aparelhoFoto.CampoSerie;
        codigo.Text = BuscarPorTermos(linhas, termos, TipoTermo.Codigo) ?? codigo.Text;
        serie.Text = BuscarPorTermos(linhas, termos, TipoTermo.Serie) ?? serie.Text;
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