# Modelo de datos

Base de datos `GestionEstudiantes` (SQL Server 2022). La crea el script `01-CrearBaseDatos_Tablas.sql`.

## Relaciones

Estudiante (1) ---- (N) Calificaciones (N) ---- (1) Materia

- Un estudiante puede tener muchas calificaciones.
- Una materia puede tener muchas calificaciones.
- La tabla LogError no se relaciona con las demás.

## Estudiante

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| EstudianteId | INT IDENTITY | No | Llave primaria |
| Documento | VARCHAR(20) | No | Número de documento |
| Nombres | NVARCHAR(80) | No | Nombres |
| Apellidos | NVARCHAR(80) | No | Apellidos |
| Edad | INT | No | Edad en años |
| Sexo | CHAR(1) | No | F (femenino), M (masculino) u O (otro) |
| Curso | NVARCHAR(20) | No | Curso |
| Correo | NVARCHAR(120) | Sí | Correo, opcional |
| FechaCreacion | DATETIME | No | Fecha de registro |

Restricciones:

- PK_Estudiante: llave primaria.
- UQ_Estudiante_Documento: el documento no se repite.
- CK_Estudiante_Edad: entre 3 y 100.
- CK_Estudiante_Sexo: solo F, M u O.
- CK_Estudiante_TextosNoVacios: documento, nombres, apellidos y curso no pueden estar vacíos.
- DF_Estudiante_FechaCreacion: por defecto la fecha actual.

## Materia

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| MateriaId | INT IDENTITY | No | Llave primaria |
| Nombre | NVARCHAR(80) | No | Nombre de la materia |

Restricciones:

- PK_Materia: llave primaria.
- UQ_Materia_Nombre: el nombre no se repite.
- CK_Materia_Nombre: el nombre no puede estar vacío.

## Calificaciones

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| CalificacionId | INT IDENTITY | No | Llave primaria |
| EstudianteId | INT | No | Estudiante |
| MateriaId | INT | No | Materia |
| Periodo | CHAR(6) | No | Año y número, por ejemplo 2026-1 |
| Nota | DECIMAL(4,2) | No | Nota del estudiante |
| FechaCreacion | DATETIME2(0) | No | Fecha de registro |

Restricciones:

- PK_Calificaciones: llave primaria.
- FK_Calificaciones_Estudiante: EstudianteId referencia a Estudiante.
- FK_Calificaciones_Materia: MateriaId referencia a Materia.
- UQ_Calificaciones_Estudiante_Materia_Periodo: una sola nota por estudiante, materia y periodo.
- CK_Calificaciones_Nota: entre 0 y 10.
- CK_Calificaciones_Periodo: formato año-número, del 1 al 4.
- DF_Calificaciones_FechaCreacion: por defecto la fecha actual.

Índice IX_Calificaciones_MateriaId, para las búsquedas por materia.

## LogError

Guarda los errores de los procedimientos almacenados.

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| LogErrorId | INT IDENTITY | No | Llave primaria |
| Fecha | DATETIME2(0) | No | Por defecto la fecha actual |
| Procedimiento | NVARCHAR(128) | Sí | Procedimiento donde ocurrió |
| Linea | INT | Sí | Línea del error |
| Numero | INT | No | Número del error |
| Mensaje | NVARCHAR(4000) | No | Mensaje del error |

## Eliminación

No hay borrado en cascada. No se puede eliminar un estudiante ni una materia que tenga calificaciones.

## Procedimientos almacenados

| Procedimiento | Función |
|---|---|
| SP_Estudiante_CRUD | Consultar, insertar, actualizar y eliminar estudiantes |
| SP_Materia_CRUD | Consultar, insertar, actualizar y eliminar materias |
| SP_Calificaciones_CRUD | Consultar, insertar, actualizar y eliminar calificaciones |
| SP_Estudiante_ConNotaMinima | Notas desde el valor indicado (por defecto 5) |
| SP_LogError_Registrar | Guarda el error en LogError |

Errores propios: 50001 el registro no existe, 50002 la acción no es válida y 50003 tiene calificaciones.