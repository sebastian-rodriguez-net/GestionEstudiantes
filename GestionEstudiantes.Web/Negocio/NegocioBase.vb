Imports System.ComponentModel.DataAnnotations
Public MustInherit Class NegocioBase
    Protected Function Validar(modelo As Object) As Respuesta
        Dim errores As New List(Of ValidationResult)

        If Validator.TryValidateObject(modelo, New ValidationContext(modelo), errores, True) Then
            Return Nothing
        End If

        Dim mensaje = String.Join(" ", errores.Select(Function(x) x.ErrorMessage))
        Return New Respuesta With {.Codigo = 400, .Mensaje = mensaje}

    End Function

End Class
