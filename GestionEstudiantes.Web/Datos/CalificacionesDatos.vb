Imports System.Data
Imports System.Data.SqlClient

Public Class CalificacionesDatos

    Inherits DatosBase

    Public Function Listar() As List(Of Calificacion)
        Dim lista As New List(Of Calificacion)

        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.CalificacionesCrud, Acciones.Consultar)
                cn.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Calificacion With {
                            .CalificacionId = CInt(dr("CalificacionId")),
                            .EstudianteId = CInt(dr("EstudianteId")),
                            .Nombres = CStr(dr("Nombres")),
                            .Apellidos = CStr(dr("Apellidos")),
                            .MateriaId = CInt(dr("MateriaId")),
                            .Materia = CStr(dr("Materia")),
                            .Periodo = CStr(dr("Periodo")),
                            .Nota = CDec(dr("Nota"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return lista

    End Function

    Public Function ListarConNotaMinima() As List(Of Calificacion)
        Dim lista As New List(Of Calificacion)

        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.EstudianteConNotaMinima)
                cn.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Calificacion With {
                            .EstudianteId = CInt(dr("EstudianteId")),
                            .Documento = CStr(dr("Documento")),
                            .Nombres = CStr(dr("Nombres")),
                            .Apellidos = CStr(dr("Apellidos")),
                            .Edad = CInt(dr("Edad")),
                            .Sexo = CStr(dr("Sexo")),
                            .Curso = CStr(dr("Curso")),
                            .Materia = CStr(dr("Materia")),
                            .Periodo = CStr(dr("Periodo")),
                            .Nota = CDec(dr("Nota"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return lista

    End Function

    Public Function Insertar(calificacion As Calificacion) As Integer
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.CalificacionesCrud, Acciones.Insertar)
                AgregarDatos(cmd, calificacion)
                cn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    Public Sub Actualizar(calificacion As Calificacion)
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.CalificacionesCrud, Acciones.Actualizar)
                cmd.Parameters.Add("@CalificacionId", SqlDbType.Int).Value = calificacion.CalificacionId
                AgregarDatos(cmd, calificacion)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Eliminar(calificacionId As Integer)
        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.CalificacionesCrud, Acciones.Eliminar)
                cmd.Parameters.Add("@CalificacionId", SqlDbType.Int).Value = calificacionId
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

#Region "Funciones Privadas"
    Private Sub AgregarDatos(cmd As SqlCommand, calificacion As Calificacion)
        cmd.Parameters.Add("@EstudianteId", SqlDbType.Int).Value = calificacion.EstudianteId
        cmd.Parameters.Add("@MateriaId", SqlDbType.Int).Value = calificacion.MateriaId
        cmd.Parameters.Add("@Periodo", SqlDbType.VarChar, 10).Value = calificacion.Periodo
        cmd.Parameters.Add("@Nota", SqlDbType.Decimal).Value = calificacion.Nota
    End Sub
#End Region

End Class
