// ============================================================
//  Cliente.cs — Modelo de datos del Cliente
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Esta clase representa a un cliente del gimnasio.
// Tiene 16 propiedades que cubren datos personales, físicos y del sistema.
// Se serializa/deserializa automáticamente a JSON con System.Text.Json.
// ============================================================

namespace GymManagerPro.Clases;

public class Cliente
{
    // --- Identificador único (autoincremental, lo asigna el repositorio) ---
    public int IdCliente { get; set; }

    // --- Datos personales ---
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }

    // --- Datos físicos ---
    public int Edad { get; set; }
    public string Sexo { get; set; } = string.Empty;   // "Masculino" / "Femenino" / "Otro"
    public double Peso { get; set; }                    // en kg
    public double Estatura { get; set; }                // en cm

    // --- Datos del sistema ---
    public DateTime FechaIngreso { get; set; } = DateTime.Today;
    public string Estado { get; set; } = "Activo";      // "Activo" / "Inactivo"
    public string FotoRuta { get; set; } = string.Empty; // Ruta local a la imagen

    // --- Observaciones adicionales ---
    public string Observaciones { get; set; } = string.Empty;

    // --- Propiedad calculada (no se guarda en JSON, útil para mostrar en grillas) ---
    // [System.Text.Json.Serialization.JsonIgnore]   ← descomenta si no quieres guardarla
    public string NombreCompleto => $"{Nombre} {Apellido}";
}
