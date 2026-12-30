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
  public partial class FrmFechas : System.Web.UI.Page
  {
    private int _colEquipo = -1;

    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        int Id = Convert.ToInt32(Request.QueryString["Id"]);
        CargarNombreTorneo(Id);
        CargarFechas(Id);
      }
    }

    private void CargarNombreTorneo(Int32 Id)
    {
      Torneo obj = new Torneo();
      System.Data.DataTable trdo = obj.TorneoGetbyId(Id);
      string NombreTorneo = "";
      if (trdo.Rows.Count > 0)
      {
        string Nombre = trdo.Rows[0]["Torneo"].ToString();
        string Categoria = trdo.Rows[0]["Temporada"].ToString();
        NombreTorneo = Nombre + " " + Categoria;
      }
      lblTorneo.Text = NombreTorneo;
    }

    private void CargarFechas(int Id)
    {
      Torneo tor = new Torneo();
      int MaximaFecha = tor.GetMaxFecha(Id);
      CmbFechaDesde.Items.Clear();
      CmbFechaHasta.Items.Clear();
      if (MaximaFecha >= 1)
      {
        for (int i = 1; i <= MaximaFecha; i++)
        {
          CmbFechaDesde.Items.Add(new ListItem(i.ToString(), i.ToString()));
          CmbFechaHasta.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        if (CmbFechaDesde.Items.Count > 0)
          CmbFechaDesde.SelectedIndex = 0;
        if (CmbFechaHasta.Items.Count > 0)
          CmbFechaHasta.SelectedIndex = CmbFechaHasta.Items.Count - 1;
      }
      else
      {
        for (int i = 1; i <= 1; i++)
        {
          CmbFechaDesde.Items.Add(new ListItem(i.ToString(), i.ToString()));
          CmbFechaHasta.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
      }
    }

    protected void Grilla_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      if (e.Row.RowType == DataControlRowType.Header)
      {
        string[] destacadas = { "POS", "EQUIPO", "PTS", "PJ" };
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
          TableCell cell = e.Row.Cells[i];
          string texto = (cell.Text ?? string.Empty).Trim().ToUpperInvariant();
          if (Array.IndexOf(destacadas, texto) >= 0)
          {
            cell.CssClass = (cell.CssClass + " col-destacada").Trim();
          }
          if (texto == "EQUIPO")
          {
            _colEquipo = i;
            cell.CssClass = (cell.CssClass + " col-equipo").Trim();
          }
        }
      }

      if (e.Row.RowType == DataControlRowType.DataRow && _colEquipo >= 0 && _colEquipo < e.Row.Cells.Count)
      {
        e.Row.Cells[_colEquipo].CssClass = (e.Row.Cells[_colEquipo].CssClass + " col-equipo").Trim();
      }

      if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
      {
        e.Row.Cells[1].Visible = false;
      }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
      int Id = Convert.ToInt32(Request.QueryString["Id"]);
      int fechaDesde = 0;
      int fechaHasta = 0;
      Tabla obj = new Tabla();
      
      if (int.TryParse(CmbFechaDesde.SelectedValue, out fechaDesde) && int.TryParse(CmbFechaHasta.SelectedValue, out fechaHasta))
      {
        DataView dt = obj.cargarporfechas(Id, fechaDesde, fechaHasta);
        Grilla.DataSource = dt;
        Grilla.DataBind();
        CargarNombreTorneoConFechas(Id, fechaDesde, fechaHasta);
        CargarFoto();
          // Valores seleccionados: fechaDesde y fechaHasta
      }
    }

    private void CargarNombreTorneoConFechas(Int32 Id,int Desde,int Hasta)
    {
      Torneo obj = new Torneo();
      System.Data.DataTable trdo = obj.TorneoGetbyId(Id);
      string NombreTorneo = "";
      string Poiciones = "Posiciones entre la fecha " + Desde.ToString() + " y " + Hasta.ToString();
      if (trdo.Rows.Count > 0)
      {
        string Nombre = trdo.Rows[0]["Torneo"].ToString();
        string Categoria = trdo.Rows[0]["Temporada"].ToString();
        NombreTorneo = Nombre + " " + Categoria;
      }
      lblTorneo.Text = NombreTorneo + " " + Poiciones;
    }

    private void CargarFoto()
    {
      int IdEquipo = 0;
      string Foto = "";
      string Ruta = "";
      foreach (GridViewRow Fila in Grilla.Rows)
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
