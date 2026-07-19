// ============================================================
//  EntrenadorRepository.cs — Repositorio de Entrenadores con SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class EntrenadorRepository
{
    private static Entrenador LeerEntrenador(SqlDataReader r) => new()
    {
        IdEntrenador = r.GetInt32(r.GetOrdinal("IdEntrenador")),
        Nombre       = r.GetString(r.GetOrdinal("Nombre")),
        Apellido     = r.GetString(r.GetOrdinal("Apellido")),
        Especialidad = r.GetString(r.GetOrdinal("Especialidad")),
        Telefono     = r.GetString(r.GetOrdinal("Telefono")),
        Horario      = r.GetString(r.GetOrdinal("Horario")),
        Sueldo       = r.GetDecimal(r.GetOrdinal("Sueldo")),
        Estado       = r.GetString(r.GetOrdinal("Estado")),
    };

    public List<Entrenador> ObtenerTodos()
    {
        var lista = new List<Entrenador>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Entrenadores ORDER BY Apellido, Nombre", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerEntrenador(r));
        return lista;
    }

    public void Agregar(Entrenador e)
    {
        const string sql = @"
            INSERT INTO Entrenadores
                (Nombre, Apellido, Especialidad, Telefono, Horario, Sueldo, Estado)
            VALUES
                (@Nombre, @Apellido, @Especialidad, @Telefono, @Horario, @Sueldo, @Estado);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Nombre",       e.Nombre);
        cmd.Parameters.AddWithValue("@Apellido",     e.Apellido);
        cmd.Parameters.AddWithValue("@Especialidad", e.Especialidad);
        cmd.Parameters.AddWithValue("@Telefono",     e.Telefono);
        cmd.Parameters.AddWithValue("@Horario",      e.Horario);
        cmd.Parameters.AddWithValue("@Sueldo",       e.Sueldo);
        cmd.Parameters.AddWithValue("@Estado",       e.Estado);
        e.IdEntrenador = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Entrenador e)
    {
        const string sql = @"
            UPDATE Entrenadores SET
                Nombre=@Nombre, Apellido=@Apellido, Especialidad=@Especialidad,
                Telefono=@Telefono, Horario=@Horario, Sueldo=@Sueldo, Estado=@Estado
            WHERE IdEntrenador=@Id";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Nombre",       e.Nombre);
        cmd.Parameters.AddWithValue("@Apellido",     e.Apellido);
        cmd.Parameters.AddWithValue("@Especialidad", e.Especialidad);
        cmd.Parameters.AddWithValue("@Telefono",     e.Telefono);
        cmd.Parameters.AddWithValue("@Horario",      e.Horario);
        cmd.Parameters.AddWithValue("@Sueldo",       e.Sueldo);
        cmd.Parameters.AddWithValue("@Estado",       e.Estado);
        cmd.Parameters.AddWithValue("@Id",           e.IdEntrenador);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int idEntrenador)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "DELETE FROM Entrenadores WHERE IdEntrenador=@Id", con);
        cmd.Parameters.AddWithValue("@Id", idEntrenador);
        cmd.ExecuteNonQuery();
    }

    public List<Entrenador> Buscar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return ObtenerTodos();

        var lista = new List<Entrenador>();
        const string sql = @"
            SELECT * FROM Entrenadores
            WHERE Nombre LIKE @t OR Apellido LIKE @t OR Especialidad LIKE @t
            ORDER BY Apellido";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@t", $"%{texto}%");
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerEntrenador(r));
        return lista;
    }

    public List<Entrenador> ObtenerActivos()
    {
        var lista = new List<Entrenador>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Entrenadores WHERE Estado='Activo' ORDER BY Apellido", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerEntrenador(r));
        return lista;
    }

    public Entrenador? ObtenerPorId(int id)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Entrenadores WHERE IdEntrenador=@Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerEntrenador(r) : null;
    }
}
