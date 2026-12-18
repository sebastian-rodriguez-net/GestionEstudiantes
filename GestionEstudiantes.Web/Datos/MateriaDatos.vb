Public Class MateriaDatos

    Inherits DatosBase

    Public Function Listar() As List(Of Materia)
        Dim lista As New List(Of Materia)

        Using cn = Conexion.ObtenerConexion()
            Using cmd = CrearComando(cn, Procedimientos.MateriaCrud, Acciones.Consultar)
                cn.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Materia With {
                            .MateriaId = CInt(dr("MateriaId")),
                            .Nombre = CStr(dr("Nombre"))
                        })
                    End While
                End Using
            End Using
        End Using

        Return lista

    End Function

End Class
