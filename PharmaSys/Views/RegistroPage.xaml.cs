using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage() => InitializeComponent();

    void OnSiguiente(object? sender, EventArgs e)
    {
        LblError.Text = "";
        var correo = TxtCorreo.Text?.Trim().ToLowerInvariant() ?? "";
        var clave = TxtClave.Text ?? "";

        if (Paso1.IsVisible)
        {
            if (!System.Net.Mail.MailAddress.TryCreate(correo, out _))
                LblError.Text = "Escribe un correo válido.";
            else if (Session.ExisteCorreo(correo))
                LblError.Text = "Ese correo ya tiene una cuenta.";
            else if (clave.Length < 6)
                LblError.Text = "La contraseña necesita al menos 6 caracteres.";
            else if (clave != TxtClave2.Text)
                LblError.Text = "Las contraseñas no coinciden.";
            else
                MostrarPaso(2);
            return;
        }

        var nombre = TxtNombre.Text?.Trim() ?? "";
        var apellido = TxtApellido.Text?.Trim() ?? "";
        var usuario = TxtUsuario.Text?.Trim() ?? "";

        if (nombre.Length == 0 || apellido.Length == 0 || usuario.Length == 0)
            LblError.Text = "Completa los tres campos.";
        else if (Session.ExisteUsuario(usuario))
            LblError.Text = "Ese nombre de usuario ya está en uso.";
        else
        {
            Session.Registrar(correo, clave, nombre, apellido, usuario);
            if (Window is not null)
                Window.Page = new AppShell();
        }
    }

    void MostrarPaso(int paso)
    {
        Paso1.IsVisible = paso == 1;
        Paso2.IsVisible = paso == 2;
        LblPaso.Text = paso == 1 ? "Paso 1 de 2: tu acceso" : "Paso 2 de 2: tus datos";
        BtnSiguiente.Text = paso == 1 ? "Continuar" : "Crear cuenta";
        LblError.Text = "";
    }

    void OnVolver(object? sender, EventArgs e) => Regresar();

    // Botón "atrás" de Android
    protected override bool OnBackButtonPressed()
    {
        Regresar();
        return true;
    }

    void Regresar()
    {
        if (Paso2.IsVisible)
            MostrarPaso(1);
        else if (Window is not null)
            Window.Page = new LoginPage();
    }
}