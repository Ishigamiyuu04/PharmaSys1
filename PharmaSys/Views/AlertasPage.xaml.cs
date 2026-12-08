using PharmaSys.Models;

namespace PharmaSys.Views;

public partial class AlertasPage : ContentPage
{
    string filtro = "Todas";

    public AlertasPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Actualizar();
    }

    void OnTab(object? sender, TappedEventArgs e)
    {
        filtro = e.Parameter?.ToString() ?? "Todas";
        Actualizar();
    }

    void Actualizar()
    {
        var todas = Inventario.ObtenerAlertas();

        List<Alerta> lista = filtro switch
        {
            "Criticas" => todas.Where(a => a.Prioridad == "Crítica").ToList(),
            "Stock" => todas.Where(a => a.Titulo.Contains("Stock")).ToList(),
            _ => todas
        };
        ListaAlertas.ItemsSource = lista;

        LblTodas.Text = $"Todas {todas.Count}";
        LblCriticas.Text = "Críticas";
        LblStock.Text = "Stock";

        Pintar(BorTodas, LblTodas, filtro == "Todas");
        Pintar(BorCriticas, LblCriticas, filtro == "Criticas");
        Pintar(BorStock, LblStock, filtro == "Stock");
    }

    static void Pintar(Border borde, Label texto, bool activo)
    {
        borde.BackgroundColor = activo ? Colors.White : Colors.Transparent;
        texto.TextColor = Color.FromArgb(activo ? "#14243B" : "#6B7A90");
        texto.FontAttributes = activo ? FontAttributes.Bold : FontAttributes.None;
    }
}
