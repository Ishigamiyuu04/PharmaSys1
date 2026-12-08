using PharmaSys.Models;
using ZXing.Net.Maui;

namespace PharmaSys.Views;

public partial class EscanearPage : ContentPage
{
    Medicamento? actual;      // medicamento que se acaba de escanear
    bool procesando = false;  // evita leer el mismo código muchas veces seguidas

    public EscanearPage()
    {
        InitializeComponent();

        Lector.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormats.OneDimensional | BarcodeFormats.TwoDimensional,
            AutoRotate = true,
            Multiple = false
        };
    }

    // Al abrir la página pedimos permiso de cámara y encendemos el lector
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var permiso = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (permiso != PermissionStatus.Granted)
            permiso = await Permissions.RequestAsync<Permissions.Camera>();

        if (permiso == PermissionStatus.Granted)
        {
            await Reiniciar();
        }
        else
        {
            LblEstado.Text = "Sin permiso de cámara. Usa el código manual.";
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Lector.IsDetecting = false;
        Lector.IsTorchOn = false;
    }

    // Este evento llega desde un hilo de fondo, por eso usamos MainThread
    void OnCodigoDetectado(object? sender, BarcodeDetectionEventArgs e)
    {
        var codigo = e.Results?.FirstOrDefault()?.Value;
        if (string.IsNullOrWhiteSpace(codigo) || procesando)
            return;

        procesando = true;
        MainThread.BeginInvokeOnMainThread(async () => await ProcesarCodigo(codigo));
    }

    async Task ProcesarCodigo(string codigo)
    {
        Lector.IsDetecting = false;

        var med = Inventario.BuscarPorCodigo(codigo);

        // Si el código no existe, damos la opción de darlo de alta
        if (med == null)
        {
            string? nombre = await DisplayPromptAsync("Código nuevo",
                $"El código {codigo} no está registrado.\nEscribe el nombre del medicamento para agregarlo:",
                "Agregar", "Cancelar");

            if (string.IsNullOrWhiteSpace(nombre))
            {
                await Reiniciar();
                return;
            }
            med = Inventario.Agregar(codigo, nombre.Trim());
        }

        actual = med;
        LblEstado.Text = "Código detectado ✓";
        LblNombre.Text = med.Nombre;
        LblDetalle.Text = $"{med.Presentacion} · Lote {med.Lote}\nStock actual: {med.Unidades} unidades";
        EntCantidad.Text = "1";
        PanelResultado.IsVisible = true;
        PanelManual.IsVisible = false;
    }

    // Deja la pantalla lista para escanear otro código
    async Task Reiniciar()
    {
        actual = null;
        PanelResultado.IsVisible = false;
        PanelManual.IsVisible = true;
        EntCodigo.Text = "";
        LblEstado.Text = "Coloca el código dentro del marco";

        await Task.Delay(500); // pequeña pausa para no releer el mismo código
        procesando = false;
        Lector.IsDetecting = true;
    }

    async void OnEntrada(object? sender, EventArgs e) => await Mover(1);
    async void OnSalida(object? sender, EventArgs e) => await Mover(-1);

    async Task Mover(int signo)
    {
        if (actual == null) return;

        if (!int.TryParse(EntCantidad.Text, out int cantidad) || cantidad <= 0)
        {
            await DisplayAlert("Cantidad inválida", "Escribe un número mayor a 0.", "OK");
            return;
        }

        if (signo < 0 && cantidad > actual.Unidades)
        {
            await DisplayAlert("Stock insuficiente", $"Solo hay {actual.Unidades} unidades de {actual.Nombre}.", "OK");
            return;
        }

        Inventario.Registrar(actual, cantidad * signo);

        string tipo = signo > 0 ? "Entrada" : "Salida";
        await DisplayAlert($"{tipo} registrada",
            $"{actual.Nombre}\n{(signo > 0 ? "+" : "-")}{cantidad} unidades\nStock actual: {actual.Unidades}", "OK");

        await Reiniciar();
    }

    async void OnEscanearOtro(object? sender, EventArgs e) => await Reiniciar();

    async void OnBuscarManual(object? sender, EventArgs e)
    {
        string codigo = EntCodigo.Text?.Trim() ?? "";
        if (codigo == "" || procesando) return;

        procesando = true;
        await ProcesarCodigo(codigo);
    }

    void OnLinterna(object? sender, TappedEventArgs e)
    {
        Lector.IsTorchOn = !Lector.IsTorchOn;
        LblLinterna.Text = Lector.IsTorchOn ? "💡" : "🔦";
    }

    async void OnCerrar(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
