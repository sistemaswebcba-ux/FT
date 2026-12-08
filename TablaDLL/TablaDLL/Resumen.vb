Imports System.Data
Imports Microsoft.ApplicationBlocks.Data
Public Class Resumen
    Public Function GetResumenxCondicion(ByVal Condicion As String, ByVal IdTorneo As Integer) As Integer
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select sum(" + Condicion + ")"
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"
        sql = sql + " and " + Condicion + "=1"
        Dim resul As Integer = 0
        resul = SqlHelper.ExecuteScalar(cad, CommandType.Text, sql)
        Return resul
    End Function

    Public Function GetResumenxGoles(ByVal Condicion As String, ByVal IdTorneo As Integer) As Integer
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select sum(" + Condicion + ")"
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"
        Dim resul As Integer = 0
        resul = SqlHelper.ExecuteScalar(cad, CommandType.Text, sql)
        Return resul
    End Function

    Public Function GetResumenxResultados(ByVal IdTorneo As Integer) As DataTable
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select gl,gv,count(IdTorneo) as can"
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"
        sql = sql + " group by gl,gv"
        sql = sql + " order by can desc"

        Dim resul As DataTable
        resul = SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)
        Return resul
    End Function

    Public Function GetResumenxEquipoLocal(ByVal IdEquipo As Integer, ByVal IdTorneo As Integer) As DataTable
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select gl,gv,count(IdTorneo) as can"
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"
        If (IdEquipo <> 0) Then
            sql = sql + " and IdLocal =" + IdEquipo.ToString()
        End If

        sql = sql + " group by gl,gv"
        sql = sql + " order by can desc"

        Dim resul As DataTable
        resul = SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)
        Return resul
    End Function

    Public Function GetResumenxEquipoVisitante(ByVal IdEquipo As Integer, ByVal IdTorneo As Integer) As DataTable
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select gl,gv,count(IdTorneo) as can"
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"
        If (IdEquipo <> 0) Then
            sql = sql + " and IdVisitante =" + IdEquipo.ToString()
        End If

        sql = sql + " group by gl,gv"
        sql = sql + " order by can desc"
        Dim resul As DataTable
        resul = SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)
        Return resul
    End Function

    Public Function GetResumenxTorneo(ByVal IdTorneo As Integer) As DataView
        Dim con As New Conexion()
        Dim cad As String
        cad = con.Cadena()
        Dim sql As String = ""
        sql = "select gl,gv,count(IdTorneo) as can "
        sql = sql + " from fixture "
        sql = sql + " where IdTorneo =" + IdTorneo.ToString()
        sql = sql + " and jugo =1"

        sql = sql + " group by gl,gv"
        sql = sql + " order by can desc"

        Dim resul As DataTable
        resul = SqlHelper.ExecuteDataset(cad, CommandType.Text, sql).Tables(0)

        Dim tb As New DataTable
        tb.Columns.Add("ORDEN")
        tb.Columns.Add("RESULTADO")
        tb.Columns.Add("FRECUENCIA", GetType(Integer))
        tb.Columns.Add("VEP")
        tb.Columns.Add("POR")
        Dim vep As String = ""
        Dim gf, gc, dif As Integer
        Dim totalPartidos As Integer = 0
        Dim por As Double = 0
        Dim can As Integer = 0
        Dim i As Integer
        For i = 0 To resul.Rows.Count - 1
            totalPartidos = totalPartidos + Convert.ToInt32(resul.Rows(i)("can").ToString())
        Next
        For i = 0 To resul.Rows.Count - 1
            Dim r As DataRow
            r = tb.NewRow
            gf = Convert.ToInt32(resul.Rows(i)("gl").ToString())
            gc = Convert.ToInt32(resul.Rows(i)("gv").ToString())
            dif = gf - gc
            r(0) = (i + 1)
            r(1) = resul.Rows(i)("gl").ToString() + "-" + resul.Rows(i)("gv").ToString()
            r(2) = Convert.ToInt32(resul.Rows(i)("can").ToString())
            can = Convert.ToInt32(resul.Rows(i)("can").ToString())
            If dif = 0 Then
                vep = "Empate"
            End If
            If dif > 0 Then
                vep = "Local"
            End If
            If dif < 0 Then
                vep = "Visitante"
            End If
            r(3) = vep
            por = (can / totalPartidos * 100)
            por = System.Math.Round(por, 2)
            r(4) = Convert.ToInt32(por)
            tb.Rows.Add(r)
        Next
        Dim dv As New DataView
        dv = tb.DefaultView
        dv.Sort = "FRECUENCIA desc"
        Return dv

    End Function

End Class
