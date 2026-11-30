# Académica Completa

Versión integrada del proyecto de escritorio, con formularios **Principal**, **Alumnos**, **Materias** y **Períodos**, sin nombres personales.

## Cómo abrirlo

1. Clona o actualiza la rama `main` de este repositorio.
2. Abre `AcademicaCompleta/miPrimeaAplicacion.sln` con Visual Studio y la carga de desarrollo de escritorio .NET.
3. Compila y ejecuta. Se abre el menú principal.
4. Conserva `miPrimerproyecto/academica/db_academica.mdf` en su lugar. Esta versión utiliza ese MDF directamente y no crea copias.

La aplicación crea `alumnos`, `materias` y `periodos` solo cuando faltan y no borra las existentes. La tabla de períodos usa columnas `idPeriodo`, `fecha`, `periodo`.

**Nota:** si tu MDF tiene una estructura distinta, puede requerir ajuste. Los datos y el proyecto sencillo original permanecen intactos. Los formularios se copiaron con su diseño original de referencia; se corrigió el acceso a SQL para usar parámetros.
