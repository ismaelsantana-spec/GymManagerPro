// ============================================================
//  MembresiaRepository.cs — Repositorio de Membresías con SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class MembresiaRepository
{
    private static Membresia LeerMembresia(SqlDataReader r) => new()
    {
        IdMembresia = r.GetInt32(r.GetOrdinal("IdMembresia")),
        Nombre      = r.GetString(r.GetOrdinal("Nombre")),
        Precio      = r.GetDecimal(r.GetOrdinal("Precio")),
        Duracion    = r.GetInt32(r.GetOrdinal("Duracion")),
        Descripcion = r.GetString(r.GetOrdinal("Descripcion")),
    };

    public List<Membresia> ObtenerTodos()
    {
        var lista = new List<Membresia>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("SELECT * FROM Membresias ORDER BY Precio", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerMembresia(r));
        return lista;
    }

    public void Agregar(Membresia m)
    {
        const string sql = @"
            INSERT INTO Membresias (Nombre, Precio, Duracion, Descripcion)
            VALUES (@Nombre, @Precio, @Duracion, @Descripcion);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Nombre",      m.Nombre);
        cmd.Parameters.AddWithValue("@Precio",      m.Precio);
        cmd.Parameters.AddWithValue("@Duracion",    m.Duracion);
        cmd.Parameters.AddWithValue("@Descripcion", m.Descripcion);
        m.IdMembresia = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Membresia m)
    {
        const string sql = @"
            UPDATE Membresias
            SET Nombre=@Nombre, Precio=@Precio,
                Duracion=@Duracion, Descripcion=@Descripcion
            WHERE IdMembresia=@Id";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Nombre",      m.Nombre);
        cmd.Parameters.AddWithValue("@Precio",      m.Precio);
        cmd.Parameters.AddWithValue("@Duracion",    m.Duracion);
        cmd.Parameters.AddWithValue("@Descripcion", m.Descripcion);
        cmd.Parameters.AddWithValue("@Id",          m.IdMembresia);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int idMembresia)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "DELETE FROM Membresias WHERE IdMembresia=@Id", con);
        cmd.Parameters.AddWithValue("@Id", idMembresia);
        cmd.ExecuteNonQuery();
    }

    public Membresia? ObtenerPorId(int id)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Membresias WHERE IdMembresia=@Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerMembresia(r) : null;
    }

    /// <summary>
    /// Inserta las membresías predeterminadas si la tabla está vacía.
    /// El script SQL ya lo hace, pero lo mantenemos como respaldo.
    /// </summary>
    public void InicializarCatalogoPredeterminado()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var check = new SqlCommand(
            "SELECT COUNT(*) FROM Membresias", con);
        int total = (int)check.ExecuteScalar()!;
        if (total > 0) return;

        var predeterminadas = new[]
        {
            new Membresia { Nombre = "Mensual",    Precio = 30,  Duracion = 30,  Descripcion = "Acceso por 1 mes" },
            new Membresia { Nombre = "Trimestral", Precio = 80,  Duracion = 90,  Descripcion = "Acceso por 3 meses" },
            new Membresia { Nombre = "Semestral",  Precio = 150, Duracion = 180, Descripcion = "Acceso por 6 meses" },
            new Membresia { Nombre = "Anual",      Precio = 280, Duracion = 365, Descripcion = "Acceso por 1 año" },
        };
        foreach (var m in predeterminadas) Agregar(m);
    }
}
