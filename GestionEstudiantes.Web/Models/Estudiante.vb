Imports System.ComponentModel.DataAnnotations

Public Class Estudiante

    Public Property EstudianteId As Integer

    <Required(ErrorMessage:="El documento es obligatorio.")>
    <StringLength(20, ErrorMessage:="El documento admite máximo 20 caracteres.")>
    Public Property Documento As String

    <Required(ErrorMessage:="Los nombres son obligatorios.")>
    <StringLength(80, ErrorMessage:="Los nombres admiten máximo 80 caracteres.")>
    Public Property Nombres As String

    <Required(ErrorMessage:="Los apellidos son obligatorios.")>
    <StringLength(80, ErrorMessage:="Los apellidos admiten máximo 80 caracteres.")>
    Public Property Apellidos As String

    <Required(ErrorMessage:="La edad es obligatoria.")>
    <Range(3, 100, ErrorMessage:="La edad debe estar entre 3 y 100.")>
    Public Property Edad As Integer?

    <Required(ErrorMessage:="El sexo es obligatorio.")>
    <RegularExpression("^[FMO]$", ErrorMessage:="El sexo debe ser F, M u O.")>
    Public Property Sexo As String

    <Required(ErrorMessage:="El curso es obligatorio.")>
    <StringLength(20, ErrorMessage:="El curso admite máximo 20 caracteres.")>
    Public Property Curso As String

    <EmailAddress(ErrorMessage:="El correo no es válido.")>
    <StringLength(120, ErrorMessage:="El correo admite máximo 120 caracteres.")>
    Public Property Correo As String

End Class
