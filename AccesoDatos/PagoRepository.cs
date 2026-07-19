// ============================================================
//  PagoRepository.cs — SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class PagoRepository
{
    private static Pago LeerPago(SqlDataReader r) => new()
    {
        IdPago             = r.GetInt32(r.GetOrdinal("IdPago")),
        IdCliente          = r.GetInt32(r.GetOrdinal("IdCliente")),
        IdClienteMembresia = r.GetInt32(r.GetOrdinal("IdClienteMembresia")),
        Monto              = r.GetDecimal(r.GetOrdinal("Monto")),
        Fecha              = r.GetDateTime(r.GetOrdinal("Fecha")),
        MetodoPago         = r.GetString(r.GetOrdinal("MetodoPago")),
        Observaciones      = r.GetString(r.GetOrdinal("Observaciones")),
    };

    public List<Pago> ObtenerTodos()
    {
        var lista = new List<Pago>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Pagos ORDER BY Fecha DESC", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerPago(r));
        return lista;
    }

    public void Agregar(Pago pago)
    {
        const string sql = @"
            INSERT INTO Pagos
                (IdCliente, IdClienteMembresia, Monto, Fecha, MetodoPago, Observaciones)
            VALUES
                (@IdCliente, @IdClienteMembresia, @Monto, @Fecha, @MetodoPago, @Observaciones);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        Console.WriteLine($"IdClienteMembresia: {pago.IdClienteMembresia}");
        cmd.Parameters.AddWithValue("@IdCliente",          pago.IdCliente);
        cmd.Parameters.AddWithValue("@IdClienteMembresia", pago.IdClienteMembresia);
        cmd.Parameters.AddWithValue("@Monto",              pago.Monto);
        cmd.Parameters.AddWithValue("@Fecha",              pago.Fecha.Date);
        cmd.Parameters.AddWithValue("@MetodoPago",         pago.MetodoPago);
        cmd.Parameters.AddWithValue("@Observaciones",      pago.Observaciones);
        pago.IdPago = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Eliminar(int idPago)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "DELETE FROM Pagos WHERE IdPago=@Id", con);
        cmd.Parameters.AddWithValue("@Id", idPago);
        cmd.ExecuteNonQuery();
    }

    public List<Pago> ObtenerPorCliente(int idCliente)
    {
        var lista = new List<Pago>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Pagos WHERE IdCliente=@Id ORDER BY Fecha DESC", con);
        cmd.Parameters.AddWithValue("@Id", idCliente);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerPago(r));
        return lista;
    }

    public decimal IngresosMes(int mes, int año)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            @"SELECT ISNULL(SUM(Monto),0) FROM Pagos
              WHERE MONTH(Fecha)=@Mes AND YEAR(Fecha)=@Año", con);
        cmd.Parameters.AddWithValue("@Mes",  mes);
        cmd.Parameters.AddWithValue("@Año",  año);
        return (decimal)cmd.ExecuteScalar()!;
    }

    public decimal IngresosHoy()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT ISNULL(SUM(Monto),0) FROM Pagos WHERE Fecha=CAST(GETDATE() AS DATE)", con);
        return (decimal)cmd.ExecuteScalar()!;
    }

    public decimal IngresosSemana()
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            @"SELECT ISNULL(SUM(Monto),0) FROM Pagos
              WHERE Fecha >= DATEADD(DAY, 1-DATEPART(WEEKDAY, GETDATE()), CAST(GETDATE() AS DATE))
                AND Fecha <  DATEADD(DAY, 8-DATEPART(WEEKDAY, GETDATE()), CAST(GETDATE() AS DATE))", con);
        return (decimal)cmd.ExecuteScalar()!;
    }
}
