Imports System.Data
Imports System.Data.SqlClient

Public Class EstudianteDatos

    Inherits DatosBase

    Public Function Listar() As List(Of Estudiante)
        Dim lista As New List(Of Estudiante)

        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.EstudianteCrud, Acciones.Consultar)
                cn.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Estudiante With {
                            .EstudianteId = CInt(dr("EstudianteId")),
                            .Documento = CStr(dr("Documento")),
                            .Nombres = CStr(dr("Nombres")),
                            .Apellidos = CStr(dr("Apellidos")),
                            .Edad = CInt(dr("Edad")),
                            .Sexo = CStr(dr("Sexo")),
                            .Curso = CStr(dr("Curso")),
                            .Correo = TryCast(dr("Correo"), String)
                        })
                    End While
                End Using
            End Using
        End Using

        Return lista

    End Function

    Public Function Insertar(estudiante As Estudiante) As Integer
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.EstudianteCrud, Acciones.Insertar)
                AgregarDatos(cmd, estudiante)
                cn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    Public Sub Actualizar(estudiante As Estudiante)
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.EstudianteCrud, Acciones.Actualizar)
                cmd.Parameters.Add("@EstudianteId", SqlDbType.Int).Value = estudiante.EstudianteId
                AgregarDatos(cmd, estudiante)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Eliminar(estudianteId As Integer)
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.EstudianteCrud, Acciones.Eliminar)
                cmd.Parameters.Add("@EstudianteId", SqlDbType.Int).Value = estudianteId
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

#Region "Funciones Privadas"

    Private Sub AgregarDatos(cmd As SqlCommand, estudiante As Estudiante)
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar, 20).Value = estudiante.Documento.Trim()
        cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = estudiante.Nombres.Trim()
        cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = estudiante.Apellidos.Trim()
        cmd.Parameters.Add("@Edad", SqlDbType.Int).Value = estudiante.Edad
        cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = estudiante.Sexo
        cmd.Parameters.Add("@Curso", SqlDbType.NVarChar, 20).Value = estudiante.Curso.Trim()

        Dim correo = cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120)

        If String.IsNullOrWhiteSpace(estudiante.Correo) Then
            correo.Value = DBNull.Value
        Else
            correo.Value = estudiante.Correo.Trim()
        End If

    End Sub
#End Region

End Class
