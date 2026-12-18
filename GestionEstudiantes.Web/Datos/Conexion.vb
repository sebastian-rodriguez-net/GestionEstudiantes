Imports System.Configuration
Imports System.Data.SqlClient

Public Class Conexion

    Public Shared Function ObtenerConexion() As SqlConnection
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("GestionEstudiantes").ConnectionString
        Return New SqlConnection(connectionString)
    End Function

End Class
