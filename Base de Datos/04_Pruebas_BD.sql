-- HU-01.1A — Registro de productor 

USE AgroConectaDB;
GO

-- 1. Registro válido de productor (vereda oficial IdVereda = 1: Santa Rosa)
EXEC dbo.sp_RegistrarUsuario
    @NombreCompleto = 'Luis Alberto Chamorro',
    @Telefono = '3145829012',
    @Clave = 'hash_luis_2026_abc',
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL;

-- 2. Registro válido con ubicación personalizada (IdVereda = NULL)
EXEC dbo.sp_RegistrarUsuario
    @NombreCompleto = 'María Elena Cabrera',
    @Telefono = '3126491830',
    @Clave = 'hash_maria_2026_xyz',
    @IdVereda = NULL,
    @UbicacionPersonalizada = 'Sector El Mirador - Vía Ipiales';

-- 3. Intento de registrar dos cuentas con el mismo número de teléfono celular
EXEC dbo.sp_RegistrarUsuario
    @NombreCompleto = 'Usuario Duplicado',
    @Telefono = '3145829012',
    @Clave = 'hash_dup_2026',
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL;

-- 4. Intento con campo obligatorio vacío
EXEC dbo.sp_RegistrarUsuario
    @NombreCompleto = '',
    @Telefono = '3115678901',
    @Clave = 'hash_vacio_2026',
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL;

-- Verificar
USE AgroConectaDB;
GO

SELECT
    IdUsuario,
    NombreCompleto,
    Telefono,
    Clave,
    Rol,
    IdVereda,
    UbicacionPersonalizada,
    Activo,
    FechaRegistro
FROM dbo.Usuarios;
GO

-- HU-01.2A — Inicio de sesión 

USE AgroConectaDB;
GO

-- 1. Consulta de credenciales a partir del teléfono registrado
EXEC dbo.sp_IniciarSesion @Telefono = '3145829012';

-- 2. Consulta con un teléfono no registrado
EXEC dbo.sp_IniciarSesion @Telefono = '3000000000';

-- HU-01.3A — Recuperar contraseña 

USE AgroConectaDB;
GO

-- 1. Restablecimiento directo válido con teléfono y vereda registrados
EXEC dbo.sp_RestablecerContrasena
    @Telefono = '3145829012',
    @IdVereda = 1,
    @NuevaClave = 'hash_luis_nueva_clave_2026';

-- 2. Intento con vereda no coincidente
EXEC dbo.sp_RestablecerContrasena
    @Telefono = '3145829012',
    @IdVereda = 30,
    @NuevaClave = 'hash_invalido';

-- 3. Intento con nueva contraseña vacía
EXEC dbo.sp_RestablecerContrasena
    @Telefono = '3145829012',
    @IdVereda = 1,
    @NuevaClave = '';

-- HU-01.4A — Editar perfil de productor 

USE AgroConectaDB;
GO

-- 1. Consultar datos actuales del perfil antes de modificar
EXEC dbo.sp_ObtenerPerfilUsuario @IdUsuario = 1;

-- 2. Actualizar datos del perfil incluyendo teléfono principal manteniendo intacto IdUsuario = 1
EXEC dbo.sp_ActualizarPerfilUsuario
    @IdUsuario = 1,
    @NombreCompleto = 'Luis Alberto Chamorro P.',
    @Telefono = '3145829099',
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL,
    @Activo = 1;

-- 3. Intentar cambiar el celular por uno que ya pertenece a otro usuario (IdUsuario = 2)
EXEC dbo.sp_ActualizarPerfilUsuario
    @IdUsuario = 1,
    @NombreCompleto = 'Luis Alberto Chamorro P.',
    @Telefono = '3126491830',
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL,
    @Activo = 1;

-- 4. Agregar un teléfono secundario aparte en TelefonosUsuario
EXEC dbo.sp_GestionarTelefonoSecundario
    @Accion = 'AGREGAR',
    @IdUsuario = 1,
    @IdTelefono = NULL,
    @NumeroTelefono = '3157890123',
    @Etiqueta = 'WhatsApp familiar';

-- HU-02.1A — Crear oferta de cosecha 

USE AgroConectaDB;
GO

-- 1. Crear oferta con producto oficial (IdProducto = 1: Papa Capira) y vereda oficial
EXEC dbo.sp_PublicarCosecha
    @IdUsuario = 1,
    @IdProducto = 1,
    @ProductoPersonalizado = NULL,
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL,
    @Cantidad = '25 bultos',
    @FechaDisponible = '2026-12-10',
    @Descripcion = 'Papa recién arrancada, seleccionada en finca',
    @UrlFoto = '/img/papa_pastusa_1.jpg';

-- 2. Crear oferta con cultivo personalizado y ubicación personalizada
EXEC dbo.sp_PublicarCosecha
    @IdUsuario = 2,
    @IdProducto = NULL,
    @ProductoPersonalizado = 'Lechuga Crespa Orgánica',
    @IdVereda = NULL,
    @UbicacionPersonalizada = 'Sector El Mirador - Vía Ipiales',
    @Cantidad = '120 unidades',
    @FechaDisponible = '2026-12-12',
    @Descripcion = 'Lechuga fresca lista para entrega en carretera veredal',
    @UrlFoto = '/img/lechuga_1.jpg';

-- 3. Verificar registros insertados, estado 'Disponible', FechaPublicacion e integridad
SELECT IdCosecha, IdUsuario, IdProducto, ProductoPersonalizado, IdVereda,
       UbicacionPersonalizada, Cantidad, FechaDisponible, Estado, FechaPublicacion
FROM dbo.Cosechas
ORDER BY IdCosecha ASC;


-- HU-02.2A — Ver mis cosechas 

USE AgroConectaDB;
GO

-- Consultar únicamente las cosechas del productor 1 ordenadas por fecha más reciente
EXEC dbo.sp_ListarCosechasPorProductor @IdUsuario = 1;


-- HU-02.3A — Editar oferta de cosecha 

USE AgroConectaDB;
GO

-- 1. Actualizar campos de la cosecha propia sin enviar nueva foto (@UrlFoto = NULL)
EXEC dbo.sp_ActualizarCosecha
    @IdCosecha = 1,
    @IdUsuario = 1,
    @IdProducto = 1,
    @ProductoPersonalizado = NULL,
    @IdVereda = 1,
    @UbicacionPersonalizada = NULL,
    @Cantidad = '20 bultos',
    @FechaDisponible = '2026-12-11',
    @Descripcion = 'Lote actualizado: 20 bultos disponibles en finca',
    @UrlFoto = NULL;

-- 2. Cambiar estado a 'Vendida' (o 'Disponible')
EXEC dbo.sp_CambiarEstadoCosecha
    @IdCosecha = 1,
    @IdUsuario = 1,
    @NuevoEstado = 'Vendida';

-- 3. Verificar conservación de UrlFoto, nuevo estado y FechaActualizacion registrada
SELECT IdCosecha, Cantidad, UrlFoto, Estado, FechaPublicacion, FechaActualizacion
FROM dbo.Cosechas
WHERE IdCosecha = 1;


-- HU-02.4A — Eliminar oferta de cosecha 

USE AgroConectaDB;
GO

-- 1. Crear una oferta temporal para probar eliminación
EXEC dbo.sp_PublicarCosecha
    @IdUsuario = 1, @IdProducto = 3, @ProductoPersonalizado = NULL,
    @IdVereda = 1, @UbicacionPersonalizada = NULL,
    @Cantidad = '10 bultos', @FechaDisponible = '2026-12-15',
    @Descripcion = 'Alverja verde de prueba para eliminar', @UrlFoto = NULL;

-- 2. Intentar eliminar con usuario incorrecto (debe bloquear)
EXEC dbo.sp_EliminarCosecha @IdCosecha = 3, @IdUsuario = 2;

-- 3. Eliminar oferta validando que corresponda al productor dueño (IdUsuario = 1)
EXEC dbo.sp_EliminarCosecha @IdCosecha = 3, @IdUsuario = 1;

-- 4. Verificar que ya no aparece en 'Mis cosechas' ni en el catálogo público
EXEC dbo.sp_ListarCosechasPorProductor @IdUsuario = 1;
EXEC dbo.sp_ListarCosechasPaginadas @Pagina = 1, @TamanoPagina = 10;


-- HU-03.1A — Listar cosechas con paginación y filtros 

USE AgroConectaDB;
GO

-- Volver a dejar disponible la cosecha 1 para validar paginación y filtros
EXEC dbo.sp_CambiarEstadoCosecha @IdCosecha = 1, @IdUsuario = 1, @NuevoEstado = 'Disponible';

-- 1. Listar cosechas disponibles paginadas con metadatos y total de registros
EXEC dbo.sp_ListarCosechasPaginadas @Pagina = 1, @TamanoPagina = 2;

-- 2. Consultar con filtros híbridos (por producto personalizado o texto en ubicación/descripción)
EXEC dbo.sp_BuscarCosechasCatalogo
    @TextoBusqueda = 'Lechuga',
    @IdProducto = NULL,
    @TextoProducto = NULL,
    @IdVereda = NULL,
    @TextoUbicacion = 'Mirador',
    @Pagina = 1,
    @TamanoPagina = 10;


-- HU-03.2A — Ver detalle de cosecha 

USE AgroConectaDB;
GO

-- 1. Consultar detalle de una cosecha existente
EXEC dbo.sp_ObtenerDetalleCosecha @IdCosecha = 1;

-- 2. Consultar detalle con un identificador inexistente
EXEC dbo.sp_ObtenerDetalleCosecha @IdCosecha = 99999;


-- HU-04.1A — Gestionar veredas y productos 

USE AgroConectaDB;
GO

-- 1. Listar veredas y productos cargados
EXEC dbo.sp_GestionarVereda @Accion = 'LISTAR';
EXEC dbo.sp_GestionarProducto @Accion = 'LISTAR';

-- 2. Agregar un producto y cambiar estado (activar/desactivar) sin afectar publicaciones históricas
EXEC dbo.sp_GestionarProducto @Accion = 'CREAR', @IdProducto = NULL, @Nombre = 'Fresa', @Activo = 1;
EXEC dbo.sp_GestionarProducto @Accion = 'ESTADO', @IdProducto = 1, @Nombre = NULL, @Activo = 0;

-- 3. Verificar que la cosecha histórica vinculada a IdProducto = 1 sigue intacta
EXEC dbo.sp_ObtenerDetalleCosecha @IdCosecha = 1;


-- HU-04.2A — Moderar publicaciones 

USE AgroConectaDB;
GO

-- 1. Consultar todas las cosechas desde el procedimiento administrativo
EXEC dbo.sp_ListarCosechasAdmin @Estado = NULL;

-- 2. Moderar una publicación cambiando su estado a 'Retirada' y registrando el motivo
EXEC dbo.sp_ModerarCosechaAdmin
    @IdCosecha = 2,
    @NuevoEstado = 'Retirada',
    @Motivo = 'Publicación retirada por información incompleta en la fotografía del cultivo.';

-- 3. Verificar registro de MotivoModeracion/FechaModeracion y ocultación en catálogo y productor
EXEC dbo.sp_ListarCosechasAdmin @Estado = 'Retirada';
EXEC dbo.sp_ListarCosechasPaginadas @Pagina = 1, @TamanoPagina = 10;
EXEC dbo.sp_ListarCosechasPorProductor @IdUsuario = 2;
