Imports System.Data.SqlClient

Public Class ErrorSql

    'Errores que lanzan los procedimientos almacenados
    Private Const NoExiste As Integer = 50001
    Private Const TieneCalificaciones As Integer = 50003

    'Errores del SQL Server
    Private Const LlaveDuplicada As Integer = 2627
    Private Const IndiceDuplicado As Integer = 2601
    Private Const ReglaIncumplida As Integer = 547

    Private Const MensajeRegistroDuplicado As String = "El registro ya existe."
    Private Const MensajeReglaIncumplida As String = "Los datos no cumplen las reglas establecidas."
    Public Const MensajeErrorGeneral As String = "No fue posible completar la operación."

    Public Shared Function TraducirError(ex As SqlException, Optional mensajeDuplicado As String = MensajeRegistroDuplicado) As Respuesta
        Select Case ex.Number
            Case NoExiste
                Return New Respuesta With {.Codigo = 404, .Mensaje = ex.Message}
            Case TieneCalificaciones
                Return New Respuesta With {.Codigo = 409, .Mensaje = ex.Message}
            Case LlaveDuplicada, IndiceDuplicado
                Return New Respuesta With {.Codigo = 409, .Mensaje = mensajeDuplicado}
            Case ReglaIncumplida
                Return New Respuesta With {.Codigo = 400, .Mensaje = MensajeReglaIncumplida}
            Case Else
                Trace.TraceError(ex.ToString())
                Return New Respuesta With {.Codigo = 500, .Mensaje = MensajeErrorGeneral}
        End Select
    End Function


End Class
