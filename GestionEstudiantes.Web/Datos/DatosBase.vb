Imports System.Data
Imports System.Data.SqlClient
Public MustInherit Class DatosBase

    Protected Function CrearComando(cn As SqlConnection, procedimiento As String, Optional accion As String = Nothing) As SqlCommand
        Dim cmd As New SqlCommand(procedimiento, cn)
        cmd.CommandType = CommandType.StoredProcedure

        If accion IsNot Nothing Then
            cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 10).Value = accion
        End If

        Return cmd
    End Function

End Class
