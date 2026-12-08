namespace PharmaSys.Controls;

public partial class NavBarView : ContentView
{
    // Uso: <controls:NavBarView Active="Inicio" />  (Inicio, Medicinas, Movimientos, Perfil)
    public static readonly BindableProperty ActiveProperty = BindableProperty.Create(
        nameof(Active), typeof(string), typeof(NavBarView), string.Empty,
        propertyChanged: (b, _, _) => ((NavBarView)b).Pintar());

    public string Active
    {
        get => (string)GetValue(ActiveProperty);
        set => SetValue(ActiveProperty, value);
    }

    public NavBarView()
    {
        InitializeComponent();
        Pintar();
    }

    void Pintar()
    {
        var verde = Color.FromArgb("#16A36A");
        var gris = Color.FromArgb("#8A97A8");

        var items = new (Label Ico, Label Txt, string Nombre)[]
        {
            (IcoInicio, TxtInicio, "Inicio"),
            (IcoMedicinas, TxtMedicinas, "Medicinas"),
            (IcoMov, TxtMov, "Movimientos"),
            (IcoPerfil, TxtPerfil, "Perfil"),
        };

        foreach (var (ico, txt, nombre) in items)
        {
            bool activo = Active == nombre;
            ico.TextColor = txt.TextColor = activo ? verde : gris;
            txt.FontAttributes = activo ? FontAttributes.Bold : FontAttributes.None;
        }
    }

    async void OnTap(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is string ruta)
            await Shell.Current.GoToAsync(ruta);
    }
}
