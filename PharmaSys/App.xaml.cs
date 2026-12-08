namespace PharmaSys
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Page inicio = Models.Session.Activa
                ? new AppShell()
                : new Views.LoginPage();

            return new Window(inicio);
        }
    }
}