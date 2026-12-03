Imports Microsoft.ApplicationBlocks.Data
Imports System.Data
Public Class Promedio
    Public cad As String
    Public Sub New()
        Dim con As New Conexion()
        cad = con.Cadena()
    End Sub
    Public Sub Insertar(IdTorneo As Integer, IdEquipo As Integer,
                        Temp2 As Integer, Temp3 As Integer, Pj As Integer)
        Dim sql As String
        sql = "insert into Promedios (IdTorneo,IdEquipo,Temp2 "
        sql = sql + " ,Temp3,Pj ) "
        sql = sql + " values (" + IdTorneo.ToString()
        sql = sql + "," + IdEquipo.ToString()
        sql = sql + "," + Temp2.ToString()
        sql = sql + "," + Temp3.ToString()
        sql = sql + "," + Pj.ToString()
        sql = sql + ")"
        SqlHelper.ExecuteNonQuery(cad, CommandType.Text, sql)
    End Sub
End Class
