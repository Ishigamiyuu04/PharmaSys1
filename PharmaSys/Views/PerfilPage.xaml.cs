using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Session.Actual is not { } c)
            return;

        LblIniciales.Text = $"{c.Nombre[0]}{c.Apellido[0]}".ToUpper();
        LblNombre.Text = $"{c.Nombre} {c.Apellido}";
        LblUsuario.Text = $"@{c.Usuario}";
    }

    async void OnCerrarSesion(object? sender, TappedEventArgs e)
    {
        bool salir = await DisplayAlertAsync("Cerrar sesión", "¿Quieres salir de tu cuenta?", "Cerrar sesión", "Cancelar");
        if (!salir || Window is null)
            return;

        Session.Cerrar();
        Window.Page = new LoginPage();
    }
}
