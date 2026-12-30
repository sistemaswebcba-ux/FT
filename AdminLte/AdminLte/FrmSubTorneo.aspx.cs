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
  public partial class FrmSubTorneo : System.Web.UI.Page
  {
    private int _grilla2EquipoColIndex = -1;
    private int _grilla3LocalColIndex = -1;
    private int _grilla3VisitanteColIndex = -1;

    protected void Page_Load(object sender, EventArgs e)
    {
       if (!IsPostBack)
      {
        int Id = Convert.ToInt32(Request.QueryString["Id"]);
        CargarEquipos(Id);
      }
    }

    private void CargarEquipos(int IdTorneo)
    {
      Equipo eq = new Equipo();
      DataTable trdo = eq.EquiposGetbyEquiposxTorneo(IdTorneo);
      Grilla.DataSource = trdo;
      Grilla.DataBind();
    }

    protected void Grilla_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
      {
        if (e.Row.Cells.Count > 1)
          e.Row.Cells[1].Visible = false;

        if (e.Row.Cells.Count > 2)
        {
          e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left;
          e.Row.Cells[2].CssClass = (e.Row.Cells[2].CssClass + " text-start").Trim();
        }
      }
    }

    protected void Grilla2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      // Columnas declaradas en Grilla2: 0 = POS, 1 = IDEQUIPO, 2 = foto, 3 = Equipo, ...
      const int ColPos = 0;
      const int ColIdEquipo = 1;

      if (e.Row.RowType == DataControlRowType.Header)
      {
        // Ocultar la columna IDEQUIPO en el encabezado; la columna Pos queda visible.
        if (e.Row.Cells.Count > ColIdEquipo)
          e.Row.Cells[ColIdEquipo].Visible = false;

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
          if (string.Equals(e.Row.Cells[i].Text, "Equipo", StringComparison.OrdinalIgnoreCase))
          {
            _grilla2EquipoColIndex = i;
            e.Row.Cells[i].HorizontalAlign = HorizontalAlign.Left;
            e.Row.Cells[i].CssClass = (e.Row.Cells[i].CssClass + " text-start").Trim();
            break;
          }
        }
      }
      else if (e.Row.RowType == DataControlRowType.DataRow)
      {
        // Ocultar el dato de IDEQUIPO. La celda sigue existiendo en el servidor
        // (CargarFoto lee Fila.Cells[1].Text); solo deja de renderizarse.
        if (e.Row.Cells.Count > ColIdEquipo)
          e.Row.Cells[ColIdEquipo].Visible = false;

        // Numerar la columna Pos en el orden mostrado: 1, 2, 3 ... hasta la ultima fila.
        if (e.Row.Cells.Count > ColPos)
          e.Row.Cells[ColPos].Text = (e.Row.RowIndex + 1).ToString();

        if (_grilla2EquipoColIndex >= 0 && _grilla2EquipoColIndex < e.Row.Cells.Count)
        {
          e.Row.Cells[_grilla2EquipoColIndex].HorizontalAlign = HorizontalAlign.Left;
          e.Row.Cells[_grilla2EquipoColIndex].CssClass = (e.Row.Cells[_grilla2EquipoColIndex].CssClass + " text-start").Trim();
        }
      }
    }

    protected void Grilla3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      GridView grid = sender as GridView;
      if (grid == null)
        return;

      int localIndex = -1;
      int visitanteIndex = -1;
      for (int i = 0; i < grid.Columns.Count; i++)
      {
        BoundField bf = grid.Columns[i] as BoundField;
        if (bf == null)
          continue;
        if (localIndex == -1 && string.Equals(bf.DataField, "local", StringComparison.OrdinalIgnoreCase))
          localIndex = i;
        else if (visitanteIndex == -1 && string.Equals(bf.DataField, "visitante", StringComparison.OrdinalIgnoreCase))
          visitanteIndex = i;
      }

      if (e.Row.RowType == DataControlRowType.Header)
      {
        _grilla3LocalColIndex = -1;
        _grilla3VisitanteColIndex = -1;
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
          if (_grilla3LocalColIndex == -1 && string.Equals(e.Row.Cells[i].Text, "Local", StringComparison.OrdinalIgnoreCase))
            _grilla3LocalColIndex = i;
          else if (_grilla3VisitanteColIndex == -1 && string.Equals(e.Row.Cells[i].Text, "Visitante", StringComparison.OrdinalIgnoreCase))
            _grilla3VisitanteColIndex = i;
        }
        if (_grilla3LocalColIndex == -1)
          _grilla3LocalColIndex = localIndex;
        if (_grilla3VisitanteColIndex == -1)
          _grilla3VisitanteColIndex = visitanteIndex;

        AlinearGrilla3(e.Row, _grilla3LocalColIndex);
        AlinearGrilla3(e.Row, _grilla3VisitanteColIndex);
      }
      else if (e.Row.RowType == DataControlRowType.DataRow)
      {
        AlinearGrilla3(e.Row, localIndex);
        AlinearGrilla3(e.Row, visitanteIndex);
      }
    }

    private void AlinearGrilla3(GridViewRow fila, int indice)
    {
      if (indice >= 0 && indice < fila.Cells.Count)
      {
        fila.Cells[indice].HorizontalAlign = HorizontalAlign.Left;
        fila.Cells[indice].CssClass = (fila.Cells[indice].CssClass + " text-start").Trim();
      }
    }

    private static void OrdenarFixture(DataView vista)
    {
      DataTable tabla = vista.Table;
      if (tabla == null)
        return;

      // Claves auxiliares: número de fecha y día del partido como fecha real,
      // así ordena bien aunque las columnas vengan como texto.
      if (!tabla.Columns.Contains("_ordenFechaNum"))
        tabla.Columns.Add("_ordenFechaNum", typeof(int));
      if (!tabla.Columns.Contains("_ordenFechaDia"))
        tabla.Columns.Add("_ordenFechaDia", typeof(DateTime));

      bool tieneFecha = tabla.Columns.Contains("fecha");
      bool tieneDia = tabla.Columns.Contains("fechapartido");
      foreach (DataRow fila in tabla.Rows)
      {
        int numero = int.MaxValue;
        int parseado;
        if (tieneFecha && int.TryParse(Convert.ToString(fila["fecha"]), out parseado))
          numero = parseado;
        fila["_ordenFechaNum"] = numero;

        DateTime dia = DateTime.MaxValue;
        if (tieneDia)
          DateTime.TryParse(Convert.ToString(fila["fechapartido"]), out dia);
        fila["_ordenFechaDia"] = dia;
      }

      vista.Sort = "_ordenFechaNum asc, _ordenFechaDia asc";
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
      int IdTorneo = 0;
      IdTorneo = Convert.ToInt32(Request.QueryString["Id"]);
      int Can = 0;
      foreach (GridViewRow Fila in Grilla.Rows)
      {
        CheckBox chk = Fila.FindControl("chk") as CheckBox;
        if (chk != null && chk.Checked)
          Can++;
      }

      if (Can == 0)
      {
        ClientScript.RegisterStartupScript(GetType(), "SinSeleccion", "alert('Debe seleccionar un equipo');", true);
        return;
      }

      int[] Vec = new int[Can];
      int i = 0;
      foreach (GridViewRow Fila in Grilla.Rows)
      {
        CheckBox chk = Fila.FindControl("chk") as CheckBox;
        if (chk != null && chk.Checked)
        {
          Vec[i] = Convert.ToInt32(Fila.Cells[1].Text);
          i++;
        }
         
      }

      Tabla obj = new Tabla();
      DataTable tb = obj.MiniTorneos(Vec, Can, IdTorneo);

      if (tb != null)
      {
        for (int j = 0; j < tb.Rows.Count; j++)
        {
          tb.Rows[j]["Pos"] = j + 1;
        }

        _grilla2EquipoColIndex = -1;
        Grilla2.DataSource = tb;
        Grilla2.DataBind();
        CargarFoto();
      }

      Fixture Fix = new Fixture();
      DataView dv2 = Fix.GetFixtureByMinitorneo(Vec, i, IdTorneo);
      OrdenarFixture(dv2);
      Grilla3.DataSource = dv2;
      Grilla3.DataBind();
      string script = "document.addEventListener('DOMContentLoaded', function () { var tabEl = document.getElementById('tab-tabla'); if (tabEl && window.bootstrap) { bootstrap.Tab.getOrCreateInstance(tabEl).show(); } });";
      ClientScript.RegisterStartupScript(GetType(), "MostrarTabTabla", script, true);
    }

    private void CargarFoto()
    {  
      int IdEquipo = 0;
      string Foto = "";
      string Ruta = "";
      foreach (GridViewRow Fila in Grilla2.Rows)
      {
        IdEquipo = Convert.ToInt32(Fila.Cells[1].Text);
        Image ImgFoto = Fila.FindControl("ImgFoto") as Image;
        Foto = GetFoto(IdEquipo);
        Ruta = "~/Imagen/" + Foto;
        ImgFoto.ImageUrl = Ruta;
      }
    }

    private string GetFoto(int IdEquipo)
    {
      string ruta = "";
      Equipo eq = new Equipo();
      DataTable trdo = eq.EquipoGetbyId(IdEquipo);
      if (trdo.Rows.Count > 0)
      {
        ruta = trdo.Rows[0]["Foto"].ToString();
      }
      return ruta;
    }


  }
}
