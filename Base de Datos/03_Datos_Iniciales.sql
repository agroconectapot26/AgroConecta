USE AgroConectaDB;
GO

/* ----------------------------------------------------------------------------
   DATOS SEMILLA INICIALES (CATÁLOGOS BASE Y CULTIVOS)
   ---------------------------------------------------------------------------- */
INSERT INTO dbo.Veredas (Nombre, Activa)
SELECT v.Nombre, 1
FROM (VALUES
    ('Santa Rosa'),
    ('Cuaspud Núcleo'),
    ('Yamuesquer'),
    ('San Antonio'),
    ('San Pedro'),
    ('Cárdenas')
) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Veredas WHERE Nombre = v.Nombre);
GO

INSERT INTO dbo.Productos (Nombre, Activo)
SELECT p.Nombre, 1
FROM (VALUES
    ('Papa Capira'),
    ('Papa Criolla'),
    ('Alverja Verde'),
    ('Zanahoria'),
    ('Cebolla'),
    ('Arracacha')
) AS p(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Productos WHERE Nombre = p.Nombre);
GO
