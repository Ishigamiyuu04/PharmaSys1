using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class MedicinasPage : ContentPage
{
    public MedicinasPage() => InitializeComponent();

    // Se vuelve a cargar cada vez que entras (por si cambió el stock)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Filtrar();
    }

    void OnBuscar(object? sender, TextChangedEventArgs e) => Filtrar();

    void Filtrar()
    {
        string texto = TxtBuscar.Text?.Trim().ToLower() ?? "";

        var lista = Inventario.Medicamentos
            .Where(m => m.Nombre.ToLower().Contains(texto) || m.Codigo.Contains(texto))
            .OrderBy(m => m.Nombre)
            .ToList();

        ListaMedicinas.ItemsSource = lista;
        LblConteo.Text = $"{lista.Count} medicamentos";
    }

    async void OnMedicinaTap(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not Medicamento m) return;

        await DisplayAlert(m.Nombre,
            $"{m.Presentacion}\nCódigo: {m.Codigo}\nLote: {m.Lote}\nCaduca: {m.Caducidad:dd/MM/yyyy}\nStock: {m.Unidades} (mínimo {m.Minimo})",
            "OK");
    }
}
