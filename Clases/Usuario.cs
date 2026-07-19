// ============================================================
//  Usuario.cs — Modelo de usuario para el Login
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Representa a los usuarios que pueden iniciar sesión en el sistema.
// Roles: "Administrador" (acceso total) y "Recepcionista" (acceso parcial).
// ============================================================

namespace GymManagerPro.Clases;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;   // En producción se debería hashear

    // "Administrador" / "Recepcionista"
    public string Rol { get; set; } = "Recepcionista";

    public string NombreCompleto { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
