# Gestión de Estudiantes

Aplicación web para administrar estudiantes y sus calificaciones, hecha con VB.NET, ASP.NET MVC y SQL Server.

Permite crear, consultar, actualizar y eliminar estudiantes y calificaciones, filtrar los listados y consultar las notas iguales o superiores a 5 (botón "Notas desde 5" en Calificaciones).

## Requisitos

- Visual Studio 2022 con la carga de trabajo "Desarrollo de ASP.NET y web"
- .NET Framework 4.7.2
- SQL Server 2022 y SQL Server Management Studio
- IIS Express (se instala con Visual Studio)

El enunciado pide Visual Studio 2019. No fue posible descargarlo, por eso se desarrolló en Visual Studio 2022.

## Dependencias

- ASP.NET MVC 5.2.9
- ASP.NET Web Optimization 1.1.3
- Bootstrap 5.2.3
- Bootstrap Icons 1.13.2
- SweetAlert2 11.26.28

Los paquetes NuGet se restauran al compilar. Bootstrap Icons y SweetAlert2 se instalaron con LibMan y van incluidos en el proyecto.

## Instalación

1. Abrir SQL Server Management Studio y ejecutar, en este orden, los scripts de la carpeta `database`:
   - `01-CrearBaseDatos_Tablas.sql`
   - `02-Procedimientos.sql`
   - `03-DatosIniciales.sql`

   Crean la base `GestionEstudiantes` con sus datos de prueba. Se pueden ejecutar más de una vez.

2. Revisar la cadena de conexión `GestionEstudiantes` en `GestionEstudiantes.Web/Web.config`. Por defecto usa `Server=localhost` con autenticación de Windows.
   - Para SQL Server Express: `Server=.\SQLEXPRESS`
   - Para autenticación de SQL Server: cambiar `Integrated Security=True` por `User Id=usuario;Password=clave`

3. Abrir `GestionEstudiantes.sln`, compilar y ejecutar con F5. La aplicación abre en `https://localhost:44308/`. La primera vez hay que aceptar el certificado de desarrollo de IIS Express.

## Estructura

- `Controllers`: reciben las peticiones y responden en JSON.
- `Negocio`: validaciones y mensajes.
- `Datos`: llamadas a los procedimientos almacenados con ADO.NET.
- `Models`: clases y reglas de validación.
- `Views` y `Scripts/app`: pantallas y JavaScript.
- `database`: scripts y modelo de datos (`modelo-de-datos.md`).

## Decisiones técnicas

- Se usan procedimientos almacenados con ADO.NET, no Entity Framework, porque la prueba pide usar los procedimientos entregados.
- Cada tabla de negocio tiene un procedimiento CRUD con un parámetro `@Accion`.
- Las materias están en su propia tabla para no escribirlas a mano ni repetirlas con distinta ortografía. Se cargan con el script de datos iniciales y no tienen pantalla.
- No se permite eliminar un estudiante con calificaciones, para no perder su historial. Primero se deben eliminar sus notas.
- El documento del estudiante no se repite, y solo hay una nota por estudiante, materia y periodo.
- Los datos se validan en JavaScript, en el servidor y en la base de datos.
- Se usan los verbos GET, POST, PUT y DELETE. IIS Express no permite PUT ni DELETE por defecto, por eso se habilitan en `Web.config`.
- Crear, actualizar y eliminar exigen token antifalsificación.
- `Web.config` usa `culture="en-US"` para recibir las notas decimales con punto.
- La paginación y el filtro se hacen en el navegador, porque son pocos registros.

## Manejo de errores

El servidor responde con 200 (correcto), 400 (datos inválidos), 404 (no existe), 409 (duplicado o con calificaciones) o 500 (error interno). El usuario ve un mensaje claro, sin detalles de SQL. Los errores de los procedimientos se guardan en la tabla `LogError` y los errores internos de la aplicación se registran con `Trace`.

## Supuestos

- Las notas van de 0 a 10, con máximo dos decimales.
- El periodo tiene el formato año-número, por ejemplo `2026-1` (del 1 al 4).
- La edad va de 3 a 100 años y el sexo es F, M u O.
- No se pidió inicio de sesión, por eso la aplicación no lo tiene.

## Pruebas

Las capturas están en la carpeta `evidencias`. Cuando un caso tiene varias, el número del enlace sigue el orden del escenario.

| Caso | Resultado esperado | Evidencia |
|---|---|---|
| Listar estudiantes | Se muestra la lista paginada | [1](evidencias/01-estudiantes-listado.png) |
| Crear un estudiante | Mensaje de éxito y la lista se actualiza sin recargar la página | [1](evidencias/02-estudiante-crear-formulario.png), [2](evidencias/03-estudiante-crear-exito-modal.png), [3](evidencias/03-estudiante-crear-exito.png) |
| Editar un estudiante | Mensaje de éxito y el cambio se ve en la lista | [1](evidencias/04-estudiante-editar-exito.png) |
| Eliminar un estudiante sin calificaciones | Mensaje de éxito y desaparece de la lista | [1](evidencias/16-estudiante-eliminar-exito-1.png), [2](evidencias/16-estudiante-eliminar-exito-2.png) |
| Listar calificaciones | Se muestra la lista paginada | [1](evidencias/05-calificaciones-listado.png) |
| Crear una calificación | Mensaje de éxito y la lista se actualiza | [1](evidencias/06-calificacion-crear-exito-1.png), [2](evidencias/06-calificacion-crear-exito-2.png), [3](evidencias/06-calificacion-crear-exito-3.png) |
| Editar una calificación | Mensaje de éxito y el cambio se ve en la lista | [1](evidencias/07-calificacion-editar-exito-1.png), [2](evidencias/07-calificacion-editar-exito-2.png) |
| Eliminar una calificación | Mensaje de éxito y desaparece de la lista | [1](evidencias/15-calificacion-eliminar-exito-1.png), [2](evidencias/15-calificacion-eliminar-exito-2.png) |
| Guardar con campos vacíos | Se muestran los campos que faltan | [1](evidencias/10-validacion-estudiante-campos-vacios.png) |
| Edad 200 | Mensaje de rango no permitido | [1](evidencias/11-validacion-estudiante-edad-fuera-de-rango-1.png), [2](evidencias/11-validacion-estudiante-edad-fuera-de-rango-2.png) |
| Nota 11 | Mensaje de rango no permitido | [1](evidencias/12-validacion-calificacion-nota-fuera-de-rango-1.png), [2](evidencias/12-validacion-calificacion-nota-fuera-de-rango-2.png) |
| Eliminar un estudiante con calificaciones | Pide confirmación y no se permite | [1](evidencias/13-estudiante-eliminar-confirmacion.png), [2](evidencias/14-estudiante-eliminar-con-notas-error.png) |
| Botón "Notas desde 5" | Lista con datos del estudiante, materia, periodo y nota | [1](evidencias/08-notas-desde-5-aplicacion.png) |
| Procedimiento `SP_Estudiante_ConNotaMinima` en SQL Server | Mismas filas que el botón de la aplicación | [1](evidencias/09-notas-desde-5-sql.png) |
| Repetir el documento de un estudiante | Se rechaza | Sin captura |
| Segunda nota en la misma materia y periodo | Se rechaza | Sin captura |