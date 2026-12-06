IF DB_ID(N'db_webacademica') IS NULL
    CREATE DATABASE db_webacademica;
GO
USE db_webacademica;
GO
IF OBJECT_ID(N'dbo.Alumnos', N'U') IS NULL
CREATE TABLE dbo.Alumnos (
 idAlumno INT IDENTITY PRIMARY KEY,
 codigo NVARCHAR(25) NOT NULL,
 nombre NVARCHAR(100) NOT NULL,
 direccion NVARCHAR(200) NOT NULL,
 telefono NVARCHAR(25) NOT NULL,
 email NVARCHAR(150) NOT NULL
);
IF OBJECT_ID(N'dbo.Docentes', N'U') IS NULL
CREATE TABLE dbo.Docentes (
 idDocente INT IDENTITY PRIMARY KEY,
 codigo NVARCHAR(25) NOT NULL,
 nombre NVARCHAR(100) NOT NULL,
 direccion NVARCHAR(200) NOT NULL,
 telefono NVARCHAR(25) NOT NULL,
 email NVARCHAR(150) NOT NULL,
 escalafon NVARCHAR(50) NOT NULL
);
IF OBJECT_ID(N'dbo.Materias', N'U') IS NULL
CREATE TABLE dbo.Materias (
 idMateria INT IDENTITY PRIMARY KEY,
 codigo INT NOT NULL,
 nombre NVARCHAR(100) NOT NULL,
 uv INT NOT NULL CHECK (uv > 0)
);
IF OBJECT_ID(N'dbo.Periodos', N'U') IS NULL
CREATE TABLE dbo.Periodos (
 idPeriodo INT IDENTITY PRIMARY KEY,
 fecha DATETIME2 NOT NULL,
 periodo NVARCHAR(100) NOT NULL
);
IF OBJECT_ID(N'dbo.Matriculas', N'U') IS NULL
CREATE TABLE dbo.Matriculas (
 idMatricula INT IDENTITY PRIMARY KEY,
 idAlumno INT NOT NULL,
 idPeriodo INT NOT NULL,
 fecha DATETIME2 NOT NULL,
 CONSTRAINT FK_Matriculas_Alumnos FOREIGN KEY (idAlumno) REFERENCES dbo.Alumnos(idAlumno),
 CONSTRAINT FK_Matriculas_Periodos FOREIGN KEY (idPeriodo) REFERENCES dbo.Periodos(idPeriodo),
 CONSTRAINT UQ_Matriculas_Alumno_Periodo UNIQUE (idAlumno,idPeriodo)
);
GO
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME;
GO
