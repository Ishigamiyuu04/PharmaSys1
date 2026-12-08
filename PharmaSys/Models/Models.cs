using Microsoft.Maui.Graphics;

namespace PharmaSys.Models;

public class Medicamento
{
    public string Codigo { get; set; } = "";
    public string Iniciales { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Presentacion { get; set; } = "";
    public int Unidades { get; set; }
    public int Minimo { get; set; } = 100;
    public string Lote { get; set; } = "";
    public DateTime Caducidad { get; set; }
    public Color ColorIcono { get; set; } = Color.FromArgb("#E6F5EE");

    public string UnidadesTexto => $"{Unidades} unidades";
    public Color ColorStock => Unidades < Minimo ? Color.FromArgb("#F2A33A") : Color.FromArgb("#16A36A");

}

public record Alerta(string Prioridad, string Titulo, string Detalle, string Tiempo,
                     string Icono, Color ColorIcono, Color ColorFondo);

public record Movimiento(string Nombre, string Detalle, int Cantidad)
{
    public bool EsEntrada => Cantidad > 0;
    public string CantidadTexto => EsEntrada ? $"+{Cantidad}" : Cantidad.ToString();
    public string Flecha => EsEntrada ? "↗" : "↙";
    public Color ColorCantidad => EsEntrada ? Color.FromArgb("#16A36A") : Color.FromArgb("#E5484D");
    public Color ColorFondo => EsEntrada ? Color.FromArgb("#E6F5EE") : Color.FromArgb("#FDECEC");
}

public record OpcionPerfil(string Icono, string Titulo, string Subtitulo);

// Aquí vive todo el inventario (en memoria). Para que los datos sobrevivan
// al cerrar la app, el siguiente paso es guardarlos en SQLite.
public static class Inventario
{
    static readonly Color Rojo = Color.FromArgb("#E5484D"), RojoS = Color.FromArgb("#FDECEC");
    static readonly Color Naranja = Color.FromArgb("#E8833A"), NaranjaS = Color.FromArgb("#FFEEDD");
    static readonly Color Ambar = Color.FromArgb("#F2A33A"), AmbarS = Color.FromArgb("#FFF3D6");

    // Los códigos son los de la hoja "hoja_codigos_prueba.png".
    public static List<Medicamento> Medicamentos { get; } = new()
    {
        new() { Codigo = "7501000000012", Iniciales = "PA", Nombre = "Paracetamol 500 mg", Presentacion = "Caja x 20 tabletas",  Unidades = 1240, Lote = "LOT-1042-A", Caducidad = DateTime.Today.AddDays(400), ColorIcono = Color.FromArgb("#E6F5EE") },
        new() { Codigo = "7501000000029", Iniciales = "AM", Nombre = "Amoxicilina 500 mg", Presentacion = "Caja x 12 cápsulas",  Unidades = 86,   Lote = "LOT-3301-B", Caducidad = DateTime.Today.AddDays(210), ColorIcono = Color.FromArgb("#FFF3D6") },
        new() { Codigo = "7501000000036", Iniciales = "IB", Nombre = "Ibuprofeno 400 mg",  Presentacion = "Caja x 30 tabletas",  Unidades = 652,  Lote = "LOT-5510-C", Caducidad = DateTime.Today.AddDays(520), ColorIcono = Color.FromArgb("#E7F0FF") },
        new() { Codigo = "7501000000043", Iniciales = "LO", Nombre = "Loratadina 10 mg",   Presentacion = "Caja x 10 tabletas",  Unidades = 38,   Lote = "LOT-2214-C", Caducidad = DateTime.Today.AddDays(-5),  ColorIcono = Color.FromArgb("#FDECEC") },
        new() { Codigo = "7501000000050", Iniciales = "OM", Nombre = "Omeprazol 20 mg",    Presentacion = "Caja x 14 cápsulas",  Unidades = 410,  Lote = "LOT-7782-D", Caducidad = DateTime.Today.AddDays(67),  ColorIcono = Color.FromArgb("#EEEAFE") },
        new() { Codigo = "7501000000067", Iniciales = "ME", Nombre = "Metformina 850 mg",  Presentacion = "Caja x 30 tabletas",  Unidades = 205,  Lote = "LOT-9120-E", Caducidad = DateTime.Today.AddDays(300), ColorIcono = Color.FromArgb("#E3F6F6") },
    };

    // El más nuevo va primero.
    public static List<Movimiento> Movimientos { get; } = new()
    {
        new("Paracetamol 500 mg", "Hoy, 09:42 · Laura Méndez", 250),
        new("Amoxicilina 500 mg", "Hoy, 08:16 · Carlos Ruiz", -24),
        new("Ibuprofeno 400 mg", "Ayer, 17:38 · Laura Méndez", -30),
        new("Metformina 850 mg", "Ayer, 15:04 · Ana Torres", 120),
        new("Loratadina 10 mg", "Ayer, 11:22 · Carlos Ruiz", -2),
    };

    public static Medicamento? BuscarPorCodigo(string codigo)
        => Medicamentos.FirstOrDefault(m => m.Codigo == codigo.Trim());

    public static Medicamento Agregar(string codigo, string nombre)
    {
        string iniciales = nombre.Length >= 2 ? nombre.Substring(0, 2).ToUpper() : nombre.ToUpper();
        var med = new Medicamento
        {
            Codigo = codigo.Trim(),
            Nombre = nombre,
            Iniciales = iniciales,
            Presentacion = "Sin especificar",
            Unidades = 0,
            Lote = "S/N",
            Caducidad = DateTime.Today.AddYears(1)
        };
        Medicamentos.Add(med);
        return med;
    }

    // cantidad positiva = entrada, negativa = salida
    public static void Registrar(Medicamento med, int cantidad)
    {
        med.Unidades += cantidad;
        Movimientos.Insert(0, new Movimiento(med.Nombre, $"Hoy, {DateTime.Now:HH:mm} · Laura Méndez", cantidad));
    }

    public static int TotalUnidades => Medicamentos.Sum(m => m.Unidades);
    public static int StockBajo => Medicamentos.Count(m => m.Unidades < m.Minimo);
    public static int PorCaducar => Medicamentos.Count(m => m.Caducidad <= DateTime.Today.AddDays(90));

    public static List<Alerta> ObtenerAlertas()
    {
        var lista = new List<Alerta>();
        foreach (var m in Medicamentos)
        {
            int dias = (m.Caducidad.Date - DateTime.Today).Days;
            if (dias < 0)
                lista.Add(new("Crítica", "Medicamento vencido", $"{m.Nombre} · Lote {m.Lote}", "Hoy", "⚠", Rojo, RojoS));
            else if (dias <= 90)
                lista.Add(new("Media", "Caducidad próxima", $"{m.Nombre} · Vence en {dias} días", "Hoy", "⚠", Ambar, AmbarS));

            if (m.Unidades < m.Minimo)
                lista.Add(new("Alta", "Stock por debajo del mínimo", $"{m.Nombre} · {m.Unidades} unidades", "Hoy", "⚠", Naranja, NaranjaS));
        }
        string[] orden = { "Crítica", "Alta", "Media" };
        return lista.OrderBy(a => Array.IndexOf(orden, a.Prioridad)).ToList();
    }
}

public static class SampleData
{
    public static List<OpcionPerfil> OpcionesPerfil { get; } = new()
    {
        new("👤", "Información personal", "Datos y contacto"),
        new("🔔", "Notificaciones", "Alertas y preferencias"),
        new("🛡", "Seguridad", "Contraseña y acceso"),
        new("⚙", "Configuración", "Apariencia y sistema"),
    };
}
