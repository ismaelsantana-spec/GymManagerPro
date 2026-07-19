// ============================================================
//  RutinaRepository.cs — SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class RutinaRepository
{
    private static Rutina LeerRutina(SqlDataReader r) => new()
    {
        IdRutina      = r.GetInt32(r.GetOrdinal("IdRutina")),
        IdCliente     = r.GetInt32(r.GetOrdinal("IdCliente")),
        IdEntrenador  = r.GetInt32(r.GetOrdinal("IdEntrenador")),
        Dia           = r.GetString(r.GetOrdinal("Dia")),
        Ejercicio     = r.GetString(r.GetOrdinal("Ejercicio")),
        Series        = r.GetInt32(r.GetOrdinal("Series")),
        Repeticiones  = r.GetInt32(r.GetOrdinal("Repeticiones")),
        Observaciones = r.GetString(r.GetOrdinal("Observaciones")),
    };

    public List<Rutina> ObtenerTodos()
    {
        var lista = new List<Rutina>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Rutinas ORDER BY IdCliente, Dia", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerRutina(r));
        return lista;
    }

    public void Agregar(Rutina rutina)
    {
        const string sql = @"
            INSERT INTO Rutinas
                (IdCliente, IdEntrenador, Dia, Ejercicio, Series, Repeticiones, Observaciones)
            VALUES
                (@IdCliente, @IdEntrenador, @Dia, @Ejercicio, @Series, @Repeticiones, @Observaciones);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@IdCliente",    rutina.IdCliente);
        cmd.Parameters.AddWithValue("@IdEntrenador", rutina.IdEntrenador);
        cmd.Parameters.AddWithValue("@Dia",          rutina.Dia);
        cmd.Parameters.AddWithValue("@Ejercicio",    rutina.Ejercicio);
        cmd.Parameters.AddWithValue("@Series",       rutina.Series);
        cmd.Parameters.AddWithValue("@Repeticiones", rutina.Repeticiones);
        cmd.Parameters.AddWithValue("@Observaciones",rutina.Observaciones);
        rutina.IdRutina = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Rutina rutina)
    {
        const string sql = @"
            UPDATE Rutinas SET
                IdCliente=@IdCliente, IdEntrenador=@IdEntrenador,
                Dia=@Dia, Ejercicio=@Ejercicio,
                Series=@Series, Repeticiones=@Repeticiones,
                Observaciones=@Observaciones
            WHERE IdRutina=@Id";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@IdCliente",    rutina.IdCliente);
        cmd.Parameters.AddWithValue("@IdEntrenador", rutina.IdEntrenador);
        cmd.Parameters.AddWithValue("@Dia",          rutina.Dia);
        cmd.Parameters.AddWithValue("@Ejercicio",    rutina.Ejercicio);
        cmd.Parameters.AddWithValue("@Series",       rutina.Series);
        cmd.Parameters.AddWithValue("@Repeticiones", rutina.Repeticiones);
        cmd.Parameters.AddWithValue("@Observaciones",rutina.Observaciones);
        cmd.Parameters.AddWithValue("@Id",           rutina.IdRutina);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int idRutina)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "DELETE FROM Rutinas WHERE IdRutina=@Id", con);
        cmd.Parameters.AddWithValue("@Id", idRutina);
        cmd.ExecuteNonQuery();
    }

    public List<Rutina> ObtenerPorCliente(int idCliente)
    {
        var lista = new List<Rutina>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Rutinas WHERE IdCliente=@Id ORDER BY Dia", con);
        cmd.Parameters.AddWithValue("@Id", idCliente);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerRutina(r));
        return lista;
    }

    public List<Rutina> ObtenerPorClienteYDia(int idCliente, string dia)
    {
        var lista = new List<Rutina>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Rutinas WHERE IdCliente=@Id AND Dia=@Dia", con);
        cmd.Parameters.AddWithValue("@Id",  idCliente);
        cmd.Parameters.AddWithValue("@Dia", dia);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerRutina(r));
        return lista;
    }
}
