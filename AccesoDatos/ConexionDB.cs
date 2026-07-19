// ============================================================
//  ConexionDB.cs — Clase central de conexión a SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Centraliza la cadena de conexión y provee SqlConnection.
// Cambiar aquí afecta TODA la aplicación.
// ============================================================

using Microsoft.Data.SqlClient;

namespace GymManagerPro.AccesoDatos;

public static class ConexionDB
{
    // ──────────────────────────────────────────────────────────
    //  CADENA DE CONEXIÓN
    //  Ajusta "Server" si tu instancia SQL Server tiene otro nombre.
    //  Ejemplos comunes:
    //    localhost\SQLEXPRESS
    //    .\SQLEXPRESS
    //    (local)
    //    NOMBREPC\SQLEXPRESS
    // ──────────────────────────────────────────────────────────
    private static string _cadenaConexion =
        "Server=DESKTOP-VDQVBMC\\SQLEXPRESS;" +
        "Database=GymManagerPro;" +
        "User Id=sa;" +
        "Password=123456;" +
        "TrustServerCertificate=True;";

    /// <summary>
    /// Permite cambiar la cadena de conexión en tiempo de ejecución
    /// (útil desde FormConfiguracion).
    /// </summary>
    public static void SetCadenaConexion(string cadena)
    {
        _cadenaConexion = cadena;
    }

    /// <summary>
    /// Devuelve la cadena de conexión actual.
    /// </summary>
    public static string ObtenerCadena() => _cadenaConexion;

    /// <summary>
    /// Crea y devuelve una nueva SqlConnection ya abierta.
    /// El llamador es responsable de cerrarla (usando using).
    /// </summary>
    public static SqlConnection ObtenerConexion()
    {
        var conexion = new SqlConnection(_cadenaConexion);
        conexion.Open();
        return conexion;
    }

    /// <summary>
    /// Prueba si la conexión a SQL Server funciona.
    /// Devuelve true si éxito, false + mensaje de error si falla.
    /// </summary>
    public static bool ProbarConexion(out string mensajeError)
    {
        mensajeError = string.Empty;
        try
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            conexion.Open();
            return true;
        }
        catch (Exception ex)
        {
            mensajeError = ex.Message;
            return false;
        }
    }
}
