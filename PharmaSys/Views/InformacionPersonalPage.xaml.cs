using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class InformacionPersonalPage : ContentPage
{
    public InformacionPersonalPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Session.Actual is not { } c)
            return;

        // Datos del registro (solo lectura)
        LblNombre.Text = c.Nombre;
        LblApellido.Text = c.Apellido;
        LblCorreo.Text = c.Correo;           // ajusta al nombre real de tu propiedad

        // Datos editables
        EntTelefono.Text = c.Telefono;
        EntTelefonoConfianza.Text = c.TelefonoConfianza;
        EdDireccion.Text = c.Direccion;
        EntPuesto.Text = c.Puesto;
    }

    async void OnVolver(object? sender, TappedEventArgs e) => await Navigation.PopAsync();

    async void OnGuardar(object? sender, EventArgs e)
    {
        if (!Session.Activa)
            return;

        var tel = EntTelefono.Text?.Trim() ?? "";
        var telConfianza = EntTelefonoConfianza.Text?.Trim() ?? "";

        // Teléfono personal: obligatorio y de 10 dígitos
        if (!EsTelefonoValido(tel))
        {
            await DisplayAlertAsync("Teléfono inválido", "Ingresa un teléfono personal de 10 dígitos.", "Aceptar");
            EntTelefono.Focus();
            return;
        }

        // Teléfono de confianza: opcional, pero si se llena debe ser válido y distinto al personal
        if (telConfianza.Length > 0)
        {
            if (!EsTelefonoValido(telConfianza))
            {
                await DisplayAlertAsync("Teléfono inválido", "El teléfono de confianza debe tener 10 dígitos.", "Aceptar");
                EntTelefonoConfianza.Focus();
                return;
            }

            if (SoloDigitos(telConfianza) == SoloDigitos(tel))
            {
                await DisplayAlertAsync("Teléfono repetido", "El teléfono de confianza debe ser diferente al tuyo.", "Aceptar");
                EntTelefonoConfianza.Focus();
                return;
            }
        }

        Session.ActualizarPerfil(
            tel,
            telConfianza,
            EdDireccion.Text?.Trim() ?? "",
            EntPuesto.Text?.Trim() ?? "");

        await DisplayAlertAsync("Listo", "Tu información se guardó correctamente.", "Aceptar");
        await Navigation.PopAsync();
    }

    static string SoloDigitos(string s) => new(s.Where(char.IsDigit).ToArray());

    static bool EsTelefonoValido(string s) => SoloDigitos(s).Length == 10;
}