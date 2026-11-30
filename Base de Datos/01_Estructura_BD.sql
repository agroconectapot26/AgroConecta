/* ============================================================================
   PROYECTO: AgroConecta (Potosí, Nariño - SENA)
   SPRINT 2: Estructura de Base de Datos, Restricciones e Índices (SQL Server)
   ============================================================================ */

IF DB_ID(N'AgroConectaDB') IS NULL
BEGIN
    CREATE DATABASE AgroConectaDB;
END
GO

USE AgroConectaDB;
GO

/* ----------------------------------------------------------------------------
   1. TABLA: Veredas (Catálogo maestro oficial)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Veredas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Veredas (
        IdVereda INT IDENTITY(1,1) NOT NULL,
        Nombre   VARCHAR(100) NOT NULL,
        Activa   BIT NOT NULL CONSTRAINT DF_Veredas_Activa DEFAULT (1),

        CONSTRAINT PK_Veredas PRIMARY KEY CLUSTERED (IdVereda),
        CONSTRAINT UQ_Veredas_Nombre UNIQUE (Nombre),
        CONSTRAINT CK_Veredas_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
    );
END
GO

/* ----------------------------------------------------------------------------
   2. TABLA: Productos (Catálogo maestro oficial de cultivos/alimentos)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        IdProducto INT IDENTITY(1,1) NOT NULL,
        Nombre     VARCHAR(100) NOT NULL,
        Activo     BIT NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT (1),

        CONSTRAINT PK_Productos PRIMARY KEY CLUSTERED (IdProducto),
        CONSTRAINT UQ_Productos_Nombre UNIQUE (Nombre),
        CONSTRAINT CK_Productos_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
    );
END
GO

/* ----------------------------------------------------------------------------
   3. TABLA: Usuarios (Productores y Administradores)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        IdUsuario              INT IDENTITY(1,1) NOT NULL,
        NombreCompleto         VARCHAR(120) NOT NULL,
        Telefono               VARCHAR(15) NOT NULL,
        Clave                  VARCHAR(255) NOT NULL,
        Rol                    VARCHAR(20) NOT NULL CONSTRAINT DF_Usuarios_Rol DEFAULT ('Productor'),
        IdVereda               INT NULL,
        UbicacionPersonalizada VARCHAR(120) NULL,
        Activo                 BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
        FechaRegistro          DATETIME NOT NULL CONSTRAINT DF_Usuarios_FechaRegistro DEFAULT (GETDATE()),

        CONSTRAINT PK_Usuarios PRIMARY KEY CLUSTERED (IdUsuario),
        CONSTRAINT UQ_Usuarios_Telefono UNIQUE (Telefono),
        CONSTRAINT FK_Usuarios_Veredas FOREIGN KEY (IdVereda)
            REFERENCES dbo.Veredas (IdVereda),
        CONSTRAINT CK_Usuarios_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(NombreCompleto))) > 0),
        CONSTRAINT CK_Usuarios_Telefono_Valido CHECK (LEN(LTRIM(RTRIM(Telefono))) >= 10),
        CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Productor', 'Administrador')),
        CONSTRAINT CK_Usuarios_Ubicacion CHECK (
            IdVereda IS NOT NULL
            OR (UbicacionPersonalizada IS NOT NULL AND LEN(LTRIM(RTRIM(UbicacionPersonalizada))) > 0)
            OR Rol = 'Administrador'
        )
    );
END
GO

/* ----------------------------------------------------------------------------
   4. TABLA: TelefonosUsuario (Celulares secundarios gestionados en el perfil)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.TelefonosUsuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TelefonosUsuario (
        IdTelefono     INT IDENTITY(1,1) NOT NULL,
        IdUsuario      INT NOT NULL,
        NumeroTelefono VARCHAR(15) NOT NULL,
        Etiqueta       VARCHAR(50) NULL,

        CONSTRAINT PK_TelefonosUsuario PRIMARY KEY CLUSTERED (IdTelefono),
        CONSTRAINT FK_TelefonosUsuario_Usuarios FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuarios (IdUsuario) ON DELETE CASCADE,
        CONSTRAINT UQ_TelefonosUsuario_Usuario_Numero UNIQUE (IdUsuario, NumeroTelefono),
        CONSTRAINT CK_TelefonosUsuario_Numero CHECK (LEN(LTRIM(RTRIM(NumeroTelefono))) >= 10)
    );
END
GO

/* ----------------------------------------------------------------------------
   5. TABLA: Cosechas (Ofertas anticipadas de cosechas)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Cosechas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cosechas (
        IdCosecha              INT IDENTITY(1,1) NOT NULL,
        IdUsuario              INT NOT NULL,
        IdProducto             INT NULL,
        ProductoPersonalizado  VARCHAR(100) NULL,
        IdVereda               INT NULL,
        UbicacionPersonalizada VARCHAR(120) NULL,
        Cantidad               VARCHAR(60) NOT NULL,
        FechaDisponible        DATE NOT NULL,
        Descripcion            VARCHAR(300) NULL,
        UrlFoto                VARCHAR(255) NULL,
        Estado                 VARCHAR(20) NOT NULL CONSTRAINT DF_Cosechas_Estado DEFAULT ('Disponible'),
        MotivoModeracion       VARCHAR(250) NULL,
        FechaModeracion        DATETIME NULL,
        FechaPublicacion       DATETIME NOT NULL CONSTRAINT DF_Cosechas_FechaPublicacion DEFAULT (GETDATE()),
        FechaActualizacion     DATETIME NULL,

        CONSTRAINT PK_Cosechas PRIMARY KEY CLUSTERED (IdCosecha),
        CONSTRAINT FK_Cosechas_Usuarios FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuarios (IdUsuario),
        CONSTRAINT FK_Cosechas_Productos FOREIGN KEY (IdProducto)
            REFERENCES dbo.Productos (IdProducto),
        CONSTRAINT FK_Cosechas_Veredas FOREIGN KEY (IdVereda)
            REFERENCES dbo.Veredas (IdVereda),
        CONSTRAINT CK_Cosechas_Cantidad_NoVacia CHECK (LEN(LTRIM(RTRIM(Cantidad))) > 0),
        CONSTRAINT CK_Cosechas_Estado CHECK (Estado IN ('Disponible', 'Vendida', 'Retirada')),
        CONSTRAINT CK_Cosechas_Producto_Obligatorio CHECK (
            IdProducto IS NOT NULL
            OR (ProductoPersonalizado IS NOT NULL AND LEN(LTRIM(RTRIM(ProductoPersonalizado))) > 0)
        ),
        CONSTRAINT CK_Cosechas_Ubicacion_Obligatoria CHECK (
            IdVereda IS NOT NULL
            OR (UbicacionPersonalizada IS NOT NULL AND LEN(LTRIM(RTRIM(UbicacionPersonalizada))) > 0)
        )
    );
END
GO

/* ----------------------------------------------------------------------------
   ÍNDICES PARA CONSULTAS DEL CATÁLOGO Y GESTIÓN DE COSECHAS
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Cosechas_Estado_Fecha' AND object_id = OBJECT_ID(N'dbo.Cosechas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Cosechas_Estado_Fecha
        ON dbo.Cosechas (Estado, FechaDisponible DESC)
        INCLUDE (IdUsuario, IdProducto, ProductoPersonalizado, IdVereda, UbicacionPersonalizada, Cantidad, UrlFoto);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Cosechas_IdProducto' AND object_id = OBJECT_ID(N'dbo.Cosechas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Cosechas_IdProducto
        ON dbo.Cosechas (IdProducto)
        WHERE IdProducto IS NOT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Cosechas_IdVereda' AND object_id = OBJECT_ID(N'dbo.Cosechas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Cosechas_IdVereda
        ON dbo.Cosechas (IdVereda)
        WHERE IdVereda IS NOT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Cosechas_IdUsuario' AND object_id = OBJECT_ID(N'dbo.Cosechas'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Cosechas_IdUsuario
        ON dbo.Cosechas (IdUsuario);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TelefonosUsuario_IdUsuario' AND object_id = OBJECT_ID(N'dbo.TelefonosUsuario'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_TelefonosUsuario_IdUsuario
        ON dbo.TelefonosUsuario (IdUsuario);
END
GO
