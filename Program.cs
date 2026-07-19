// ============================================================
//  Program.cs — Punto de entrada de la aplicación
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;

namespace GymManagerPro;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // ── 1. Verificar conexión a SQL Server ──────────────────
        if (!ConexionDB.ProbarConexion(out string errorConexion))
        {
            MessageBox.Show(
                $"No se pudo conectar a SQL Server.\n\n" +
                $"Verifica que SQL Server esté corriendo y que la base de datos " +
                $"'GymManagerPro' exista.\n\n" +
                $"Error técnico:\n{errorConexion}",
                "Error de Conexión — GymManager Pro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        // ── 2. Inicializar datos predeterminados (si tablas vacías) ──
        try
        {
            new UsuarioRepository().InicializarUsuariosPredeterminados();
            new MembresiaRepository().InicializarCatalogoPredeterminado();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error al inicializar datos base:\n{ex.Message}",
                "Advertencia — GymManager Pro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // ── 3. Abrir formulario de Login ────────────────────────
        Application.Run(new Presentacion.FormLogin());
    }
}
