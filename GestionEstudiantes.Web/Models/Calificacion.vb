Imports System.ComponentModel.DataAnnotations

Public Class Calificacion

    Public Property CalificacionId As Integer

    <Required(ErrorMessage:="Debe seleccionar un estudiante.")>
    Public Property EstudianteId As Integer?

    <Required(ErrorMessage:="Debe seleccionar una materia.")>
    Public Property MateriaId As Integer?

    <Required(ErrorMessage:="El periodo es obligatorio.")>
    <RegularExpression("^20[0-9]{2}-[1-4]$", ErrorMessage:="El periodo debe ser como 2026-1.")>
    Public Property Periodo As String

    <Required(ErrorMessage:="La nota es obligatoria.")>
    <Range(0.0, 10.0, ErrorMessage:="La nota debe estar entre 0 y 10.")>
    Public Property Nota As Decimal?

    Public Property Documento As String
    Public Property Nombres As String
    Public Property Apellidos As String
    Public Property Edad As Integer?
    Public Property Sexo As String
    Public Property Curso As String
    Public Property Materia As String

End Class
