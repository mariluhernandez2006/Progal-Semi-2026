# Académica Completa

Esta versión conserva los formularios de referencia (Principal, Alumnos, Materias y Períodos) con sus recursos y controles originales, y corrige el acceso a SQL Server y validaciones básicas.

## Abrir en Visual Studio

1. Clonar el repositorio completo o ejecutar **Git > Pull** en la carpeta local ya clonada.
2. Abrir **AcademicaCompleta/miPrimeaAplicacion.sln**. No confundir con las soluciones de Estadistica o ProyectoBase.
3. Compilar con Ctrl+Mayús+B y ejecutar con F5.
4. El programa busca **miPrimerproyecto/academica/db_academica.mdf** en el repositorio. Si no lo encuentra, permite elegir un archivo MDF desde la computadora.
5. En el menú principal abrir **Alumnos**, **Materias** y **Períodos**.

## Funciones incluidas

- Alumnos: agregar, modificar, eliminar con confirmación, navegar y buscar
- Materias: agregar, modificar, eliminar con confirmación, navegar y buscar
- Períodos: cargar y guardar registros con su barra de navegación
- LocalDB: crear tablas alumnos, materias y periodos **solo si faltan**

## Advertencias importantes

- La app puede crear tablas nuevas dentro del MDF seleccionado. Antes de hacer pruebas con información importante, haz una copia de seguridad del archivo con SQL Server cerrado.
- Esta corrección se realizó sobre el código en GitHub, no se ha ejecutado con tu Visual Studio ni tu SQL Server local.
- El proyecto original de referencia tiene un esquema de base de datos que puede diferir del MDF del proyecto. Si aparece un error sobre nombres o tipos de columnas, comparte el texto exacto del error antes de modificar tablas existentes.
- Los proyectos **Estadistica**, **ProyectoBase** y **AplicacionWeb** están disponibles por separado en la rama `main`; no forman una única solución y requieren sus propias pruebas.
