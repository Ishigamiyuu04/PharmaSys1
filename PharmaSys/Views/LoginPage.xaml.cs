using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    void OnCorreoCompletado(object? sender, EventArgs e) => TxtClave.Focus();

    void OnVerClave(object? sender, EventArgs e)
    {
        TxtClave.IsPassword = !TxtClave.IsPassword;
        BtnVer.Text = TxtClave.IsPassword ? "Ver" : "Ocultar";
    }

    void OnCrearCuenta(object? sender, EventArgs e)
    {
        if (Window is not null)
            Window.Page = new RegistroPage();
    }

    void OnEntrar(object? sender, EventArgs e)
    {
        var correo = TxtCorreo.Text?.Trim() ?? "";
        var clave = TxtClave.Text ?? "";

        if (correo.Length == 0 || clave.Length == 0)
        {
            MostrarError("Escribe tu correo y tu contraseña.");
            return;
        }

        if (!Session.Iniciar(correo, clave))
        {
            MostrarError("Correo o contraseña incorrectos.");
            return;
        }

        if (Window is not null)
            Window.Page = new AppShell();
    }

    void MostrarError(string mensaje)
    {
        LblError.Text = mensaje;
        LblError.IsVisible = true;
    }
}