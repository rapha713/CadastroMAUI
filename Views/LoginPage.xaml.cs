using CadastroClientes.Data;
using CadastroClientes.Services;
using CadastroClientes.Views;
using Microsoft.Maui.ApplicationModel;

namespace CadastroClientes.Views;

public partial class LoginPage : ContentPage
{
    private bool _mostrarSenha;
    private readonly BancoLocal _bancoLocal = new();
    private bool _confirmandoSaida;
    private bool? _compacto;
    private const double LarguraMinimaDesktop = 700;

    public LoginPage(BancoLocal bancoLocal)
    {
        InitializeComponent();
        _bancoLocal = bancoLocal;
    }

    #region Exibição
    protected override void OnAppearing()
    {
        base.OnAppearing();

        bool lembrar = Preferences.Get("lembrar_login", false);
        LembrarEmailCheckBox.IsChecked = lembrar;

        if (lembrar)
            UserEntry.Text = Preferences.Get("ultimo_login", string.Empty);
    }

    protected override bool OnBackButtonPressed()
    {
        if (!_confirmandoSaida)
            _ = ConfirmarFecharAppAsync();

        return true;
    }

    private async Task ConfirmarFecharAppAsync()
    {
        _confirmandoSaida = true;
        try
        {
            bool ok = await DisplayAlertAsync("Sair", "Deseja realmente fechar o programa?", "Sim", "Não");
            if (ok)
#if ANDROID
                Platform.CurrentActivity?.FinishAffinity();
#else
Application.Current?.Quit();
#endif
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
        AplicarLayout(compacto, width, height);
    }

    private void AplicarLayout(bool compacto, double width, double height)
    {
        if (compacto)
        {
            CartaoLogin.HorizontalOptions = LayoutOptions.Fill;
            CartaoLogin.MaximumWidthRequest = double.PositiveInfinity;
            CartaoLogin.Margin = new Thickness(10);
            CartaoLogin.Padding = new Thickness(16);

            HeaderGrid.Padding = new Thickness(0, 10);
            LogoBorder.WidthRequest = -1;
            LogoBorder.MaximumWidthRequest = 300;
            LogoBorder.HeightRequest = 130;
            lblBemVindo.FontSize = 20;

            LoginGrid.Padding = new Thickness(0, 10);
            LoginGrid.MaximumWidthRequest = double.PositiveInfinity;
            CampoUsuario.WidthRequest = -1;
            CampoSenha.WidthRequest = -1;

            ButtonGrid.Padding = new Thickness(0, 10, 0, 10);
            ButtonGrid.MaximumWidthRequest = double.PositiveInfinity;
        }
        else
        {
            CartaoLogin.HorizontalOptions = LayoutOptions.Center;
            CartaoLogin.MaximumWidthRequest = 1000;
            CartaoLogin.Margin = new Thickness(5);
            CartaoLogin.Padding = new Thickness(20);

            HeaderGrid.Padding = new Thickness(120, 10);
            LogoBorder.WidthRequest = 400;
            LogoBorder.MaximumWidthRequest = double.PositiveInfinity;
            LogoBorder.HeightRequest = 200;
            lblBemVindo.FontSize = 24;

            LoginGrid.Padding = new Thickness(20, 10);
            LoginGrid.MaximumWidthRequest = 400;
            CampoUsuario.WidthRequest = 650;
            CampoSenha.WidthRequest = 650;

            ButtonGrid.Padding = new Thickness(20, 10, 20, 20);
            ButtonGrid.MaximumWidthRequest = 400;
        }
    }
    #endregion

    #region Acesso
    private void OnUserCompleted(object sender, EventArgs e)
    {
        SenhaEntry.Focus();
    }

    private void OnMostrarSenhaClicked(object sender, EventArgs e)
    {
        _mostrarSenha = !_mostrarSenha;

        SenhaEntry.IsPassword = !_mostrarSenha;

        ((Button)sender).Text = _mostrarSenha ? "Ocultar" : "Mostrar";
    }

    private async void OnEntrarClicked(object sender, EventArgs e)
    {
        string login = UserEntry.Text?.Trim() ?? string.Empty;
        string senha = SenhaEntry.Text ?? string.Empty;
        FecharTeclado();

        MensagemLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(login))
        {
            MostrarMensagem("Informe seu usuário.");
            UserEntry.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(senha))
        {
            MostrarMensagem("Informe sua senha.");
            SenhaEntry.Focus();
            return;
        }

        if (LembrarEmailCheckBox.IsChecked)
        {
            Preferences.Set("lembrar_login", true);
            Preferences.Set("ultimo_login", login);
        }
        else
        {
            Preferences.Remove("lembrar_login");
            Preferences.Remove("ultimo_login");
        }

        var usuario = await _bancoLocal.ObterUsuarioPorLoginAsync(login.ToLower());
        if (usuario is null || usuario.Status != 1 || !BCrypt.Net.BCrypt.Verify(SenhaEntry.Text, usuario.Senha))
        {
            await DisplayAlertAsync("Atenção", "Login ou senha inválidos.", "OK");
            return;
        }
        var funcionario = await _bancoLocal.ObterFuncionarioPorIdAsync(usuario.IdFuncionario);

        Sessao.Iniciar(usuario, funcionario);

        if (Sessao.EhAdministrador)
        {
            await Shell.Current.GoToAsync(nameof(ClientesPage));
            return;
        }
        else if (Sessao.EhTecnico)
        {
            await Shell.Current.GoToAsync(nameof(OrdemServicoPage));
            return;
        }
        else if (Sessao.EhExterno)
        {
            await Shell.Current.GoToAsync(nameof(ClientesPage));
            return;
        }
        else if (Sessao.EhAtendente)
        {
            await Shell.Current.GoToAsync(nameof(ClientesPage));
            return;
        }
    }

    private void FecharTeclado()
    {
        SenhaEntry.Unfocus();
        UserEntry.Unfocus();

#if ANDROID || IOS
        _ = SenhaEntry.HideSoftInputAsync(CancellationToken.None);
        _ = UserEntry.HideSoftInputAsync(CancellationToken.None);
#endif
    }

    private void MostrarMensagem(string mensagem)
    {
        MensagemLabel.Text = mensagem;
        MensagemLabel.IsVisible = true;
    }
    #endregion
}