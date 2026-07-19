-- ============================================================
--  GymManagerPro_Create.sql
--  Base de Datos: GymManagerPro
--  SQL Server 2019+ / SQL Server Express
--  GymManager Pro | Proyecto Universitario
-- ============================================================
--  INSTRUCCIONES:
--  1. Abre SQL Server Management Studio (SSMS)
--  2. Conéctate a tu instancia SQL Server
--  3. Abre este archivo y ejecuta con F5
-- ============================================================

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GymManagerPro')
BEGIN
    CREATE DATABASE GymManagerPro;
    PRINT 'Base de datos GymManagerPro creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos GymManagerPro ya existe.';
END
GO

USE GymManagerPro;
GO

-- ============================================================
--  TABLA: Usuarios
--  Usuarios del sistema (Admin / Recepcionista)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        IdUsuario       INT IDENTITY(1,1) PRIMARY KEY,
        NombreUsuario   NVARCHAR(50)  NOT NULL UNIQUE,
        Contrasena      NVARCHAR(100) NOT NULL,
        Rol             NVARCHAR(30)  NOT NULL DEFAULT 'Recepcionista',
        NombreCompleto  NVARCHAR(100) NOT NULL DEFAULT '',
        Activo          BIT           NOT NULL DEFAULT 1
    );
    PRINT 'Tabla Usuarios creada.';
END
GO

-- ============================================================
--  TABLA: Clientes
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clientes')
BEGIN
    CREATE TABLE Clientes (
        IdCliente       INT IDENTITY(1,1) PRIMARY KEY,
        Nombre          NVARCHAR(80)  NOT NULL,
        Apellido        NVARCHAR(80)  NOT NULL,
        Cedula          NVARCHAR(20)  NOT NULL UNIQUE,
        Telefono        NVARCHAR(20)  NOT NULL DEFAULT '',
        Correo          NVARCHAR(120) NOT NULL DEFAULT '',
        Direccion       NVARCHAR(200) NOT NULL DEFAULT '',
        FechaNacimiento DATE          NOT NULL,
        Edad            INT           NOT NULL DEFAULT 0,
        Sexo            NVARCHAR(15)  NOT NULL DEFAULT '',
        Peso            FLOAT         NOT NULL DEFAULT 0,
        Estatura        FLOAT         NOT NULL DEFAULT 0,
        FechaIngreso    DATE          NOT NULL DEFAULT GETDATE(),
        Estado          NVARCHAR(15)  NOT NULL DEFAULT 'Activo',
        FotoRuta        NVARCHAR(500) NOT NULL DEFAULT '',
        Observaciones   NVARCHAR(500) NOT NULL DEFAULT ''
    );
    PRINT 'Tabla Clientes creada.';
END
GO

-- ============================================================
--  TABLA: Membresias
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Membresias')
BEGIN
    CREATE TABLE Membresias (
        IdMembresia INT IDENTITY(1,1) PRIMARY KEY,
        Nombre      NVARCHAR(60)    NOT NULL,
        Precio      DECIMAL(10,2)   NOT NULL DEFAULT 0,
        Duracion    INT             NOT NULL DEFAULT 30,
        Descripcion NVARCHAR(200)   NOT NULL DEFAULT ''
    );
    PRINT 'Tabla Membresias creada.';
END
GO

-- ============================================================
--  TABLA: Entrenadores
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Entrenadores')
BEGIN
    CREATE TABLE Entrenadores (
        IdEntrenador    INT IDENTITY(1,1) PRIMARY KEY,
        Nombre          NVARCHAR(80)    NOT NULL,
        Apellido        NVARCHAR(80)    NOT NULL,
        Especialidad    NVARCHAR(80)    NOT NULL DEFAULT '',
        Telefono        NVARCHAR(20)    NOT NULL DEFAULT '',
        Horario         NVARCHAR(100)   NOT NULL DEFAULT '',
        Sueldo          DECIMAL(10,2)   NOT NULL DEFAULT 0,
        Estado          NVARCHAR(15)    NOT NULL DEFAULT 'Activo'
    );
    PRINT 'Tabla Entrenadores creada.';
END
GO

-- ============================================================
--  TABLA: ClienteMembresias
--  Relación entre Cliente y tipo de Membresía
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClienteMembresias')
BEGIN
    CREATE TABLE ClienteMembresias (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        IdCliente   INT           NOT NULL REFERENCES Clientes(IdCliente),
        IdMembresia INT           NOT NULL REFERENCES Membresias(IdMembresia),
        FechaInicio DATE          NOT NULL,
        FechaFin    DATE          NOT NULL,
        Estado      NVARCHAR(15)  NOT NULL DEFAULT 'Activa'
    );
    PRINT 'Tabla ClienteMembresias creada.';
END
GO

-- ============================================================
--  TABLA: Pagos
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pagos')
BEGIN
    CREATE TABLE Pagos (
        IdPago              INT IDENTITY(1,1) PRIMARY KEY,
        IdCliente           INT           NOT NULL REFERENCES Clientes(IdCliente),
        IdClienteMembresia  INT           NOT NULL REFERENCES ClienteMembresias(Id),
        Monto               DECIMAL(10,2) NOT NULL DEFAULT 0,
        Fecha               DATE          NOT NULL DEFAULT GETDATE(),
        MetodoPago          NVARCHAR(30)  NOT NULL DEFAULT 'Efectivo',
        Observaciones       NVARCHAR(300) NOT NULL DEFAULT ''
    );
    PRINT 'Tabla Pagos creada.';
END
GO

-- ============================================================
--  TABLA: Rutinas
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Rutinas')
BEGIN
    CREATE TABLE Rutinas (
        IdRutina        INT IDENTITY(1,1) PRIMARY KEY,
        IdCliente       INT           NOT NULL REFERENCES Clientes(IdCliente),
        IdEntrenador    INT           NOT NULL REFERENCES Entrenadores(IdEntrenador),
        Dia             NVARCHAR(15)  NOT NULL DEFAULT '',
        Ejercicio       NVARCHAR(100) NOT NULL DEFAULT '',
        Series          INT           NOT NULL DEFAULT 0,
        Repeticiones    INT           NOT NULL DEFAULT 0,
        Observaciones   NVARCHAR(300) NOT NULL DEFAULT ''
    );
    PRINT 'Tabla Rutinas creada.';
END
GO

-- ============================================================
--  TABLA: Configuracion (clave-valor para ajustes del sistema)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Configuracion')
BEGIN
    CREATE TABLE Configuracion (
        Clave NVARCHAR(100) PRIMARY KEY,
        Valor NVARCHAR(MAX) NOT NULL DEFAULT ''
    );
    PRINT 'Tabla Configuracion creada.';
END
GO

-- ============================================================
--  DATOS INICIALES
-- ============================================================

-- Usuarios por defecto (si no existen)
IF NOT EXISTS (SELECT 1 FROM Usuarios)
BEGIN
    INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol, NombreCompleto, Activo)
    VALUES
        ('admin', 'admin123', 'Administrador', 'Administrador General', 1),
        ('recep',  'recep123', 'Recepcionista', 'Recepcionista',          1);
    PRINT 'Usuarios por defecto insertados.';
END
GO

-- Membresías predeterminadas (si no existen)
IF NOT EXISTS (SELECT 1 FROM Membresias)
BEGIN
    -- Desactivamos IDENTITY para insertar IDs específicos
    SET IDENTITY_INSERT Membresias ON;
    INSERT INTO Membresias (IdMembresia, Nombre, Precio, Duracion, Descripcion)
    VALUES
        (1, 'Mensual',    30.00,  30,  'Acceso por 1 mes'),
        (2, 'Trimestral', 80.00,  90,  'Acceso por 3 meses'),
        (3, 'Semestral',  150.00, 180, 'Acceso por 6 meses'),
        (4, 'Anual',      280.00, 365, 'Acceso por 1 año');
    SET IDENTITY_INSERT Membresias OFF;
    PRINT 'Membresías predeterminadas insertadas.';
END
GO

-- Configuración de email vacía por defecto
IF NOT EXISTS (SELECT 1 FROM Configuracion)
BEGIN
    INSERT INTO Configuracion (Clave, Valor) VALUES
        ('Email.Habilitado',      'false'),
        ('Email.ServidorSmtp',    'smtp.gmail.com'),
        ('Email.Puerto',          '587'),
        ('Email.UsarSsl',         'true'),
        ('Email.CorreoRemitente', ''),
        ('Email.Contrasena',      ''),
        ('Email.NombreRemitente', 'GymManager Pro');
    PRINT 'Configuracion inicial insertada.';
END
GO

PRINT '============================================';
PRINT 'Base de datos GymManagerPro lista.';
PRINT 'Ejecuta la aplicacion y prueba el login:';
PRINT '  Usuario: admin   Contrasena: admin123';
PRINT '  Usuario: recep   Contrasena: recep123';
PRINT '============================================';
