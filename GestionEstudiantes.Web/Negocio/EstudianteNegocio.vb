Imports System.Data.SqlClient

Public Class EstudianteNegocio

    Inherits NegocioBase

    Private Const MensajeDuplicado As String = "Ya existe un estudiante con ese documento."
    Private Const MensajeCreado As String = "Estudiante creado."
    Private Const MensajeActualizado As String = "Estudiante actualizado."
    Private Const MensajeEliminado As String = "Estudiante eliminado."

    Private ReadOnly accesoDatos As New EstudianteDatos

    Public Function Listar() As Respuesta
        Try
            Return New Respuesta With {.Datos = accesoDatos.Listar()}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

    Public Function Crear(estudiante As Estudiante) As Respuesta
        Dim errorValidacion = Validar(estudiante)
        If errorValidacion IsNot Nothing Then Return errorValidacion

        Try
            estudiante.EstudianteId = accesoDatos.Insertar(estudiante)
            Return New Respuesta With {.Mensaje = MensajeCreado, .Datos = estudiante}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex, MensajeDuplicado)
        End Try
    End Function

    Public Function Actualizar(estudiante As Estudiante) As Respuesta
        Dim errorValidacion = Validar(estudiante)
        If errorValidacion IsNot Nothing Then Return errorValidacion

        Try
            accesoDatos.Actualizar(estudiante)
            Return New Respuesta With {.Mensaje = MensajeActualizado, .Datos = estudiante}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex, MensajeDuplicado)
        End Try
    End Function

    Public Function Eliminar(estudianteId As Integer) As Respuesta
        Try
            accesoDatos.Eliminar(estudianteId)
            Return New Respuesta With {.Mensaje = MensajeEliminado}
        Catch ex As SqlException
            Return ErrorSql.TraducirError(ex)
        End Try
    End Function

End Class
