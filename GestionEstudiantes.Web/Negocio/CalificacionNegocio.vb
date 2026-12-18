Imports System.Data.SqlClient
Public Class CalificacionNegocio

    Inherits NegocioBase

    Private Const MensajeDuplicado As String = "El estudiante ya tiene una nota en esa materia y periodo."
    Private Const MensajeCreada As String = "Calificación creada."
    Private Const MensajeActualizada As String = "Calificación actualizada."
    Private Const MensajeEliminada As String = "Calificación eliminada."

    Private ReadOnly accesoDatos As New CalificacionesDatos
    Private ReadOnly accesoMaterias As New MateriaDatos

    Public Function Listar() As Respuesta
        Try
            Return New Respuesta With {.Datos = accesoDatos.Listar()}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

    Public Function ListarConNotaMinima() As Respuesta
        Try
            Return New Respuesta With {.Datos = accesoDatos.ListarConNotaMinima()}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

    Public Function ListarMaterias() As Respuesta
        Try
            Return New Respuesta With {.Datos = accesoMaterias.Listar()}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

    Public Function Crear(calificacion As Calificacion) As Respuesta
        Dim errorValidacion = Validar(calificacion)
        If errorValidacion IsNot Nothing Then Return errorValidacion

        Try
            calificacion.CalificacionId = accesoDatos.Insertar(calificacion)
            Return New Respuesta With {.Mensaje = MensajeCreada, .Datos = calificacion}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex, MensajeDuplicado)
        End Try
    End Function

    Public Function Actualizar(calificacion As Calificacion) As Respuesta
        Dim errorValidacion = Validar(calificacion)
        If errorValidacion IsNot Nothing Then Return errorValidacion

        Try
            accesoDatos.Actualizar(calificacion)
            Return New Respuesta With {.Mensaje = MensajeActualizada, .Datos = calificacion}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex, MensajeDuplicado)
        End Try
    End Function

    Public Function Eliminar(calificacionId As Integer) As Respuesta
        Try
            accesoDatos.Eliminar(calificacionId)
            Return New Respuesta With {.Mensaje = MensajeEliminada}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

End Class
