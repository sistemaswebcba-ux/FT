using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TablaDLL;

namespace AdminLte
{                     //FrmTabla?Id=2
  public partial class FrmTabla : System.Web.UI.Page
  {
    private int _colEquipo = -1;

    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        int Id = Convert.ToInt32(Request.QueryString["Id"]);
        string Tipo = Request.QueryString["t"].ToString();
        CargarNombreTorneo(Id,Tipo);
        CargarTabla(Id,Tipo);
      }
    }

    private void CargarTabla(Int32 Id, string Tipo)
    {
      Tabla obj = new Tabla();
      switch(Tipo)
      {
        case "a":
          DataView tb = obj.TablaGral(Id);
          Grilla.DataSource = tb;
          Grilla.DataBind();
          CargarFoto();
          break;
        case "l":
          DataTable tl = obj.CargarTablaL(Id);
          Grilla.DataSource = tl;
          Grilla.DataBind();
          CargarFoto();
          break;
        case "v":
          DataTable tv = obj.CargarTablaV(Id);
          Grilla.DataSource = tv;
          Grilla.DataBind();
          CargarFoto();
          break;
      }
     
    }

    private void CargarNombreTorneo(Int32 Id, string Tipo)
    {
      Torneo obj = new Torneo();
      DataTable trdo = obj.TorneoGetbyId(Id);
      String Nombre = "";
      string Categoria = "";
      string NombreTorneo = "";
      if (trdo.Rows.Count >0)
      {
        Nombre = trdo.Rows[0]["Torneo"].ToString();
        Categoria = trdo.Rows[0]["Temporada"].ToString();
        NombreTorneo = Nombre + " " + Categoria;
        
      }

      switch(Tipo)
      {
        case "a":
          NombreTorneo = NombreTorneo + " Tabla Anual"; 
          break;
        case "l":
          NombreTorneo = NombreTorneo + " Tabla Locales";
          break;
        case "v":
          NombreTorneo = NombreTorneo + " Tabla Visitantes";
          break;
      }
      lblTorneo.Text = NombreTorneo;

    }

    protected void Grilla_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      if (e.Row.RowType == DataControlRowType.Header)
      {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
          TableCell cell = e.Row.Cells[i];
          string texto = (cell.Text ?? string.Empty).Trim().ToUpperInvariant();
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
        // Ocultar IdEquipo (columna 1)
        if (e.Row.Cells.Count > 1)
          e.Row.Cells[1].Visible = false;
      }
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
