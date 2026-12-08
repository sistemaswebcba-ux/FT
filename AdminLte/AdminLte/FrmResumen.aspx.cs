using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TablaDLL;

namespace AdminLte
{
  public partial class FrmResumen : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"]);
        CargarNombreTorneo(IdTorneo);
        CargarGrilla(IdTorneo);
        CargarGoles(IdTorneo);
      }
    }

    private void CargarNombreTorneo(Int32 Id)
    {
      Torneo obj = new Torneo();
      DataTable trdo = obj.TorneoGetbyId(Id);
      string NombreTorneo = "";
      if (trdo.Rows.Count > 0)
      {
        string Nombre = trdo.Rows[0]["Torneo"].ToString();
        string Categoria = trdo.Rows[0]["Temporada"].ToString();
        NombreTorneo = Nombre + " " + Categoria;
      }
      lblTorneo.Text = NombreTorneo;
    }

    private void CambiarTituloPor(DataTable tb)
    {
      if (tb != null && tb.Columns.Contains("POR"))
      {
        tb.Columns["POR"].ColumnName = "%";
      }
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

    private DataView OrdenarPorFrecuencia(DataTable tb)
    {
      DataView vista = tb.DefaultView;
      vista.Sort = "FRECUENCIA desc";
      return vista;
    }

    private void CargarGrilla(int IdTorneo)
    {
      Tabla obj = new Tabla();
      Resumen objResumen = new Resumen();
      DataView tbGeneral = objResumen.GetResumenxTorneo(IdTorneo);
      CambiarTituloPor(tbGeneral.Table);
      CentrarFrecuencia(GrillaGeneral);
      tbGeneral.Sort = "FRECUENCIA desc";
      GrillaGeneral.DataSource = tbGeneral;
      GrillaGeneral.DataBind();
    }

    private void CargarGoles(int IdTorneo)
    {
      // IdEquipo = 0: resumen general del torneo (sin filtro por equipo)
      int IdEquipo = 0;
      int Total = 0, Goles = 0, Por = 0;
      Goles obj = new Goles();
      DataTable trdo = obj.GetResumenGolesxEquipo(IdEquipo, IdTorneo);
      if (trdo.Rows.Count > 0)
      {
        for (int i = 0; i < trdo.Rows.Count; i++)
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
          Por = Total > 0 ? Goles * 100 / Total : 0;
          r[1] = Goles;
          r[2] = Por;
          tbGoles.Rows.Add(r);
        }
        GrillaGoles.DataSource = tbGoles;
        GrillaGoles.DataBind();
        RegistrarGraficoGoles(tbGoles);
        CargarGraficoGoles(IdTorneo, IdEquipo);
      }
      else
      {
        // Sin registros de goles: ocultar el tab y su contenido
        TabGoles.Visible = false;
        ContentGoles.Visible = false;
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

    var tabGoles = document.getElementById('tab-goles');
    if (tabGoles) {{
        tabGoles.addEventListener('shown.bs.tab', function () {{
            graficoGoles.resize();
        }});
    }}
}})";

      ClientScript.RegisterStartupScript(GetType(), "graficoGoles", script, true);
    }

    private void CargarGraficoGoles(int IdTorneo, int IdEquipo)
    {
      int Goles = 0, Total = 0, Por = 0;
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
        Por = Total > 0 ? Goles * 100 / Total : 0;
        r[1] = Goles;
        r[2] = Por;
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

    var tabGoles = document.getElementById('tab-goles');
    if (tabGoles) {{
        tabGoles.addEventListener('shown.bs.tab', function () {{
            graficoTiempo.resize();
        }});
    }}
}})";

      ClientScript.RegisterStartupScript(GetType(), "graficoTiempo", script, true);
    }

    protected void btnAbrir_Click(object sender, EventArgs e)
    {
      Button btnAbrir = (Button)sender;
      GridViewRow fila = (GridViewRow)btnAbrir.NamingContainer;
      string Rdo = fila.Cells[2].Text;
      string[] Vec = Rdo.Split('-');
      int Gl = 0, Gv = 0;
      Gl = Convert.ToInt16(Vec[0]);
      Gv = Convert.ToInt16(Vec[1]);
      Fixture fix = new Fixture();
      int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"]);
      DataTable trdo = fix.GetFixturexGoles(IdTorneo, Gl, Gv);
      GrillaPartidos.DataSource = trdo;
      GrillaPartidos.DataBind();
      TabPartidos.Visible = true;
      ContentPartidos.Visible = true;
      ClientScript.RegisterStartupScript(GetType(), "mostrarTabPartidos", @"
document.addEventListener('DOMContentLoaded', function () {
    var tabPartidos = document.getElementById('tab-partidos');
    if (tabPartidos && typeof bootstrap !== 'undefined') {
        bootstrap.Tab.getOrCreateInstance(tabPartidos).show();
    }
});", true);

    }
  }
}
