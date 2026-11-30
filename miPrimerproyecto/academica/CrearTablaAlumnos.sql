-- Ejecutar sobre la base de datos MDF que utiliza el proyecto academica.
-- No elimina ni modifica filas existentes.
IF OBJECT_ID(N'dbo.alumnos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.alumnos
    (
        idAlumno INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        codigo NVARCHAR(25) NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        direccion NVARCHAR(120) NULL,
        telefono NVARCHAR(20) NULL,
        email NVARCHAR(120) NULL
    );
END;
GO

SELECT idAlumno, codigo, nombre, direccion, telefono, email
FROM dbo.alumnos
ORDER BY idAlumno;
