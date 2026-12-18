USE GestionEstudiantes;
GO
-- =============================================
-- Author:      Sebastian Rodriguez Charcas
-- Create date: 17/12/2026
-- Description: Datos iniciales de prueba
-- =============================================
IF NOT EXISTS (SELECT 1 FROM dbo.Materia)
INSERT INTO dbo.Materia (Nombre)
VALUES ('Matemáticas'), ('Lengua Castellana'), ('Inglés'),
       ('Ciencias Naturales'), ('Ciencias Sociales'), ('Educación Física');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Estudiante)
INSERT INTO dbo.Estudiante (Documento, Nombres, Apellidos, Edad, Sexo, Curso, Correo)
VALUES
('1001', 'María José',    'Muñoz Peña',      15, 'F', '10A', 'maria.munoz@example.com'),
('1002', 'Juan David',    'Pérez Gómez',     16, 'M', '10A', 'juan.perez@example.com'),
('1003', 'Laura Sofía',   'Rodríguez Díaz',  14, 'F', '9B',  NULL),
('1004', 'Carlos Andrés', 'Ramírez López',   15, 'M', '10B', 'carlos.ramirez@example.com'),
('1005', 'Valentina',     'Torres Ruiz',     13, 'F', '8A',  NULL),
('1006', 'Santiago',      'Herrera Castro',  17, 'M', '11A', 'santiago.herrera@example.com'),
('1007', 'Daniela',       'Moreno Vargas',   16, 'F', '11A', NULL),
('1008', 'Andrés Felipe', 'Gutiérrez Silva', 14, 'M', '9B',  NULL);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Calificaciones)
INSERT INTO dbo.Calificaciones (EstudianteId, MateriaId, Periodo, Nota)
SELECT e.EstudianteId, m.MateriaId, d.Periodo, d.Nota
FROM (VALUES
    ('1001', 'Matemáticas',        '2026-1', 8.50),
    ('1001', 'Inglés',             '2026-1', 9.00),
    ('1001', 'Matemáticas',        '2026-2', 7.80),
    ('1002', 'Matemáticas',        '2026-1', 4.50),
    ('1002', 'Lengua Castellana',  '2026-1', 6.00),
    ('1003', 'Ciencias Naturales', '2026-1', 5.00),
    ('1003', 'Inglés',             '2026-1', 3.20),
    ('1004', 'Matemáticas',        '2026-1', 2.50),
    ('1004', 'Ciencias Sociales',  '2026-1', 4.90),
    ('1005', 'Educación Física',   '2026-1', 10.00),
    ('1006', 'Lengua Castellana',  '2026-2', 7.00),
    ('1006', 'Ciencias Sociales',  '2026-2', 0.00),
    ('1007', 'Inglés',             '2026-2', 4.00),
    ('1007', 'Ciencias Naturales', '2026-2', 4.70)
) AS d (Documento, Materia, Periodo, Nota)
INNER JOIN dbo.Estudiante e ON e.Documento = d.Documento
INNER JOIN dbo.Materia m    ON m.Nombre    = d.Materia;
GO