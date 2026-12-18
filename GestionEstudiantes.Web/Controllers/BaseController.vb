Public MustInherit Class BaseController

    Inherits System.Web.Mvc.Controller

    Protected Function Responder(resultado As Respuesta) As JsonResult
        Response.StatusCode = resultado.Codigo
        Response.TrySkipIisCustomErrors = True
        Return Json(resultado, JsonRequestBehavior.AllowGet)
    End Function

    Private Const MensajeEtiquetas As String = "No se permiten etiquetas HTML, como <b>, en los campos."
    Protected Overrides Sub OnException(filterContext As ExceptionContext)
        Dim resultado As New Respuesta With {.Codigo = 500, .Mensaje = ErrorSql.MensajeErrorGeneral}

        If TypeOf filterContext.Exception Is HttpRequestValidationException Then
            resultado.Codigo = 400
            resultado.Mensaje = MensajeEtiquetas
        End If

        Trace.TraceError(filterContext.Exception.ToString())
        filterContext.ExceptionHandled = True
        filterContext.Result = Responder(resultado)
    End Sub

End Class
