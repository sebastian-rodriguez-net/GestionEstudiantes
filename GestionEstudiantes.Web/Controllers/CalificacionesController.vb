Public Class CalificacionesController

    Inherits BaseController

    Private ReadOnly negocio As New CalificacionNegocio

    <HttpGet>
    Public Function Index() As ActionResult
        Return View()
    End Function

    <HttpGet>
    Public Function Listar() As JsonResult
        Return Responder(negocio.Listar())
    End Function

    <HttpGet>
    Public Function ListarConNotaMinima() As JsonResult
        Return Responder(negocio.ListarConNotaMinima())
    End Function

    <HttpGet>
    Public Function ListarMaterias() As JsonResult
        Return Responder(negocio.ListarMaterias())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Function Crear(calificacion As Calificacion) As JsonResult
        Return Responder(negocio.Crear(calificacion))
    End Function

    <HttpPut>
    <ValidateAntiForgeryToken>
    Public Function Actualizar(calificacion As Calificacion) As JsonResult
        Return Responder(negocio.Actualizar(calificacion))
    End Function

    <HttpDelete>
    <ValidateAntiForgeryToken>
    Public Function Eliminar(calificacionId As Integer) As JsonResult
        Return Responder(negocio.Eliminar(calificacionId))
    End Function

End Class
