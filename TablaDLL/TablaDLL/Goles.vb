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

    Public Sub Insertar(IdPartido As Integer, IdEquipo As Integer, IdJugada As Integer, Tiempo As Integer, IdRival As Integer
                        )
        Dim sql As String
        sql = "insert into Goles(IdPartido,IdEquipo,IdJugada,Tiempo,IdRival) "
        sql = sql + " values (" + IdPartido.ToString()
        sql = sql + "," + IdEquipo.ToString()
        sql = sql + "," + IdJugada.ToString()
        sql = sql + "," + Tiempo.ToString()
        sql = sql + "," + IdRival.ToString()
        sql = sql + ")"

        SqlHelper.ExecuteNonQuery(cad, CommandType.Text, sql)
    End Sub

    Public Function GetResumenGolesxEquipo(IdEquipo As Integer, IdTorneo As Integer) As DataTable
        Dim sql As String
        sql = "select j.Jugada ,count(IdGol) as Cantidad "
        sql = sql + " from goles g, jugada j , Fixture f "
        sql = sql + " where g.IdJugada = j.Id "
        sql = sql + " and f.IdPartido = g.IdPartido "
        If (IdEquipo <> 0) Then
            sql = sql + " and g.IdEquipo = " + IdEquipo.ToString()
        End If
        sql = sql + " and  f.IdTorneo = " + IdTorneo.ToString()
        sql = sql + " group by  j.Jugada "
        Return SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)
    End Function


    Public Function GetResumenGolesTiempoxEquipo(IdEquipo As Integer, IdTorneo As Integer) As DataTable
        Dim sql As String
        sql = ""
        sql = sql + " select g.Tiempo ,count(IdGol) as Cantidad  "
        sql = sql + " from goles g, jugada j , Fixture f "
        sql = sql + " where g.IdJugada = j.Id "
        sql = sql + " and f.IdPartido = g.IdPartido  "
        If (IdEquipo <> 0) Then
            sql = sql + " and g.IdEquipo = " + IdEquipo.ToString()
        End If
        sql = sql + " and  f.IdTorneo = " + IdTorneo.ToString()
        sql = sql + " group by  g.Tiempo "
        Return SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)
    End Function

End Class
