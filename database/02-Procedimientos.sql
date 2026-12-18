USE GestionEstudiantes;

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description:	Guarda en LogError el error capturado en un CATCH
-- =============================================
CREATE OR ALTER PROCEDURE SP_LogError_Registrar
	
AS
BEGIN
	INSERT INTO dbo.LogError (Procedimiento, Linea, Numero, Mensaje)
    VALUES (ERROR_PROCEDURE(), ERROR_LINE(), ERROR_NUMBER(), ERROR_MESSAGE());
END
GO

-- =============================================
-- Author:      Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description: CRUD de materias
-- =============================================
CREATE OR ALTER PROCEDURE SP_Materia_CRUD
    @Accion    VARCHAR(10),
    @MateriaId INT          = NULL,
    @Nombre    NVARCHAR(80) = NULL
AS
BEGIN
    BEGIN TRY
        IF @Accion = 'CONSULTAR' --Consulta de materias
        BEGIN
            SELECT MateriaId, Nombre
            FROM dbo.Materia
            WHERE @MateriaId IS NULL OR MateriaId = @MateriaId
            ORDER BY Nombre;
        END
        ELSE IF @Accion = 'INSERTAR' --Crea una nueva materia
        BEGIN
            INSERT INTO dbo.Materia (Nombre)
            VALUES (@Nombre);

            SELECT SCOPE_IDENTITY() AS MateriaId;
        END
        ELSE IF @Accion = 'ACTUALIZAR' --Actualiza una materia
        BEGIN
            UPDATE dbo.Materia
            SET Nombre = @Nombre
            WHERE MateriaId = @MateriaId;

            IF @@ROWCOUNT = 0 THROW 50001, 'La materia no existe.', 1;
        END
        ELSE IF @Accion = 'ELIMINAR' --Elimina una materia
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.Calificaciones WHERE MateriaId = @MateriaId)
                THROW 50003, 'La materia tiene calificaciones y no se puede eliminar.', 1;

            DELETE FROM dbo.Materia
            WHERE MateriaId = @MateriaId;

            IF @@ROWCOUNT = 0 THROW 50001, 'La materia no existe.', 1;
        END
        ELSE
            THROW 50002, 'La acción no es válida.', 1;
    END TRY
    BEGIN CATCH
        EXEC SP_LogError_Registrar;
        THROW;
    END CATCH
END
GO

-- =============================================
-- Author:      Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description: CRUD de estudiantes
-- =============================================
CREATE OR ALTER PROCEDURE SP_Estudiante_CRUD
    @Accion       VARCHAR(10),
    @EstudianteId INT           = NULL,
    @Documento    VARCHAR(20)   = NULL,
    @Nombres      NVARCHAR(80)  = NULL,
    @Apellidos    NVARCHAR(80)  = NULL,
    @Edad         INT           = NULL,
    @Sexo         CHAR(1)       = NULL,
    @Curso        NVARCHAR(20)  = NULL,
    @Correo       NVARCHAR(120) = NULL
AS
BEGIN
    BEGIN TRY
        IF @Accion = 'CONSULTAR' --Consulta los estudiantes
        BEGIN
            SELECT EstudianteId, Documento, Nombres, Apellidos, Edad, Sexo, Curso, Correo
            FROM dbo.Estudiante
            WHERE @EstudianteId IS NULL OR EstudianteId = @EstudianteId
            ORDER BY Apellidos, Nombres;
        END
        ELSE IF @Accion = 'INSERTAR' -- Crear un nuevo estudiante
        BEGIN
            INSERT INTO dbo.Estudiante (Documento, Nombres, Apellidos, Edad, Sexo, Curso, Correo)
            VALUES (@Documento, @Nombres, @Apellidos, @Edad, @Sexo, @Curso, @Correo);

            SELECT SCOPE_IDENTITY() AS EstudianteId;
        END
        ELSE IF @Accion = 'ACTUALIZAR' -- Actualizar los datos de un estudiante
        BEGIN
            UPDATE dbo.Estudiante
            SET Documento = @Documento,
                Nombres   = @Nombres,
                Apellidos = @Apellidos,
                Edad      = @Edad,
                Sexo      = @Sexo,
                Curso     = @Curso,
                Correo    = @Correo
            WHERE EstudianteId = @EstudianteId;

            IF @@ROWCOUNT = 0 THROW 50001, 'El estudiante no existe.', 1;
        END
        ELSE IF @Accion = 'ELIMINAR' --Eliminar un estudiante
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.Calificaciones WHERE EstudianteId = @EstudianteId)
                THROW 50003, 'El estudiante tiene calificaciones y no se puede eliminar.', 1;

            DELETE FROM dbo.Estudiante
            WHERE EstudianteId = @EstudianteId;

            IF @@ROWCOUNT = 0 THROW 50001, 'El estudiante no existe.', 1;
        END
        ELSE
            THROW 50002, 'La acción no es válida.', 1;
    END TRY
    BEGIN CATCH
        EXEC SP_LogError_Registrar;
        THROW;
    END CATCH
END
GO

-- =============================================
-- Author:      Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description: CRUD de calificaciones
-- =============================================
CREATE OR ALTER PROCEDURE SP_Calificaciones_CRUD
    @Accion         VARCHAR(10),
    @CalificacionId INT          = NULL,
    @EstudianteId   INT          = NULL,
    @MateriaId      INT          = NULL,
    @Periodo        VARCHAR(10)  = NULL,
    @Nota           DECIMAL(6,2) = NULL
AS
BEGIN
    BEGIN TRY
        IF @Accion = 'CONSULTAR' --Consulta las calificaciones
        BEGIN
            SELECT c.CalificacionId, c.EstudianteId, e.Nombres, e.Apellidos,
                   c.MateriaId, m.Nombre AS Materia, c.Periodo, c.Nota
            FROM dbo.Calificaciones c
            INNER JOIN dbo.Estudiante e ON e.EstudianteId = c.EstudianteId
            INNER JOIN dbo.Materia m    ON m.MateriaId	  = c.MateriaId
            WHERE @CalificacionId IS NULL OR c.CalificacionId = @CalificacionId
            ORDER BY e.Apellidos, e.Nombres, c.Periodo, m.Nombre;
        END
        ELSE IF @Accion = 'INSERTAR' --Crea una nueva calificación
        BEGIN
            INSERT INTO dbo.Calificaciones (EstudianteId, MateriaId, Periodo, Nota)
            VALUES (@EstudianteId, @MateriaId, @Periodo, @Nota);

            SELECT SCOPE_IDENTITY() AS CalificacionId;
        END
        ELSE IF @Accion = 'ACTUALIZAR' --Actualiza las calificaciones
        BEGIN
            UPDATE dbo.Calificaciones
            SET EstudianteId = @EstudianteId,
                MateriaId    = @MateriaId,
                Periodo      = @Periodo,
                Nota         = @Nota
            WHERE CalificacionId = @CalificacionId;

            IF @@ROWCOUNT = 0 THROW 50001, 'La calificación no existe.', 1;
        END
        ELSE IF @Accion = 'ELIMINAR' --Elimina una calificación
        BEGIN
            DELETE FROM dbo.Calificaciones
            WHERE CalificacionId = @CalificacionId;

            IF @@ROWCOUNT = 0 THROW 50001, 'La calificación no existe.', 1;
        END
        ELSE
            THROW 50002, 'La acción no es válida.', 1;
    END TRY
    BEGIN CATCH
        EXEC SP_LogError_Registrar;
        THROW;
    END CATCH
END
GO

-- =============================================
-- Author:      Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description: Estudiantes con calificaciones mayores o iguales a 5
-- =============================================
CREATE OR ALTER PROCEDURE SP_Estudiante_ConNotaMinima
    @NotaMinima DECIMAL(4,2) = 5
AS
BEGIN
    BEGIN TRY
        SELECT e.EstudianteId, e.Documento, e.Nombres, e.Apellidos, e.Edad, e.Sexo, e.Curso,
               m.Nombre AS Materia, c.Periodo, c.Nota
        FROM dbo.Estudiante e
        INNER JOIN dbo.Calificaciones c ON c.EstudianteId = e.EstudianteId
        INNER JOIN dbo.Materia m        ON m.MateriaId    = c.MateriaId
        WHERE c.Nota >= @NotaMinima
        ORDER BY e.Apellidos, e.Nombres, c.Periodo, m.Nombre;
    END TRY
    BEGIN CATCH
        EXEC SP_LogError_Registrar;
        THROW;
    END CATCH
END
GO
