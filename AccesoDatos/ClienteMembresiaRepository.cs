// ============================================================
//  ClienteMembresiaRepository.cs — SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class ClienteMembresiaRepository
{
    private static ClienteMembresia LeerCM(SqlDataReader r) => new()
    {
        Id          = r.GetInt32(r.GetOrdinal("Id")),
        IdCliente   = r.GetInt32(r.GetOrdinal("IdCliente")),
        IdMembresia = r.GetInt32(r.GetOrdinal("IdMembresia")),
        FechaInicio = r.GetDateTime(r.GetOrdinal("FechaInicio")),
        FechaFin    = r.GetDateTime(r.GetOrdinal("FechaFin")),
        Estado      = r.GetString(r.GetOrdinal("Estado")),
    };

    public List<ClienteMembresia> ObtenerTodos()
    {
        var lista = new List<ClienteMembresia>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM ClienteMembresias ORDER BY FechaFin DESC", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCM(r));
        return lista;
    }

    public void Agregar(ClienteMembresia cm)
    {
        const string sql = @"
            INSERT INTO ClienteMembresias
                (IdCliente, IdMembresia, FechaInicio, FechaFin, Estado)
            VALUES
                (@IdCliente, @IdMembresia, @FechaInicio, @FechaFin, @Estado);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@IdCliente",   cm.IdCliente);
        cmd.Parameters.AddWithValue("@IdMembresia", cm.IdMembresia);
        cmd.Parameters.AddWithValue("@FechaInicio", cm.FechaInicio.Date);
        cmd.Parameters.AddWithValue("@FechaFin",    cm.FechaFin.Date);
        cmd.Parameters.AddWithValue("@Estado",      cm.Estado);
        cm.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(ClienteMembresia cm)
    {
        const string sql = @"
            UPDATE ClienteMembresias SET
                IdCliente=@IdCliente, IdMembresia=@IdMembresia,
                FechaInicio=@FechaInicio, FechaFin=@FechaFin, Estado=@Estado
            WHERE Id=@Id";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@IdCliente",   cm.IdCliente);
        cmd.Parameters.AddWithValue("@IdMembresia", cm.IdMembresia);
        cmd.Parameters.AddWithValue("@FechaInicio", cm.FechaInicio.Date);
        cmd.Parameters.AddWithValue("@FechaFin",    cm.FechaFin.Date);
        cmd.Parameters.AddWithValue("@Estado",      cm.Estado);
        cmd.Parameters.AddWithValue("@Id",          cm.Id);
        cmd.ExecuteNonQuery();
    }

    public ClienteMembresia? ObtenerActivaPorCliente(int idCliente)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT TOP 1 * FROM ClienteMembresias WHERE IdCliente=@Id AND Estado='Activa'", con);
        cmd.Parameters.AddWithValue("@Id", idCliente);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerCM(r) : null;
    }

    /// <summary>Membresías que vencen en los próximos N días.</summary>
    public List<ClienteMembresia> ObtenerPorVencer(int dias = 7)
    {
        var lista = new List<ClienteMembresia>();
        const string sql = @"
            SELECT * FROM ClienteMembresias
            WHERE Estado='Activa'
              AND FechaFin >= CAST(GETDATE() AS DATE)
              AND FechaFin <= DATEADD(DAY, @Dias, CAST(GETDATE() AS DATE))";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@Dias", dias);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCM(r));
        return lista;
    }

    public int TotalActivas()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM ClienteMembresias WHERE Estado='Activa'", con);
        return (int)cmd.ExecuteScalar()!;
    }

    /// <summary>Actualiza a "Vencida" todas las membresías cuya FechaFin ya pasó.</summary>
    public void ActualizarEstadosVencidos()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            @"UPDATE ClienteMembresias
              SET Estado='Vencida'
              WHERE Estado='Activa' AND FechaFin < CAST(GETDATE() AS DATE)", con);
        cmd.ExecuteNonQuery();
    }
}
