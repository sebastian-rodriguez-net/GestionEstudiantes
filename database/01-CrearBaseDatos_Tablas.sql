--SCRIPT PARA BASE DE DATOS DE GESTION DE ESTUDIANTES

IF DB_ID(N'GestionEstudiantes') IS NULL 
	CREATE DATABASE GestionEstudiantes;
GO

USE GestionEstudiantes;
GO

IF OBJECT_ID(N'dbo.Estudiante', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Estudiante(
		EstudianteId  INT IDENTITY(1,1) NOT NULL,
		Documento	  VARCHAR(20)	    NOT NULL,
		Nombres	      NVARCHAR(80)      NOT NULL,
		Apellidos     NVARCHAR(80)      NOT NULL,
		Edad          INT			    NOT NULL,
		Sexo          CHAR(1)		    NOT NULL,
		Curso         NVARCHAR(20)      NOT NULL,
		Correo        NVARCHAR(120)     NULL,
		FechaCreacion DATETIME			NOT NULL
		CONSTRAINT DF_Estudiante_FechaCreacion DEFAULT SYSDATETIME(),
		CONSTRAINT PK_Estudiante PRIMARY KEY (EstudianteId),
        CONSTRAINT UQ_Estudiante_Documento UNIQUE (Documento),
        CONSTRAINT CK_Estudiante_Edad CHECK (Edad BETWEEN 3 AND 100),
        CONSTRAINT CK_Estudiante_Sexo CHECK (Sexo IN ('F', 'M', 'O')),
        CONSTRAINT CK_Estudiante_TextosNoVacios
            CHECK (LEN(Documento) > 0 AND LEN(Nombres) > 0
                   AND LEN(Apellidos) > 0 AND LEN(Curso) > 0)
	)
END;
GO

IF OBJECT_ID(N'dbo.Materia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Materia
    (
        MateriaId INT IDENTITY(1,1) NOT NULL,
        Nombre    NVARCHAR(80)      NOT NULL,

        CONSTRAINT PK_Materia PRIMARY KEY (MateriaId),
        CONSTRAINT UQ_Materia_Nombre UNIQUE (Nombre),
        CONSTRAINT CK_Materia_Nombre CHECK (LEN(Nombre) > 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Calificaciones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Calificaciones
    (
        CalificacionId INT IDENTITY(1,1) NOT NULL,
        EstudianteId   INT               NOT NULL,
        MateriaId      INT               NOT NULL,
        Periodo        CHAR(6)           NOT NULL,
        Nota           DECIMAL(4,2)      NOT NULL,
        FechaCreacion  DATETIME2(0)      NOT NULL
            CONSTRAINT DF_Calificaciones_FechaCreacion DEFAULT SYSDATETIME(),

        CONSTRAINT PK_Calificaciones PRIMARY KEY (CalificacionId),
        CONSTRAINT FK_Calificaciones_Estudiante
            FOREIGN KEY (EstudianteId) REFERENCES dbo.Estudiante (EstudianteId),
        CONSTRAINT FK_Calificaciones_Materia
            FOREIGN KEY (MateriaId) REFERENCES dbo.Materia (MateriaId),
        CONSTRAINT UQ_Calificaciones_Estudiante_Materia_Periodo
            UNIQUE (EstudianteId, MateriaId, Periodo),
        CONSTRAINT CK_Calificaciones_Nota CHECK (Nota BETWEEN 0 AND 10),
        CONSTRAINT CK_Calificaciones_Periodo
            CHECK (Periodo LIKE '20[0-9][0-9]-[1-4]')
    );

    CREATE INDEX IX_Calificaciones_MateriaId
        ON dbo.Calificaciones (MateriaId);
END;
GO

IF OBJECT_ID(N'dbo.LogError', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LogError
    (
        LogErrorId    INT IDENTITY(1,1) NOT NULL,
        Fecha         DATETIME2(0)      NOT NULL
            CONSTRAINT DF_LogError_Fecha DEFAULT SYSDATETIME(),
        Procedimiento NVARCHAR(128)     NULL,
        Linea         INT               NULL,
        Numero        INT               NOT NULL,
        Mensaje       NVARCHAR(4000)    NOT NULL,

        CONSTRAINT PK_LogError PRIMARY KEY (LogErrorId)
    );
END;
GO