USE Ejercicio_Datos;
GO

IF OBJECT_ID('Contactos', 'U') IS NOT NULL
    DROP TABLE Contactos;
GO

CREATE TABLE Contactos (
    IdContacto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(100) NOT NULL,
    Telefono   VARCHAR(20) NULL,
    Email      VARCHAR(150) NULL
);
GO


IF EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Contactos_Email'
      AND object_id = OBJECT_ID('Contactos')
)
BEGIN
    DROP INDEX IX_Contactos_Email ON Contactos;
END
GO

CREATE UNIQUE INDEX IX_Contactos_Email
ON Contactos(Email)
WHERE Email IS NOT NULL
GO