Public Class EstudiantesController

    Inherits BaseController

    Private ReadOnly negocio As New EstudianteNegocio

    <HttpGet>
    Public Function Index() As ActionResult
        Return View()
    End Function

    <HttpGet>
    Public Function Listar() As JsonResult
        Return Responder(negocio.Listar())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Function Crear(estudiante As Estudiante) As JsonResult
        Return Responder(negocio.Crear(estudiante))
    End Function

    <HttpPut>
    <ValidateAntiForgeryToken>
    Public Function Actualizar(estudiante As Estudiante) As JsonResult
        Return Responder(negocio.Actualizar(estudiante))
    End Function

    <HttpDelete>
    <ValidateAntiForgeryToken>
    Public Function Eliminar(estudianteId As Integer) As JsonResult
        Return Responder(negocio.Eliminar(estudianteId))
    End Function

End Class
