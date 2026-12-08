namespace PharmaSys;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Páginas que no son pestañas: se abren por ruta.
        Routing.RegisterRoute("EscanearPage", typeof(Views.EscanearPage));
        Routing.RegisterRoute("AlertasPage", typeof(Views.AlertasPage));
    }
}
