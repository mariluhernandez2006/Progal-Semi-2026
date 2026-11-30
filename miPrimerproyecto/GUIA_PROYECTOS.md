# Proyectos reunidos en la rama main

Este repositorio conserva los proyectos anteriores y además tiene copias organizadas de los diseños originales.

| Carpeta | Contenido | Abrir con Visual Studio |
|---|---|---|
| `AcademicaCompleta/` | Principal, alumnos, materias y períodos; adapta la conexión al MDF del proyecto existente | `AcademicaCompleta/miPrimeaAplicacion.sln` |
| `Estadistica/` | Proyecto y formulario de la rama estadistica | `Estadistica/miPrimeaAplicacion.sln` |
| `ProyectoBase/` | Proyecto y formulario del proyecto base | `ProyectoBase/miPrimeaAplicacion.sln` |
| `AplicacionWeb/` | Aplicación web, páginas HTML, controladores, modelos y recursos originales | `AplicacionWeb/webapp.slnx` |
| `miPrimerproyecto/` | Proyectos y ejercicios que ya existían, incluida la base de datos utilizada por Académica Completa | Según el proyecto |

No se eliminaron ni fusionaron las ramas anteriores. Los proyectos se abren **por separado**, porque pueden tener nombres de formularios y configuraciones diferentes.

**Importante:** copiar los archivos de diseño no garantiza que cada aplicación compile o ejecute con sus bases de datos en otro equipo. En especial, la rama original de Académica no contiene su MDF; la versión de `AcademicaCompleta` usa `miPrimerproyecto/academica/db_academica.mdf`. No se deben añadir archivos `bin/`, `obj/`, `.vs/` ni datos locales del equipo para reproducir un diseño.

Para actualizar la copia local: `Git > Pull` en Visual Studio. Abre el archivo de solución correspondiente desde la carpeta del proyecto.
