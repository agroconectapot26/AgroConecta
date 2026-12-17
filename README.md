# AgroConecta

Plataforma web para la gestión, visibilidad y comercialización directa de cosechas agrícolas en el municipio de **Potosí, Nariño**, desarrollada como proyecto productivo de la etapa práctica del programa **Técnico en Procesamiento de Pruebas de Software (SENA – Ficha 3335997)**.

---

## 1. Contexto del Proyecto

En zonas rurales como Potosí, Nariño, los pequeños agricultores suelen enfrentar dificultades para dar a conocer sus cosechas a tiempo y conectar directamente con compradores sin depender de intermediarios informales. **AgroConecta** busca facilitar la publicación anticipada de ofertas agrícolas y la consulta de productos disponibles con contacto directo por teléfono o WhatsApp, manteniendo un enfoque sencillo y liviano para redes móviles.

Desde el enfoque de aseguramiento de calidad (**QA / Testing**), el proyecto sirve como sistema bajo prueba para validar reglas de negocio, seguridad, acceso por roles, respuestas HTTP y criterios de aceptación en cada fase de construcción.

---

## 2. Alcance General

### Qué incluye el proyecto

- Registro de productores, inicio de sesión con tokens JWT, recuperación de contraseña con código temporal y edición de perfil (incluyendo teléfonos secundarios y cambio de clave).
- Publicación, consulta propia, edición, cambio de estado (_Disponible_ / _Vendida_) y eliminación de ofertas de cosecha con carga de fotografía.
- Catálogo público con paginación y filtros (por vereda, producto o ubicación) pensado para bajo consumo de datos, además de la vista de detalle con teléfonos de contacto.
- Consulta pública de catálogos maestros (veredas y productos) y funciones administrativas restringidas por rol para gestionar catálogos y moderar publicaciones.

### Qué queda fuera del alcance

- Pasarelas de pago en línea, chat interno dentro de la plataforma, seguimiento logístico con GPS en tiempo real y aplicaciones nativas pesadas.

---

## 3. Estado Actual (Base de Datos y Backend)

- **Base de Datos (SQL Server — `AgroConectaDB`):** diseñada e implementada con tablas, restricciones, índices, catálogos iniciales y procedimientos almacenados para usuarios, teléfonos secundarios, cosechas, catálogos maestros y moderación.
- **Backend / API REST (.NET 10 — `AgroConecta.API`):** construido y validado con controladores, servicios, repositorios y DTOs conectados a SQL Server, cifrado de contraseñas, autenticación JWT, control de rol `Administrador`, validación de autoría sobre cosechas y manejo de archivos de imagen en `wwwroot/uploads/cosechas/`.
- **Pruebas de API (Fase 2 — Postman):** colección organizada por módulos para verificar casos positivos, errores controlados, permisos y estados HTTP.
- **Pendiente para siguientes etapas:** interfaz web en React (Frontend) y pruebas integrales / validación final con usuarios.

---

## 4. Estructura del Repositorio

```text
AgroConecta/
├── AgroConecta.API/       # Proyecto API REST en .NET 10 (Controllers, Services, Repositories, Models/Dtos, wwwroot)
├── Base de Datos/         # Scripts de creación de base de datos, tablas y procedimientos almacenados en SQL Server
├── Pruebas/               # Colección JSON de pruebas en Postman (Fase 2 - Backend)
├── .gitignore             # Reglas para excluir bin/, obj/, archivos locales y temporales
└── README.md              # Documentación general del repositorio

```

## 5. Requisitos Previos

- **SQL Server** (versión 2019 o superior) para restaurar la base de datos `AgroConectaDB`.
- **.NET 10 SDK** para compilar y ejecutar el proyecto `AgroConecta.API`.
- **Postman** para importar la colección de pruebas y ejecutar los casos de prueba del backend.
- **Visual Studio 2022** (o superior) para abrir y depurar el proyecto .NET.
- **Node.js y npm** para futuras etapas de desarrollo del frontend en React.
- **Git** para clonar el repositorio y gestionar versiones.
- **Navegador web moderno** (Chrome, Firefox, Edge) para acceder a la interfaz web cuando esté disponible.

## 6. Instalación y Configuración

Paso 1: Configurar la base de datos en SQL Server. Abre SQL Server Management Studio (SSMS) y conéctate a tu instancia local de SQL Server.

Ejecuta los scripts ubicados en la carpeta Base de Datos/ en orden (creación de AgroConectaDB, tablas/catálogos y procedimientos almacenados).

Paso 2: Configurar y arrancar el API en .NET 10. Revisa AgroConecta.API/appsettings.json y ajusta ConnectionStrings:DefaultConnection con el nombre de tu servidor/instancia de SQL Server y AgroConectaDB, así como la configuración de Jwt.

Abre una terminal en la carpeta del proyecto API y ejecuta:

```bash
dotnet restore
dotnet run
```

Verifica en consola la URL local en la que queda escuchando el servicio (por ejemplo, http://localhost:5023).

## 7. Cómo Probar el API en Postman

Asegúrate de tener el servidor .NET 10 ejecutándose y AgroConectaDB creada.

Importa en Postman el archivo JSON de pruebas de la carpeta PruebasPostman/.

Configura la variable baseUrl con la dirección local del API (por ejemplo, http://localhost:5023) y, cuando inicies sesión, guarda el token JWT recibido para enviarlo en el encabezado Authorization: Bearer <token> en las rutas protegidas.

Ejecuta las peticiones por módulo (Autenticación y Perfil, Cosechas, Catálogo Público, Catálogos y Administración) comprobando los códigos de estado HTTP (200, 201, 400, 401, 403, 404) y los mensajes de respuesta.

## 8. Próximos Pasos

<!-- Frontend y sus pruebas -->

- Desarrollar la interfaz web en React para permitir a los usuarios interactuar con el sistema de manera visual y amigable.
- Implementar pruebas integrales de extremo a extremo (E2E) para validar la funcionalidad completa del sistema desde el frontend hasta el backend.

## Autor

Santiago Alejandro Coral Ruano

Técnico en Procesamiento de Pruebas de Software
