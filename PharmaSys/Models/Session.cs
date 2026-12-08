using System.Security.Cryptography;
using System.Text.Json;

namespace PharmaSys.Models;

public record Cuenta(string Correo, string Nombre, string Apellido, string Usuario, string Salt, string Hash,
                     string Telefono = "", string TelefonoConfianza = "", string Direccion = "", string Puesto = "");

// Cuentas guardadas solo en este teléfono (sin servidor).
public static class Session
{
    const string ClaveSesion = "usuario_correo";
    const string ClaveCuentas = "cuentas";

    public static Cuenta? Actual => Buscar(Preferences.Default.Get(ClaveSesion, ""));
    public static bool Activa => Actual is not null;

    public static bool ExisteCorreo(string correo) => Buscar(correo) is not null;

    public static bool ExisteUsuario(string usuario) =>
        Cargar().Any(c => c.Usuario.Equals(usuario, StringComparison.OrdinalIgnoreCase));

    public static bool Iniciar(string correo, string password)
    {
        var cuenta = Buscar(correo);
        if (cuenta is null || Cifrar(password, cuenta.Salt) != cuenta.Hash)
            return false;

        Preferences.Default.Set(ClaveSesion, cuenta.Correo);
        return true;
    }

    public static void Registrar(string correo, string password, string nombre, string apellido, string usuario)
    {
        var cuentas = Cargar();
        cuentas.Add(Nueva(correo, password, nombre, apellido, usuario));
        Preferences.Default.Set(ClaveCuentas, JsonSerializer.Serialize(cuentas));
        Preferences.Default.Set(ClaveSesion, correo);
    }

    public static void Cerrar() => Preferences.Default.Remove(ClaveSesion);

    static Cuenta? Buscar(string correo) =>
        Cargar().FirstOrDefault(c => c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));

    static List<Cuenta> Cargar()
    {
        var json = Preferences.Default.Get(ClaveCuentas, "");
        if (json.Length > 0)
            return JsonSerializer.Deserialize<List<Cuenta>>(json) ?? new();

        // Cuenta de demostración
        return new() { Nueva("laura@pharmasys.com", "1234", "Laura", "Méndez", "laura") };
    }

    static Cuenta Nueva(string correo, string password, string nombre, string apellido, string usuario)
    {
        var salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        return new(correo, nombre, apellido, usuario, salt, Cifrar(password, salt));
    }
    public static void ActualizarPerfil(string telefono, string telefonoConfianza, string direccion, string puesto)
    {
        var correo = Preferences.Default.Get(ClaveSesion, "");
        var cuentas = Cargar();

        int i = cuentas.FindIndex(c => c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));
        if (i < 0)
            return;

        cuentas[i] = cuentas[i] with
        {
            Telefono = telefono,
            TelefonoConfianza = telefonoConfianza,
            Direccion = direccion,
            Puesto = puesto
        };

        Preferences.Default.Set(ClaveCuentas, JsonSerializer.Serialize(cuentas));
    }
    static string Cifrar(string password, string salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(salt), 100_000, HashAlgorithmName.SHA256, 32));
}
