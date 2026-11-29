/* ============================================================================
   PROYECTO: AgroConecta
   SPRINT 2: Procedimientos Almacenados (SQL Server / SSMS)
   ============================================================================ */

USE AgroConectaDB;
GO

/* ----------------------------------------------------------------------------
   1. HU-01.1A: Registro de productor (sin duplicar teléfono principal)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarUsuario
    @NombreCompleto         VARCHAR(120),
    @Telefono               VARCHAR(15),
    @Clave                  VARCHAR(255),
    @IdVereda               INT = NULL,
    @UbicacionPersonalizada VARCHAR(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @NombreCompleto = LTRIM(RTRIM(@NombreCompleto));
        SET @Telefono = LTRIM(RTRIM(@Telefono));
        SET @UbicacionPersonalizada = NULLIF(LTRIM(RTRIM(@UbicacionPersonalizada)), '');

        IF @NombreCompleto = '' OR @Telefono = '' OR LTRIM(RTRIM(@Clave)) = ''
        BEGIN
            THROW 50001, 'Nombre completo, teléfono y contraseña son obligatorios.', 1;
        END

        IF LEN(@Telefono) < 10
        BEGIN
            THROW 50005, 'El número de celular debe tener al menos 10 dígitos.', 1;
        END

        IF @IdVereda IS NULL AND @UbicacionPersonalizada IS NULL
        BEGIN
            THROW 50002, 'Debe seleccionar una vereda o ingresar una ubicación.', 1;
        END

        IF @IdVereda IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Veredas WHERE IdVereda = @IdVereda AND Activa = 1)
        BEGIN
            THROW 50003, 'La vereda seleccionada no existe o no está activa.', 1;
        END

        IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Telefono = @Telefono)
        BEGIN
            THROW 50004, 'Ya existe un usuario registrado con este número de celular.', 1;
        END

        INSERT INTO dbo.Usuarios (
            NombreCompleto, Telefono, Clave, Rol,
            IdVereda, UbicacionPersonalizada, Activo
        )
        VALUES (
            @NombreCompleto, @Telefono, @Clave, 'Productor',
            @IdVereda, @UbicacionPersonalizada, 1
        );

        SELECT SCOPE_IDENTITY() AS IdUsuario, 'Usuario registrado correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   2. HU-01.2A: Inicio de sesión (consulta de credenciales por teléfono)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_IniciarSesion
    @Telefono VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.IdUsuario,
        u.NombreCompleto,
        u.Telefono,
        u.Clave,
        u.Rol,
        u.IdVereda,
        v.Nombre AS NombreVereda,
        u.UbicacionPersonalizada,
        u.Activo
    FROM dbo.Usuarios u
    LEFT JOIN dbo.Veredas v ON u.IdVereda = v.IdVereda
    WHERE u.Telefono = LTRIM(RTRIM(@Telefono));
END;
GO

/* ----------------------------------------------------------------------------
   3. HU-01.3A: Restablecer contraseña de forma directa
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_RestablecerContrasena
    @Telefono      VARCHAR(15),
    @IdVereda      INT = NULL,
    @NuevaClave    VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @Telefono = LTRIM(RTRIM(@Telefono));

        IF @Telefono = '' OR LTRIM(RTRIM(@NuevaClave)) = ''
        BEGIN
            THROW 50010, 'El teléfono y la nueva contraseña no pueden estar vacíos.', 1;
        END

        DECLARE @IdUsuario INT;

        SELECT @IdUsuario = IdUsuario
        FROM dbo.Usuarios
        WHERE Telefono = @Telefono
          AND Activo = 1
          AND (@IdVereda IS NULL OR IdVereda = @IdVereda);

        IF @IdUsuario IS NULL
        BEGIN
            THROW 50011, 'No se encontró una cuenta activa que coincida con los datos ingresados.', 1;
        END

        UPDATE dbo.Usuarios
        SET Clave = @NuevaClave
        WHERE IdUsuario = @IdUsuario;

        SELECT @IdUsuario AS IdUsuario, 'Contraseña actualizada correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   4. HU-01.4A: Consultar y editar perfil de productor + celulares secundarios
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerPerfilUsuario
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.IdUsuario,
        u.NombreCompleto,
        u.Telefono,
        u.Rol,
        u.IdVereda,
        v.Nombre AS NombreVereda,
        u.UbicacionPersonalizada,
        u.Activo,
        u.FechaRegistro
    FROM dbo.Usuarios u
    LEFT JOIN dbo.Veredas v ON u.IdVereda = v.IdVereda
    WHERE u.IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarPerfilUsuario
    @IdUsuario              INT,
    @NombreCompleto         VARCHAR(120),
    @Telefono               VARCHAR(15),
    @IdVereda               INT = NULL,
    @UbicacionPersonalizada VARCHAR(120) = NULL,
    @Activo                 BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @NombreCompleto = LTRIM(RTRIM(@NombreCompleto));
        SET @Telefono = LTRIM(RTRIM(@Telefono));
        SET @UbicacionPersonalizada = NULLIF(LTRIM(RTRIM(@UbicacionPersonalizada)), '');

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        BEGIN
            THROW 50020, 'El usuario no existe.', 1;
        END

        IF @NombreCompleto = '' OR @Telefono = ''
        BEGIN
            THROW 50021, 'El nombre completo y el teléfono son obligatorios.', 1;
        END

        IF LEN(@Telefono) < 10
        BEGIN
            THROW 50023, 'El número de celular debe tener al menos 10 dígitos.', 1;
        END

        IF EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE Telefono = @Telefono AND IdUsuario <> @IdUsuario
        )
        BEGIN
            THROW 50024, 'Ese número de celular ya pertenece a otro usuario registrado.', 1;
        END

        IF @IdVereda IS NULL AND @UbicacionPersonalizada IS NULL
        BEGIN
            THROW 50022, 'Debe indicar una vereda o ubicación.', 1;
        END

        UPDATE dbo.Usuarios
        SET NombreCompleto         = @NombreCompleto,
            Telefono               = @Telefono,
            IdVereda               = @IdVereda,
            UbicacionPersonalizada = @UbicacionPersonalizada,
            Activo                 = @Activo
        WHERE IdUsuario = @IdUsuario;

        SELECT @IdUsuario AS IdUsuario, 'Perfil actualizado correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GestionarTelefonoSecundario
    @Accion         VARCHAR(15), -- 'AGREGAR' o 'ELIMINAR'
    @IdUsuario      INT,
    @IdTelefono     INT = NULL,
    @NumeroTelefono VARCHAR(15) = NULL,
    @Etiqueta       VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @Accion = UPPER(LTRIM(RTRIM(@Accion)));
        SET @NumeroTelefono = NULLIF(LTRIM(RTRIM(@NumeroTelefono)), '');
        SET @Etiqueta = NULLIF(LTRIM(RTRIM(@Etiqueta)), '');

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario AND Activo = 1)
        BEGIN
            THROW 50025, 'Usuario no válido.', 1;
        END

        IF @Accion = 'AGREGAR'
        BEGIN
            IF @NumeroTelefono IS NULL OR LEN(@NumeroTelefono) < 10
            BEGIN
                THROW 50026, 'Ingrese un número celular válido.', 1;
            END

            IF EXISTS (
                SELECT 1 FROM dbo.TelefonosUsuario
                WHERE IdUsuario = @IdUsuario AND NumeroTelefono = @NumeroTelefono
            )
            BEGIN
                THROW 50027, 'Ese número secundario ya está registrado en tu perfil.', 1;
            END

            INSERT INTO dbo.TelefonosUsuario (IdUsuario, NumeroTelefono, Etiqueta)
            VALUES (@IdUsuario, @NumeroTelefono, @Etiqueta);

            SELECT SCOPE_IDENTITY() AS IdTelefono, 'Teléfono secundario agregado.' AS Mensaje;
        END
        ELSE IF @Accion = 'ELIMINAR'
        BEGIN
            DELETE FROM dbo.TelefonosUsuario
            WHERE IdTelefono = @IdTelefono AND IdUsuario = @IdUsuario;

            IF @@ROWCOUNT = 0
            BEGIN
                THROW 50028, 'No se encontró el teléfono secundario a eliminar.', 1;
            END

            SELECT @IdTelefono AS IdTelefono, 'Teléfono secundario eliminado.' AS Mensaje;
        END
        ELSE
        BEGIN
            THROW 50029, 'Acción no válida. Use AGREGAR o ELIMINAR.', 1;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   5. HU-02.1A: Crear oferta de cosecha
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_PublicarCosecha
    @IdUsuario              INT,
    @IdProducto             INT = NULL,
    @ProductoPersonalizado  VARCHAR(100) = NULL,
    @IdVereda               INT = NULL,
    @UbicacionPersonalizada VARCHAR(120) = NULL,
    @Cantidad               VARCHAR(60),
    @FechaDisponible        DATE,
    @Descripcion            VARCHAR(300) = NULL,
    @UrlFoto                VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @ProductoPersonalizado = NULLIF(LTRIM(RTRIM(@ProductoPersonalizado)), '');
        SET @UbicacionPersonalizada = NULLIF(LTRIM(RTRIM(@UbicacionPersonalizada)), '');
        SET @Cantidad = LTRIM(RTRIM(@Cantidad));
        SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), '');
        SET @UrlFoto = NULLIF(LTRIM(RTRIM(@UrlFoto)), '');

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario AND Activo = 1)
        BEGIN
            THROW 50030, 'El productor no existe o no está activo.', 1;
        END

        IF @IdProducto IS NULL AND @ProductoPersonalizado IS NULL
        BEGIN
            THROW 50031, 'Debe seleccionar un producto o escribir el nombre del cultivo.', 1;
        END

        IF @IdVereda IS NULL AND @UbicacionPersonalizada IS NULL
        BEGIN
            THROW 50032, 'Debe seleccionar una vereda o escribir una ubicación.', 1;
        END

        IF @Cantidad = ''
        BEGIN
            THROW 50033, 'Debe indicar la cantidad y unidad de medida (ej. 25 bultos).', 1;
        END

        INSERT INTO dbo.Cosechas (
            IdUsuario, IdProducto, ProductoPersonalizado,
            IdVereda, UbicacionPersonalizada, Cantidad,
            FechaDisponible, Descripcion, UrlFoto, Estado
        )
        VALUES (
            @IdUsuario, @IdProducto, @ProductoPersonalizado,
            @IdVereda, @UbicacionPersonalizada, @Cantidad,
            @FechaDisponible, @Descripcion, @UrlFoto, 'Disponible'
        );

        SELECT SCOPE_IDENTITY() AS IdCosecha, 'Cosecha publicada correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   6. HU-02.2A: Ver mis cosechas (aislado por productor)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ListarCosechasPorProductor
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.IdCosecha,
        c.IdUsuario,
        c.IdProducto,
        COALESCE(p.Nombre, c.ProductoPersonalizado) AS NombreProducto,
        CASE WHEN c.IdProducto IS NOT NULL THEN 0 ELSE 1 END AS EsProductoPersonalizado,
        c.IdVereda,
        COALESCE(v.Nombre, c.UbicacionPersonalizada) AS NombreUbicacion,
        CASE WHEN c.IdVereda IS NOT NULL THEN 0 ELSE 1 END AS EsUbicacionPersonalizada,
        c.Cantidad,
        c.FechaDisponible,
        c.Descripcion,
        c.UrlFoto,
        c.Estado,
        c.MotivoModeracion,
        c.FechaPublicacion,
        c.FechaActualizacion
    FROM dbo.Cosechas c
    LEFT JOIN dbo.Productos p ON c.IdProducto = p.IdProducto
    LEFT JOIN dbo.Veredas v ON c.IdVereda = v.IdVereda
    WHERE c.IdUsuario = @IdUsuario
      AND c.Estado <> 'Retirada'
    ORDER BY c.FechaPublicacion DESC;
END;
GO

/* ----------------------------------------------------------------------------
   7. HU-02.3A: Editar oferta de cosecha o cambiar estado (ej. a 'Vendida')
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ActualizarCosecha
    @IdCosecha              INT,
    @IdUsuario              INT,
    @IdProducto             INT = NULL,
    @ProductoPersonalizado  VARCHAR(100) = NULL,
    @IdVereda               INT = NULL,
    @UbicacionPersonalizada VARCHAR(120) = NULL,
    @Cantidad               VARCHAR(60),
    @FechaDisponible        DATE,
    @Descripcion            VARCHAR(300) = NULL,
    @UrlFoto                VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @ProductoPersonalizado = NULLIF(LTRIM(RTRIM(@ProductoPersonalizado)), '');
        SET @UbicacionPersonalizada = NULLIF(LTRIM(RTRIM(@UbicacionPersonalizada)), '');
        SET @Cantidad = LTRIM(RTRIM(@Cantidad));
        SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), '');
        SET @UrlFoto = NULLIF(LTRIM(RTRIM(@UrlFoto)), '');

        IF NOT EXISTS (SELECT 1 FROM dbo.Cosechas WHERE IdCosecha = @IdCosecha AND IdUsuario = @IdUsuario)
        BEGIN
            THROW 50040, 'No existe la publicación o no pertenece al usuario.', 1;
        END

        IF @IdProducto IS NULL AND @ProductoPersonalizado IS NULL
        BEGIN
            THROW 50041, 'Debe indicar un producto oficial o personalizado.', 1;
        END

        IF @IdVereda IS NULL AND @UbicacionPersonalizada IS NULL
        BEGIN
            THROW 50042, 'Debe indicar una vereda oficial o ubicación personalizada.', 1;
        END

        IF @Cantidad = ''
        BEGIN
            THROW 50043, 'La cantidad con unidad es obligatoria.', 1;
        END

        UPDATE dbo.Cosechas
        SET IdProducto             = @IdProducto,
            ProductoPersonalizado  = @ProductoPersonalizado,
            IdVereda               = @IdVereda,
            UbicacionPersonalizada = @UbicacionPersonalizada,
            Cantidad               = @Cantidad,
            FechaDisponible        = @FechaDisponible,
            Descripcion            = @Descripcion,
            UrlFoto                = COALESCE(@UrlFoto, UrlFoto),
            FechaActualizacion     = GETDATE()
        WHERE IdCosecha = @IdCosecha AND IdUsuario = @IdUsuario;

        SELECT @IdCosecha AS IdCosecha, 'Oferta actualizada correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CambiarEstadoCosecha
    @IdCosecha   INT,
    @IdUsuario   INT,
    @NuevoEstado VARCHAR(20) -- 'Disponible' o 'Vendida'
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @NuevoEstado = LTRIM(RTRIM(@NuevoEstado));

        IF @NuevoEstado NOT IN ('Disponible', 'Vendida')
        BEGIN
            THROW 50045, 'Estado no permitido. Solo puede marcar como Disponible o Vendida.', 1;
        END

        UPDATE dbo.Cosechas
        SET Estado             = @NuevoEstado,
            FechaActualizacion = GETDATE()
        WHERE IdCosecha = @IdCosecha
          AND IdUsuario = @IdUsuario
          AND Estado <> 'Retirada';

        IF @@ROWCOUNT = 0
        BEGIN
            THROW 50046, 'No se pudo actualizar el estado de la cosecha.', 1;
        END

        SELECT @IdCosecha AS IdCosecha, @NuevoEstado AS EstadoActual, 'Estado actualizado.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   8. HU-02.4A: Eliminar oferta de cosecha propia
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_EliminarCosecha
    @IdCosecha INT,
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.Cosechas
        WHERE IdCosecha = @IdCosecha AND IdUsuario = @IdUsuario;

        IF @@ROWCOUNT = 0
        BEGIN
            THROW 50050, 'No se encontró la cosecha o no tiene permiso para eliminarla.', 1;
        END

        SELECT @IdCosecha AS IdCosecha, 'Oferta eliminada correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   9. HU-03.1A: Listar cosechas disponibles con paginación y búsqueda/filtros
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ListarCosechasPaginadas
    @Pagina       INT = 1,
    @TamanoPagina INT = 9
AS
BEGIN
    SET NOCOUNT ON;

    IF @Pagina < 1 SET @Pagina = 1;
    IF @TamanoPagina < 1 SET @TamanoPagina = 9;

    DECLARE @TotalRegistros INT;
    DECLARE @TotalPaginas   INT;
    DECLARE @Offset         INT;

    SELECT @TotalRegistros = COUNT(*)
    FROM dbo.Cosechas
    WHERE Estado = 'Disponible';

    SET @TotalPaginas = CASE
        WHEN @TotalRegistros = 0 THEN 1
        ELSE CAST(CEILING(CAST(@TotalRegistros AS FLOAT) / @TamanoPagina) AS INT)
    END;

    IF @Pagina > @TotalPaginas
        SET @Pagina = @TotalPaginas;

    SET @Offset = (@Pagina - 1) * @TamanoPagina;

    SELECT
        @Pagina AS PaginaActual,
        @TamanoPagina AS TamanoPagina,
        @TotalRegistros AS TotalRegistros,
        @TotalPaginas AS TotalPaginas,
        CASE WHEN @Pagina > 1 THEN 1 ELSE 0 END AS TieneAnterior,
        CASE WHEN @Pagina < @TotalPaginas THEN 1 ELSE 0 END AS TieneSiguiente,
        CASE WHEN @Pagina > 1 THEN @Pagina - 1 ELSE NULL END AS PaginaAnterior,
        CASE WHEN @Pagina < @TotalPaginas THEN @Pagina + 1 ELSE NULL END AS PaginaSiguiente;

    SELECT
        c.IdCosecha,
        c.IdProducto,
        COALESCE(p.Nombre, c.ProductoPersonalizado) AS NombreProducto,
        c.IdVereda,
        COALESCE(v.Nombre, c.UbicacionPersonalizada) AS NombreUbicacion,
        c.Cantidad,
        c.FechaDisponible,
        c.Descripcion,
        c.UrlFoto,
        u.NombreCompleto AS NombreProductor
    FROM dbo.Cosechas c
    INNER JOIN dbo.Usuarios u ON c.IdUsuario = u.IdUsuario
    LEFT JOIN dbo.Productos p ON c.IdProducto = p.IdProducto
    LEFT JOIN dbo.Veredas v ON c.IdVereda = v.IdVereda
    WHERE c.Estado = 'Disponible'
    ORDER BY c.FechaDisponible ASC, c.IdCosecha DESC
    OFFSET @Offset ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BuscarCosechasCatalogo
    @TextoBusqueda  VARCHAR(120) = NULL,
    @IdProducto     INT = NULL,
    @TextoProducto  VARCHAR(100) = NULL,
    @IdVereda       INT = NULL,
    @TextoUbicacion VARCHAR(120) = NULL,
    @Pagina         INT = 1,
    @TamanoPagina   INT = 9
AS
BEGIN
    SET NOCOUNT ON;

    IF @Pagina < 1 SET @Pagina = 1;
    IF @TamanoPagina < 1 SET @TamanoPagina = 9;

    SET @TextoBusqueda = NULLIF(LTRIM(RTRIM(@TextoBusqueda)), '');
    SET @TextoProducto = NULLIF(LTRIM(RTRIM(@TextoProducto)), '');
    SET @TextoUbicacion = NULLIF(LTRIM(RTRIM(@TextoUbicacion)), '');

    ;WITH CosechasFiltradas AS (
        SELECT
            c.IdCosecha,
            c.IdProducto,
            COALESCE(p.Nombre, c.ProductoPersonalizado) AS NombreProducto,
            c.ProductoPersonalizado,
            c.IdVereda,
            COALESCE(v.Nombre, c.UbicacionPersonalizada) AS NombreUbicacion,
            c.UbicacionPersonalizada,
            c.Cantidad,
            c.FechaDisponible,
            c.Descripcion,
            c.UrlFoto,
            u.NombreCompleto AS NombreProductor
        FROM dbo.Cosechas c
        INNER JOIN dbo.Usuarios u ON c.IdUsuario = u.IdUsuario AND u.Activo = 1
        LEFT JOIN dbo.Productos p ON c.IdProducto = p.IdProducto
        LEFT JOIN dbo.Veredas v ON c.IdVereda = v.IdVereda
        WHERE c.Estado = 'Disponible'
          AND (
              (@IdProducto IS NULL AND @TextoProducto IS NULL)
              OR (@IdProducto IS NOT NULL AND c.IdProducto = @IdProducto)
              OR (
                  @TextoProducto IS NOT NULL
                  AND (
                      COALESCE(p.Nombre, '') LIKE '%' + @TextoProducto + '%'
                      OR COALESCE(c.ProductoPersonalizado, '') LIKE '%' + @TextoProducto + '%'
                  )
              )
          )
          AND (
              (@IdVereda IS NULL AND @TextoUbicacion IS NULL)
              OR (@IdVereda IS NOT NULL AND c.IdVereda = @IdVereda)
              OR (
                  @TextoUbicacion IS NOT NULL
                  AND (
                      COALESCE(v.Nombre, '') LIKE '%' + @TextoUbicacion + '%'
                      OR COALESCE(c.UbicacionPersonalizada, '') LIKE '%' + @TextoUbicacion + '%'
                  )
              )
          )
          AND (
              @TextoBusqueda IS NULL
              OR COALESCE(p.Nombre, '') LIKE '%' + @TextoBusqueda + '%'
              OR COALESCE(c.ProductoPersonalizado, '') LIKE '%' + @TextoBusqueda + '%'
              OR COALESCE(v.Nombre, '') LIKE '%' + @TextoBusqueda + '%'
              OR COALESCE(c.UbicacionPersonalizada, '') LIKE '%' + @TextoBusqueda + '%'
              OR COALESCE(c.Descripcion, '') LIKE '%' + @TextoBusqueda + '%'
          )
    ),
    ConteoTotal AS (
        SELECT COUNT(*) AS TotalRegistros FROM CosechasFiltradas
    )
    SELECT
        cf.IdCosecha,
        cf.IdProducto,
        cf.NombreProducto,
        cf.IdVereda,
        cf.NombreUbicacion,
        cf.Cantidad,
        cf.FechaDisponible,
        cf.Descripcion,
        cf.UrlFoto,
        cf.NombreProductor,
        ct.TotalRegistros,
        @Pagina AS PaginaActual,
        CASE
            WHEN ct.TotalRegistros = 0 THEN 1
            ELSE CAST(CEILING(CAST(ct.TotalRegistros AS FLOAT) / @TamanoPagina) AS INT)
        END AS TotalPaginas
    FROM CosechasFiltradas cf
    CROSS JOIN ConteoTotal ct
    ORDER BY cf.FechaDisponible ASC, cf.IdCosecha DESC
    OFFSET ((@Pagina - 1) * @TamanoPagina) ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END;
GO

/* ----------------------------------------------------------------------------
   10. HU-03.2A: Ver detalle de cosecha y teléfonos de contacto del productor
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerDetalleCosecha
    @IdCosecha INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.IdCosecha,
        c.IdUsuario,
        c.IdProducto,
        COALESCE(p.Nombre, c.ProductoPersonalizado) AS NombreProducto,
        c.IdVereda,
        COALESCE(v.Nombre, c.UbicacionPersonalizada) AS NombreUbicacion,
        c.Cantidad,
        c.FechaDisponible,
        c.Descripcion,
        c.UrlFoto,
        c.Estado,
        c.FechaPublicacion,
        u.NombreCompleto AS NombreProductor,
        u.Telefono AS TelefonoPrincipal
    FROM dbo.Cosechas c
    INNER JOIN dbo.Usuarios u ON c.IdUsuario = u.IdUsuario
    LEFT JOIN dbo.Productos p ON c.IdProducto = p.IdProducto
    LEFT JOIN dbo.Veredas v ON c.IdVereda = v.IdVereda
    WHERE c.IdCosecha = @IdCosecha;

    SELECT
        t.IdTelefono,
        t.NumeroTelefono,
        t.Etiqueta
    FROM dbo.TelefonosUsuario t
    INNER JOIN dbo.Cosechas c ON t.IdUsuario = c.IdUsuario
    WHERE c.IdCosecha = @IdCosecha;
END;
GO

/* ----------------------------------------------------------------------------
   11. HU-04.1A: Gestionar veredas y productos oficiales (Administrador)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_GestionarVereda
    @Accion   VARCHAR(15), -- 'LISTAR', 'CREAR', 'EDITAR', 'ESTADO'
    @IdVereda INT = NULL,
    @Nombre   VARCHAR(100) = NULL,
    @Activa   BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @Accion = UPPER(LTRIM(RTRIM(@Accion)));
        SET @Nombre = NULLIF(LTRIM(RTRIM(@Nombre)), '');

        IF @Accion = 'LISTAR'
        BEGIN
            SELECT IdVereda, Nombre, Activa
            FROM dbo.Veredas
            ORDER BY Nombre ASC;
        END
        ELSE IF @Accion = 'CREAR'
        BEGIN
            IF @Nombre IS NULL THROW 50060, 'El nombre de la vereda es obligatorio.', 1;
            INSERT INTO dbo.Veredas (Nombre, Activa) VALUES (@Nombre, @Activa);
            SELECT SCOPE_IDENTITY() AS IdVereda, 'Vereda creada.' AS Mensaje;
        END
        ELSE IF @Accion = 'EDITAR'
        BEGIN
            IF @IdVereda IS NULL OR @Nombre IS NULL THROW 50061, 'Id y nombre de vereda son obligatorios.', 1;
            UPDATE dbo.Veredas SET Nombre = @Nombre WHERE IdVereda = @IdVereda;
            IF @@ROWCOUNT = 0 THROW 50062, 'Vereda no encontrada.', 1;
            SELECT @IdVereda AS IdVereda, 'Vereda actualizada.' AS Mensaje;
        END
        ELSE IF @Accion = 'ESTADO'
        BEGIN
            IF @IdVereda IS NULL THROW 50063, 'Id de vereda obligatorio.', 1;
            UPDATE dbo.Veredas SET Activa = @Activa WHERE IdVereda = @IdVereda;
            IF @@ROWCOUNT = 0 THROW 50064, 'Vereda no encontrada.', 1;
            SELECT @IdVereda AS IdVereda, @Activa AS Activa, 'Estado de vereda actualizado.' AS Mensaje;
        END
        ELSE
        BEGIN
            THROW 50065, 'Acción no válida en sp_GestionarVereda.', 1;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GestionarProducto
    @Accion     VARCHAR(15), -- 'LISTAR', 'CREAR', 'EDITAR', 'ESTADO'
    @IdProducto INT = NULL,
    @Nombre     VARCHAR(100) = NULL,
    @Activo     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @Accion = UPPER(LTRIM(RTRIM(@Accion)));
        SET @Nombre = NULLIF(LTRIM(RTRIM(@Nombre)), '');

        IF @Accion = 'LISTAR'
        BEGIN
            SELECT IdProducto, Nombre, Activo
            FROM dbo.Productos
            ORDER BY Nombre ASC;
        END
        ELSE IF @Accion = 'CREAR'
        BEGIN
            IF @Nombre IS NULL THROW 50070, 'El nombre del producto es obligatorio.', 1;
            INSERT INTO dbo.Productos (Nombre, Activo) VALUES (@Nombre, @Activo);
            SELECT SCOPE_IDENTITY() AS IdProducto, 'Producto creado.' AS Mensaje;
        END
        ELSE IF @Accion = 'EDITAR'
        BEGIN
            IF @IdProducto IS NULL OR @Nombre IS NULL THROW 50071, 'Id y nombre de producto son obligatorios.', 1;
            UPDATE dbo.Productos SET Nombre = @Nombre WHERE IdProducto = @IdProducto;
            IF @@ROWCOUNT = 0 THROW 50072, 'Producto no encontrado.', 1;
            SELECT @IdProducto AS IdProducto, 'Producto actualizado.' AS Mensaje;
        END
        ELSE IF @Accion = 'ESTADO'
        BEGIN
            IF @IdProducto IS NULL THROW 50073, 'Id de producto obligatorio.', 1;
            UPDATE dbo.Productos SET Activo = @Activo WHERE IdProducto = @IdProducto;
            IF @@ROWCOUNT = 0 THROW 50074, 'Producto no encontrado.', 1;
            SELECT @IdProducto AS IdProducto, @Activo AS Activo, 'Estado de producto actualizado.' AS Mensaje;
        END
        ELSE
        BEGIN
            THROW 50075, 'Acción no válida en sp_GestionarProducto.', 1;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   12. HU-04.2A: Listar cosechas y moderar publicaciones (Administrador)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ListarCosechasAdmin
    @Estado VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Estado = NULLIF(LTRIM(RTRIM(@Estado)), '');

    SELECT
        c.IdCosecha,
        c.IdUsuario,
        u.NombreCompleto AS NombreProductor,
        u.Telefono AS TelefonoProductor,
        c.IdProducto,
        COALESCE(p.Nombre, c.ProductoPersonalizado) AS NombreProducto,
        c.IdVereda,
        COALESCE(v.Nombre, c.UbicacionPersonalizada) AS NombreUbicacion,
        c.Cantidad,
        c.FechaDisponible,
        c.Descripcion,
        c.Estado,
        c.MotivoModeracion,
        c.FechaModeracion,
        c.FechaPublicacion,
        c.FechaActualizacion
    FROM dbo.Cosechas c
    INNER JOIN dbo.Usuarios u ON c.IdUsuario = u.IdUsuario
    LEFT JOIN dbo.Productos p ON c.IdProducto = p.IdProducto
    LEFT JOIN dbo.Veredas v ON c.IdVereda = v.IdVereda
    WHERE (@Estado IS NULL OR c.Estado = @Estado)
    ORDER BY c.FechaPublicacion DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ModerarCosechaAdmin
    @IdCosecha   INT,
    @NuevoEstado VARCHAR(20) = 'Retirada', -- 'Retirada', 'Disponible', 'Vendida'
    @Motivo      VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SET @NuevoEstado = LTRIM(RTRIM(@NuevoEstado));
        SET @Motivo = NULLIF(LTRIM(RTRIM(@Motivo)), '');

        IF @NuevoEstado NOT IN ('Retirada', 'Disponible', 'Vendida')
        BEGIN
            THROW 50081, 'Estado no válido para moderación.', 1;
        END

        UPDATE dbo.Cosechas
        SET Estado             = @NuevoEstado,
            MotivoModeracion   = @Motivo,
            FechaModeracion    = GETDATE(),
            FechaActualizacion = GETDATE()
        WHERE IdCosecha = @IdCosecha;

        IF @@ROWCOUNT = 0
        BEGIN
            THROW 50080, 'No se encontró la cosecha a moderar.', 1;
        END

        SELECT
            @IdCosecha AS IdCosecha,
            @NuevoEstado AS EstadoActual,
            @Motivo AS MotivoModeracion,
            'Publicación moderada correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO
