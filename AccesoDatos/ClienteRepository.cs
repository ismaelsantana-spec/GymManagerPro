// ============================================================
//  ClienteRepository.cs — Repositorio de Clientes con SQL Server
//  Carpeta: AccesoDatos/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using Microsoft.Data.SqlClient;
using GymManagerPro.Clases;

namespace GymManagerPro.AccesoDatos;

public class ClienteRepository
{
    // ──────────────────────────────────────────────────────────
    //  HELPER: construye un Cliente desde un SqlDataReader
    // ──────────────────────────────────────────────────────────
    private static Cliente LeerCliente(SqlDataReader r) => new()
    {
        IdCliente       = r.GetInt32(r.GetOrdinal("IdCliente")),
        Nombre          = r.GetString(r.GetOrdinal("Nombre")),
        Apellido        = r.GetString(r.GetOrdinal("Apellido")),
        Cedula          = r.GetString(r.GetOrdinal("Cedula")),
        Telefono        = r.GetString(r.GetOrdinal("Telefono")),
        Correo          = r.GetString(r.GetOrdinal("Correo")),
        Direccion       = r.GetString(r.GetOrdinal("Direccion")),
        FechaNacimiento = r.GetDateTime(r.GetOrdinal("FechaNacimiento")),
        Edad            = r.GetInt32(r.GetOrdinal("Edad")),
        Sexo            = r.GetString(r.GetOrdinal("Sexo")),
        Peso            = r.GetDouble(r.GetOrdinal("Peso")),
        Estatura        = r.GetDouble(r.GetOrdinal("Estatura")),
        FechaIngreso    = r.GetDateTime(r.GetOrdinal("FechaIngreso")),
        Estado          = r.GetString(r.GetOrdinal("Estado")),
        FotoRuta        = r.GetString(r.GetOrdinal("FotoRuta")),
        Observaciones   = r.GetString(r.GetOrdinal("Observaciones")),
    };

    // ──────────────────────────────────────────────────────────
    //  HELPER: asigna parámetros comunes al comando
    // ──────────────────────────────────────────────────────────
    private static void AsignarParametros(SqlCommand cmd, Cliente c)
    {
        cmd.Parameters.AddWithValue("@Nombre",          c.Nombre);
        cmd.Parameters.AddWithValue("@Apellido",        c.Apellido);
        cmd.Parameters.AddWithValue("@Cedula",          c.Cedula);
        cmd.Parameters.AddWithValue("@Telefono",        c.Telefono);
        cmd.Parameters.AddWithValue("@Correo",          c.Correo);
        cmd.Parameters.AddWithValue("@Direccion",       c.Direccion);
        cmd.Parameters.AddWithValue("@FechaNacimiento", c.FechaNacimiento.Date);
        cmd.Parameters.AddWithValue("@Edad",            c.Edad);
        cmd.Parameters.AddWithValue("@Sexo",            c.Sexo);
        cmd.Parameters.AddWithValue("@Peso",            c.Peso);
        cmd.Parameters.AddWithValue("@Estatura",        c.Estatura);
        cmd.Parameters.AddWithValue("@FechaIngreso",    c.FechaIngreso.Date);
        cmd.Parameters.AddWithValue("@Estado",          c.Estado);
        cmd.Parameters.AddWithValue("@FotoRuta",        c.FotoRuta);
        cmd.Parameters.AddWithValue("@Observaciones",   c.Observaciones);
    }

    // ──────────────────────────────────────────────────────────
    //  OBTENER TODOS
    // ──────────────────────────────────────────────────────────
    public List<Cliente> ObtenerTodos()
    {
        var lista = new List<Cliente>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("SELECT * FROM Clientes ORDER BY Apellido, Nombre", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCliente(r));
        return lista;
    }

    // ──────────────────────────────────────────────────────────
    //  AGREGAR
    // ──────────────────────────────────────────────────────────
    public void Agregar(Cliente cliente)
    {
        const string sql = @"
            INSERT INTO Clientes
                (Nombre, Apellido, Cedula, Telefono, Correo, Direccion,
                 FechaNacimiento, Edad, Sexo, Peso, Estatura,
                 FechaIngreso, Estado, FotoRuta, Observaciones)
            VALUES
                (@Nombre, @Apellido, @Cedula, @Telefono, @Correo, @Direccion,
                 @FechaNacimiento, @Edad, @Sexo, @Peso, @Estatura,
                 @FechaIngreso, @Estado, @FotoRuta, @Observaciones);
            SELECT SCOPE_IDENTITY();";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        AsignarParametros(cmd, cliente);
        cliente.IdCliente = Convert.ToInt32(cmd.ExecuteScalar());
    }

    // ──────────────────────────────────────────────────────────
    //  ACTUALIZAR
    // ──────────────────────────────────────────────────────────
    public void Actualizar(Cliente cliente)
    {
        const string sql = @"
            UPDATE Clientes SET
                Nombre=@Nombre, Apellido=@Apellido, Cedula=@Cedula,
                Telefono=@Telefono, Correo=@Correo, Direccion=@Direccion,
                FechaNacimiento=@FechaNacimiento, Edad=@Edad, Sexo=@Sexo,
                Peso=@Peso, Estatura=@Estatura, FechaIngreso=@FechaIngreso,
                Estado=@Estado, FotoRuta=@FotoRuta, Observaciones=@Observaciones
            WHERE IdCliente=@IdCliente";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        AsignarParametros(cmd, cliente);
        cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
        cmd.ExecuteNonQuery();
    }

    // ──────────────────────────────────────────────────────────
    //  ELIMINAR
    // ──────────────────────────────────────────────────────────
    public void Eliminar(int idCliente)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("DELETE FROM Clientes WHERE IdCliente=@Id", con);
        cmd.Parameters.AddWithValue("@Id", idCliente);
        cmd.ExecuteNonQuery();
    }

    // ──────────────────────────────────────────────────────────
    //  BUSCAR (por nombre, apellido, cédula o correo)
    // ──────────────────────────────────────────────────────────
    public List<Cliente> Buscar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return ObtenerTodos();

        var lista = new List<Cliente>();
        const string sql = @"
            SELECT * FROM Clientes
            WHERE Nombre    LIKE @t OR
                  Apellido  LIKE @t OR
                  Cedula    LIKE @t OR
                  Correo    LIKE @t
            ORDER BY Apellido, Nombre";

        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@t", $"%{texto}%");
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCliente(r));
        return lista;
    }

    // ──────────────────────────────────────────────────────────
    //  FILTROS
    // ──────────────────────────────────────────────────────────
    public List<Cliente> ObtenerActivos()
    {
        var lista = new List<Cliente>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Clientes WHERE Estado='Activo' ORDER BY Apellido", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCliente(r));
        return lista;
    }

    public List<Cliente> ObtenerCumpleanosHoy()
    {
        var lista = new List<Cliente>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            @"SELECT * FROM Clientes
              WHERE DAY(FechaNacimiento)=DAY(GETDATE())
                AND MONTH(FechaNacimiento)=MONTH(GETDATE())", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCliente(r));
        return lista;
    }

    public Cliente? BuscarPorCedula(string cedula)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Clientes WHERE Cedula=@Cedula", con);
        cmd.Parameters.AddWithValue("@Cedula", cedula);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerCliente(r) : null;
    }

    public Cliente? ObtenerPorId(int id)
    {
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Clientes WHERE IdCliente=@Id", con);
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? LeerCliente(r) : null;
    }

    public List<Cliente> ObtenerRankingAntiguedad()
    {
        var lista = new List<Cliente>();
        using var con = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(
            "SELECT * FROM Clientes ORDER BY FechaIngreso ASC", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(LeerCliente(r));
        return lista;
    }
}
