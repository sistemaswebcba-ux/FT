using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using TablaDLL;

namespace AdminLte
{
  public partial class FrmInfoxEquipo : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
          int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"].ToString());
          int IdEquipo = Convert.ToInt32(Request.QueryString["IdEquipo"].ToString());
          Cargar(IdTorneo, IdEquipo);
          CargarResumen(IdTorneo, IdEquipo);
          CargarPartidos(IdTorneo, IdEquipo);
          CargarGoles(IdTorneo, IdEquipo);
      }
    }

    public string Ruta { get; set; }

    private void Cargar (int IdTorneo, int IdEquipo)
    {
       
       Tabla obj = new Tabla();
       DataTable trdo = obj.TablaResumida(IdTorneo, IdEquipo);
       CentrarPJ(Grilla);
       Grilla.DataSource = trdo;
       Grilla.DataBind();
       CargarEquipo();
    }

    private void CargarEquipo()
    {
       int IdEquipo = Convert.ToInt32(Request.QueryString["IdEquipo"].ToString());
       Equipo eq = new Equipo();
       DataTable teq = eq.EquipoGetbyId(IdEquipo);
       if (teq.Rows.Count > 0)
       {
          lblEquipo.Text = teq.Rows[0]["Equipo"].ToString();
          string foto = teq.Rows[0]["Foto"]?.ToString();
          if (!string.IsNullOrEmpty(foto))
          {
             Ruta = "~/Imagen/" + foto;
             ImgEquipo.ImageUrl = Ruta;
          }
       }
    }

    private void CambiarTituloPor (DataTable tb)
    {
      if (tb != null && tb.Columns.Contains("POR"))
      {
        tb.Columns["POR"].ColumnName = "%";
      }
    }

    private void CargarResumen (int IdTorneo, int IdEquipo)
    {
      Tabla obj = new Tabla();
      DataTable trdo = obj.GetResumenLocal(IdTorneo, IdEquipo);
      CambiarTituloPor(trdo);
      CentrarFrecuencia(GrillaLocal);
      GrillaLocal.DataSource = trdo;
      GrillaLocal.DataBind();
      DataTable trdo2 = obj.GetResumenVisitante(IdTorneo, IdEquipo);
      CambiarTituloPor(trdo2);
      CentrarFrecuencia(GrillaVisitantes);
      GrillaVisitantes.DataSource = trdo2;
      GrillaVisitantes.DataBind();
      Resumen objResumen = new Resumen();
      DataTable tbLocal = objResumen.GetResumenxEquipoLocal(IdEquipo, IdTorneo);
      DataTable tbVisitante = objResumen.GetResumenxEquipoVisitante(IdEquipo, IdTorneo);
      DataView tbGeneral = obj.GetResumenGeneral(tbLocal, tbVisitante);
      CambiarTituloPor(tbGeneral.Table);
      CentrarFrecuencia(GrillaGeneral);
      GrillaGeneral.DataSource = tbGeneral;
      GrillaGeneral.DataBind();
      /*
      DataTable tb = new DataTable();
      tb.Columns.Add("RESULTADO");
      tb.Columns.Add("FRECUENCIA");
      tb.Columns.Add("VEP");
      tb.Columns.Add("POR");
      int gf = 0, gc = 0, dif = 0, can = 0;
      Double  por = 0;
      string vep = "";
      Resumen obj = new Resumen();
      DataTable tbLocal = obj.GetResumenxEquipoLocal(IdEquipo, IdTorneo);
      int TotalPartidos = 0;
      for (int i = 0; i < tbLocal.Rows.Count ; i++)
      {
        TotalPartidos = TotalPartidos + Convert.ToInt32 (tbLocal.Rows[i]["can"]); 
      }

      for (int i = 0; i < tbLocal.Rows.Count; i++)
      {
        DataRow r = tb.NewRow();
        gf = Convert.ToInt32(tbLocal.Rows[i]["gl"]);
        gc = Convert.ToInt32(tbLocal.Rows[i]["gv"]);
        dif = gf - gc;
        r[0] = tbLocal.Rows[i]["gl"].ToString() + " - " + tbLocal.Rows[i]["gv"].ToString();
        r[1] = tbLocal.Rows[i]["can"].ToString(); 
        can = Convert.ToInt32(tbLocal.Rows[i]["can"]);
        if (dif == 0)
          vep = "Empate";
        if (dif > 0)
          vep = "Ganó";
        if (dif < 0)
          vep = "Perdío";
        r[2] = vep;
        por = (can * 100 / TotalPartidos );
        r[3] = por;
        tb.Rows.Add(r);

      }
      GrillaLocal.DataSource = tb;
      GrillaLocal.DataBind();
      */
    }

    private void CentrarFrecuencia(GridView grilla)
    {
      grilla.RowDataBound += (s, e) =>
      {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
          return;
        }
        for (int i = 0; i < e.Row.Cells.Count && i < grilla.Columns.Count; i++)
        {
          DataControlField col = grilla.Columns[i];
          string dataField = (col as BoundField)?.DataField;
          if (string.Equals(col.HeaderText, "FRECUENCIA", StringComparison.OrdinalIgnoreCase)
              || string.Equals(dataField, "FRECUENCIA", StringComparison.OrdinalIgnoreCase))
          {
            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[i].Style["text-align"] = "center";
          }
        }
      };
    }

    private void CentrarPJ(GridView gralla)
    {
      gralla.RowDataBound += (s, e) =>
      {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
          return;
        }
        for (int i = 0; i < e.Row.Cells.Count && i < gralla.Columns.Count; i++)
        {
          DataControlField col = gralla.Columns[i];
          string dataField = (col as BoundField)?.DataField;
          if (string.Equals(col.HeaderText, "PJ", StringComparison.OrdinalIgnoreCase)
              || string.Equals(dataField, "pj", StringComparison.OrdinalIgnoreCase))
          {
            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Center;
            e.Row.Cells[i].Style["text-align"] = "center";
          }
        }
      };
    }

    private void AlineacionColumna(GridView gralla, string columna, HorizontalAlign alineacion)
    {
      gralla.RowDataBound += (s, e) =>
      {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
          return;
        }
        for (int i = 0; i < e.Row.Cells.Count && i < gralla.Columns.Count; i++)
        {
          DataControlField col = gralla.Columns[i];
          string dataField = (col as BoundField)?.DataField;
          if (string.Equals(col.HeaderText, columna, StringComparison.OrdinalIgnoreCase)
              || string.Equals(dataField, columna, StringComparison.OrdinalIgnoreCase))
          {
            e.Row.Cells[i].HorizontalAlign = alineacion;
            e.Row.Cells[i].Style["text-align"] = alineacion.ToString().ToLower();
          }
        }
      };
    }

    private void AlineacionEncabezado(GridView gralla, string columna, HorizontalAlign alineacion)
    {
      gralla.RowDataBound += (s, e) =>
      {
        if (e.Row.RowType != DataControlRowType.Header)
        {
          return;
        }
        for (int i = 0; i < e.Row.Cells.Count && i < gralla.Columns.Count; i++)
        {
          DataControlField col = gralla.Columns[i];
          string dataField = (col as BoundField)?.DataField;
          if (string.Equals(col.HeaderText, columna, StringComparison.OrdinalIgnoreCase)
              || string.Equals(dataField, columna, StringComparison.OrdinalIgnoreCase))
          {
            e.Row.Cells[i].HorizontalAlign = alineacion;
            e.Row.Cells[i].Style["text-align"] = alineacion.ToString().ToLower();
          }
        }
      };
    }

    private void CargarPartidos (int IdTorneo, int IdEquipo)
    {
      Fixture fix = new Fixture();
      DataTable trdo = fix.FixtureGetbyEquipo(IdTorneo, IdEquipo);
      AlineacionColumna(GrillaPartidos, "local", HorizontalAlign.Left);
      AlineacionColumna(GrillaPartidos, "visitante", HorizontalAlign.Left);
      AlineacionColumna(GrillaPartidos, "gl", HorizontalAlign.Center);
      AlineacionEncabezado(GrillaPartidos, "local", HorizontalAlign.Left);
      AlineacionEncabezado(GrillaPartidos, "visitante", HorizontalAlign.Left);
      GrillaPartidos.DataSource = trdo;
      GrillaPartidos.DataBind();
    }

    private void CargarGoles(int IdTorneo, int IdEquipo)
    {
      int Total = 0, Goles = 0, PorEntero = 0;
      Double Por = 0;
      Goles obj = new Goles();
      DataTable trdo = obj.GetResumenGolesxEquipo(IdEquipo, IdTorneo);
      if (trdo.Rows.Count >0)
      {
        for (int i = 0; i < trdo.Rows.Count ; i++)
        {
          Total = Total + Convert.ToInt32(trdo.Rows[i]["Cantidad"]);
        }
        DataTable tbGoles = new DataTable();
        tbGoles.Columns.Add("Jugada");
        tbGoles.Columns.Add("Cantidad");
        tbGoles.Columns.Add("Por");
        for (int i = 0; i < trdo.Rows.Count; i++)
        {
          DataRow r = tbGoles.NewRow();
          r[0] = trdo.Rows[i]["Jugada"].ToString();
          Goles = Convert.ToInt32(trdo.Rows[i]["Cantidad"].ToString());
          Por =(Double) Goles * 100 / Total;
          PorEntero = (int)Math.Round(Por);
          r[1] = Goles;
          r[2] = PorEntero;
          tbGoles.Rows.Add(r);
        }
        GrillaGoles.DataSource = tbGoles;
        GrillaGoles.DataBind();
        RegistrarGraficoGoles(tbGoles);
        CargarGraficoGoles(IdTorneo, IdEquipo);
      }

    }

    private void RegistrarGraficoGoles(DataTable goles)
    {
      var labels = goles.Rows.Cast<DataRow>()
        .Select(r => r["Jugada"] == DBNull.Value ? string.Empty : r["Jugada"].ToString())
        .ToList();
      var cantidades = goles.Rows.Cast<DataRow>()
        .Select(r => r["Cantidad"] == DBNull.Value ? 0 : Convert.ToInt32(r["Cantidad"]))
        .ToList();

      var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
      string labelsJson = serializer.Serialize(labels).Replace("</", "<\\/");
      string dataJson = serializer.Serialize(cantidades).Replace("</", "<\\/");

      string script = $@"
document.addEventListener('DOMContentLoaded', function () {{
    var canvas = document.getElementById('graficoGoles');
    if (!canvas || typeof Chart === 'undefined') {{
        return;
    }}

    var graficoGoles = new Chart(canvas.getContext('2d'), {{
        type: 'bar',
        data: {{
            labels: {labelsJson},
            datasets: [{{
                label: 'Cantidad',
                data: {dataJson},
                borderWidth: 1
            }}]
        }},
        options: {{
            responsive: true,
            maintainAspectRatio: false,
            scales: {{
                y: {{
                    beginAtZero: true,
                    ticks: {{
                        precision: 0
                    }}
                }}
            }}
        }}
    }});

    var tabGoles = document.getElementById('tab-Goles');
    if (tabGoles) {{
        tabGoles.addEventListener('shown.bs.tab', function () {{
            graficoGoles.resize();
        }});
    }}
}});";

      ClientScript.RegisterStartupScript(GetType(), "graficoGoles", script, true);
    }

    private void CargarGraficoGoles (int IdTorneo, int IdEquipo)
    {
      int Goles = 0, Total = 0, PorEntero = 0;
      Double Por = 0;
      Goles obj = new Goles();
      DataTable trdo = obj.GetResumenGolesTiempoxEquipo(IdEquipo, IdTorneo);
      DataTable tbTiempo = new DataTable();
      tbTiempo.Columns.Add("Tiempo");
      tbTiempo.Columns.Add("Cantidad");
      tbTiempo.Columns.Add("Por");
      for (int i = 0; i < trdo.Rows.Count; i++)
      {
        Total = Total + Convert.ToInt32(trdo.Rows[i]["Cantidad"]);
      }
      for (int i = 0; i < trdo.Rows.Count; i++)
      {
        DataRow r = tbTiempo.NewRow();
        r[0] = trdo.Rows[i]["Tiempo"].ToString();
        Goles = Convert.ToInt32(trdo.Rows[i]["Cantidad"].ToString());
        Por =(Double) Goles * 100 / Total;
        PorEntero = (int)Math.Round(Por);
        r[1] = Goles;
        r[2] = PorEntero;
        tbTiempo.Rows.Add(r);
      }
      RegistrarGraficoTiempo(tbTiempo);
    }

    private void RegistrarGraficoTiempo(DataTable tiempo)
    {
      var labels = tiempo.Rows.Cast<DataRow>()
        .Select(r => r["Tiempo"] == DBNull.Value ? string.Empty : r["Tiempo"].ToString())
        .ToList();
      var porcentajes = tiempo.Rows.Cast<DataRow>()
        .Select(r => r["Por"] == DBNull.Value ? 0 : Convert.ToInt32(r["Por"]))
        .ToList();

      var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
      string labelsJson = serializer.Serialize(labels).Replace("</", "<\\/");
      string dataJson = serializer.Serialize(porcentajes).Replace("</", "<\\/");

      string script = $@"
document.addEventListener('DOMContentLoaded', function () {{
    var canvas = document.getElementById('graficoTiempo');
    if (!canvas || typeof Chart === 'undefined') {{
        return;
    }}

    var graficoTiempo = new Chart(canvas.getContext('2d'), {{
        type: 'pie',
        data: {{
            labels: {labelsJson},
            datasets: [{{
                label: 'Porcentaje',
                data: {dataJson},
                borderWidth: 1
            }}]
        }},
        options: {{
            responsive: true,
            maintainAspectRatio: false,
            plugins: {{
                tooltip: {{
                    callbacks: {{
                        label: function(context) {{
                            return context.label + ': ' + context.formattedValue + '%';
                        }}
                    }}
                }}
            }}
        }}
    }});

    var tabGoles = document.getElementById('tab-Goles');
    if (tabGoles) {{
        tabGoles.addEventListener('shown.bs.tab', function () {{
            graficoTiempo.resize();
        }});
    }}
}});";

      ClientScript.RegisterStartupScript(GetType(), "graficoTiempo", script, true);
    }

  }
}
