using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage() => InitializeComponent();

    // Cada vez que vuelves a Inicio se recalculan los números
    protected override void OnAppearing()
    {
        base.OnAppearing();

        int total = Inventario.Medicamentos.Count;
        int sanos = total - Inventario.StockBajo;

        LblTotal.Text = Inventario.TotalUnidades.ToString("N0");
        LblSubTotal.Text = $"{total} medicamentos registrados";
        LblSalud.Text = total == 0 ? "0%" : $"{sanos * 100 / total}%";
        LblStockBajo.Text = Inventario.StockBajo.ToString();
        LblPorCaducar.Text = Inventario.PorCaducar.ToString();
        LblMovs.Text = $"+{Inventario.Movimientos.Count}";

        BindableLayout.SetItemsSource(ListaAlertas, Inventario.ObtenerAlertas().Take(2).ToList());
        if (Session.Actual is { } c)
        {
            LblSaludo.Text = $"Hola, {c.Usuario}";
            LblIniciales.Text = $"{c.Nombre[0]}{c.Apellido[0]}".ToUpper();
        }
    }

    async void OnVerTodas(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("AlertasPage");
}
