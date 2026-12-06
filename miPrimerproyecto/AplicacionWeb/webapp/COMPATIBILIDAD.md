# Compatibilidad y pruebas

El proyecto web original requiere .NET 10 y un IDE compatible. Visual Studio 2019 no admite ese framework. No se recomienda degradarlo a .NET Core 3.1 o .NET 5, que ya no reciben soporte.

## Ejecutar en Windows

1. Instalar el SDK .NET 10 y SQL Server Express LocalDB.
2. Ejecutar BaseDatos/Preparar.sql en la instancia (localdb)\\MSSQLLocalDB mediante una herramienta SQL. Revisar el esquema si la base de datos ya existe.
3. Desde la carpeta webapp ejecutar `dotnet restore`, `dotnet build` y `dotnet run`.
4. Abrir la URL local indicada por la consola.

## Pruebas manuales

- Crear alumno y período de prueba; comprobar consulta y modificación.
- Crear matrícula con ambos registros; comprobar búsqueda y rechazo de duplicados.
- Eliminar la matrícula y después los registros de prueba.
- Comprobar materias y docentes.

Los formularios de escritorio se abren por separado desde sus soluciones. No se ha certificado la compilación ni la ejecución contra SQL Server. Los cambios de períodos y matrículas fueron realizados con asistencia de ChatGPT.
