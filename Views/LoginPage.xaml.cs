using CadastroClientes.Data;
using CadastroClientes.Services;
using CadastroClientes.Views;

namespace CadastroClientes.Views;

public partial class LoginPage : ContentPage
{
    private const double LarguraMaximaCard = 420;
    private const double PaddingPagina = 24;
    private bool _mostrarSenha;
    private readonly BancoLocal _bancoLocal = new();
    public LoginPage(BancoLocal bancoLocal)
    {
        InitializeComponent();
        _bancoLocal = bancoLocal;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        bool lembrar = Preferences.Get("lembrar_login", false);
        LembrarEmailCheckBox.IsChecked = lembrar;

        if (lembrar)
            UserEntry.Text = Preferences.Get("ultimo_login", string.Empty);
    }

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

        var usuario = await _bancoLocal.ObterUsuarioPorLoginAsync(login);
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

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0)
            return;

        double disponivel = width - (PaddingPagina * 2);

        CardLogin.WidthRequest = Math.Min(LarguraMaximaCard, disponivel);
        CardLogin.Padding = disponivel < 360 ? new Thickness(20) : new Thickness(30);
    }
}