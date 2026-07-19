// ============================================================
//  ConfiguracionRepository.cs — Guarda/lee ajustes del sistema en SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Usa la tabla Configuracion (Clave / Valor) en lugar del JSON anterior.
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.LogicaNegocio;

namespace GymManagerPro.AccesoDatos;

public class ConfiguracionRepository
{
    // ──────────────────────────────────────────────────────────
    //  HELPER: lee un valor por clave, retorna "" si no existe
    // ──────────────────────────────────────────────────────────
    private static string Leer(string clave)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT Valor FROM Configuracion WHERE Clave=@Clave", con);
        cmd.Parameters.AddWithValue("@Clave", clave);
        var val = cmd.ExecuteScalar();
        return val?.ToString() ?? string.Empty;
    }

    // ──────────────────────────────────────────────────────────
    //  HELPER: guarda (INSERT o UPDATE) un valor por clave
    // ──────────────────────────────────────────────────────────
    private static void Guardar(string clave, string valor)
    {
        const string sql = @"
            IF EXISTS (SELECT 1 FROM Configuracion WHERE Clave=@Clave)
                UPDATE Configuracion SET Valor=@Valor WHERE Clave=@Clave
            ELSE
                INSERT INTO Configuracion (Clave, Valor) VALUES (@Clave, @Valor)";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Clave", clave);
        cmd.Parameters.AddWithValue("@Valor", valor);
        cmd.ExecuteNonQuery();
    }

    // ──────────────────────────────────────────────────────────
    //  API PÚBLICA
    // ──────────────────────────────────────────────────────────

    public ConfiguracionEmail ObtenerConfigEmail()
    {
        return new ConfiguracionEmail
        {
            Habilitado       = Leer("Email.Habilitado")      == "true",
            ServidorSmtp     = Leer("Email.ServidorSmtp"),
            Puerto           = int.TryParse(Leer("Email.Puerto"), out int p) ? p : 587,
            UsarSsl          = Leer("Email.UsarSsl")         == "true",
            CorreoRemitente  = Leer("Email.CorreoRemitente"),
            Contrasena       = Leer("Email.Contrasena"),
            NombreRemitente  = Leer("Email.NombreRemitente"),
        };
    }

    public void GuardarConfigEmail(ConfiguracionEmail config)
    {
        Guardar("Email.Habilitado",      config.Habilitado ? "true" : "false");
        Guardar("Email.ServidorSmtp",    config.ServidorSmtp);
        Guardar("Email.Puerto",          config.Puerto.ToString());
        Guardar("Email.UsarSsl",         config.UsarSsl ? "true" : "false");
        Guardar("Email.CorreoRemitente", config.CorreoRemitente);
        Guardar("Email.Contrasena",      config.Contrasena);
        Guardar("Email.NombreRemitente", config.NombreRemitente);
    }
}
