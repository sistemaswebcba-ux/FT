Imports Microsoft.ApplicationBlocks.Data
Imports System.Data
Public Class Goles
    Public cad As String

    Public Sub New()
        Dim con As New Conexion()
        cad = con.Cadena()
    End Sub
    Public Sub BorrarGoles(IdPartido As Integer)
        Dim sql As String
        sql = "delete from Goles where IdPartido =" + IdPartido.ToString()
        SqlHelper.ExecuteNonQuery(cad, CommandType.Text, sql)
    End Sub

    Public Sub Insertar(IdPartido As Integer, IdEquipo As Integer, IdJugada As Integer, Tiempo As Integer
                        )
        Dim sql As String
        sql = "insert into Goles(IdPartido,IdEquipo,IdJugada,Tiempo) "
        sql = sql + " values (" + IdPartido.ToString()
        sql = sql + "," + IdEquipo.ToString()
        sql = sql + "," + IdJugada.ToString()
        sql = sql + "," + Tiempo.ToString()
        sql = sql + ")"

        SqlHelper.ExecuteNonQuery(cad, CommandType.Text, sql)
    End Sub

End Class
