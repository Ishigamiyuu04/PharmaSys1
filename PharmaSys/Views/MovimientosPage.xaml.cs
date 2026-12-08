using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class MovimientosPage : ContentPage
{
    string filtro = "Todos";

    public MovimientosPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Actualizar();
    }

    void OnTab(object? sender, TappedEventArgs e)
    {
        filtro = e.Parameter?.ToString() ?? "Todos";
        Actualizar();
    }

    // El botón + abre el escáner para registrar un movimiento
    async void OnNuevo(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("EscanearPage");

    void Actualizar()
    {
        var todos = Inventario.Movimientos;
        int entradas = todos.Where(m => m.Cantidad > 0).Sum(m => m.Cantidad);
        int salidas = todos.Where(m => m.Cantidad < 0).Sum(m => m.Cantidad);
        int balance = entradas + salidas;

        LblBalance.Text = balance > 0 ? $"+{balance:N0}" : balance.ToString("N0");
        var color = balance >= 0 ? Color.FromArgb("#16A36A") : Color.FromArgb("#E5484D");
        LblBalance.TextColor = color;
        LblUnidades.TextColor = color;
        LblTotEntradas.Text = $"Entradas +{entradas:N0}";
        LblTotSalidas.Text = $"Salidas {salidas:N0}";

        List<Movimiento> lista = filtro switch
        {
            "Entradas" => todos.Where(m => m.Cantidad > 0).ToList(),
            "Salidas" => todos.Where(m => m.Cantidad < 0).ToList(),
            _ => todos.ToList()
        };
        BindableLayout.SetItemsSource(ListaMov, lista);

        Pintar(BorTodos, LblTodos, filtro == "Todos");
        Pintar(BorEntradas, LblEntradas, filtro == "Entradas");
        Pintar(BorSalidas, LblSalidas, filtro == "Salidas");
    }

    static void Pintar(Border borde, Label texto, bool activo)
    {
        borde.BackgroundColor = activo ? Colors.White : Colors.Transparent;
        texto.TextColor = Color.FromArgb(activo ? "#14243B" : "#6B7A90");
        texto.FontAttributes = activo ? FontAttributes.Bold : FontAttributes.None;
    }
}
