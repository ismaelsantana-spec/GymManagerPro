// ============================================================
//  UsuarioRepository.cs — SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class UsuarioRepository
{
    private static Usuario LeerUsuario(SqlDataReader r) => new()
    {
        IdUsuario      = r.GetInt32(r.GetOrdinal("IdUsuario")),
        NombreUsuario  = r.GetString(r.GetOrdinal("NombreUsuario")),
        Contrasena     = r.GetString(r.GetOrdinal("Contrasena")),
        Rol            = r.GetString(r.GetOrdinal("Rol")),
        NombreCompleto = r.GetString(r.GetOrdinal("NombreCompleto")),
        Activo         = r.GetBoolean(r.GetOrdinal("Activo")),
    };

    /// <summary>
    /// Valida credenciales. Devuelve el usuario si son correctas, null si no.
    /// </summary>
    public Usuario? ValidarLogin(string nombreUsuario, string contrasena)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            @"SELECT * FROM Usuarios
              WHERE NombreUsuario=@User AND Contrasena=@Pass AND Activo=1", con);
        cmd.Parameters.AddWithValue("@User", nombreUsuario);
        cmd.Parameters.AddWithValue("@Pass", contrasena);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerUsuario(r) : null;
    }

    public List<Usuario> ObtenerTodos()
    {
        var lista = new List<Usuario>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("SELECT * FROM Usuarios", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerUsuario(r));
        return lista;
    }

    public void Agregar(Usuario u)
    {
        const string sql = @"
            INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol, NombreCompleto, Activo)
            VALUES (@NombreUsuario, @Contrasena, @Rol, @NombreCompleto, @Activo);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@NombreUsuario",  u.NombreUsuario);
        cmd.Parameters.AddWithValue("@Contrasena",     u.Contrasena);
        cmd.Parameters.AddWithValue("@Rol",            u.Rol);
        cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
        cmd.Parameters.AddWithValue("@Activo",         u.Activo);
        u.IdUsuario = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Usuario u)
    {
        const string sql = @"
            UPDATE Usuarios SET
                NombreUsuario=@NombreUsuario, Contrasena=@Contrasena,
                Rol=@Rol, NombreCompleto=@NombreCompleto, Activo=@Activo
            WHERE IdUsuario=@Id";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@NombreUsuario",  u.NombreUsuario);
        cmd.Parameters.AddWithValue("@Contrasena",     u.Contrasena);
        cmd.Parameters.AddWithValue("@Rol",            u.Rol);
        cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
        cmd.Parameters.AddWithValue("@Activo",         u.Activo);
        cmd.Parameters.AddWithValue("@Id",             u.IdUsuario);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Inserta admin y recepcionista por defecto si la tabla está vacía.
    /// El script SQL ya lo hace; este método es respaldo en caso de BD nueva.
    /// </summary>
    public void InicializarUsuariosPredeterminados()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var check = new SqlCommand("SELECT COUNT(*) FROM Usuarios", con);
        int total = (int)check.ExecuteScalar()!;
        if (total > 0) return;

        var usuarios = new[]
        {
            new Usuario { NombreUsuario="admin", Contrasena="admin123",
                          Rol="Administrador", NombreCompleto="Administrador General", Activo=true },
            new Usuario { NombreUsuario="recep", Contrasena="recep123",
                          Rol="Recepcionista", NombreCompleto="Recepcionista", Activo=true },
        };
        foreach (var u in usuarios) Agregar(u);
    }
}
