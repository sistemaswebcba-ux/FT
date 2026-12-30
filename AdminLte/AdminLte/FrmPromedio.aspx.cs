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
  public partial class FrmPromedio : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        int Id = Convert.ToInt32(Request.QueryString["IdTorneo"]);
        CargarPromedios(Id);
      }
    }

    protected void Grilla_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
      {
        e.Row.Cells[1].Visible = false;
      }
    }

    private void CargarPromedios(int IdTorneo)
    {
      Tabla objTabla = new Tabla();
      DataView tb = objTabla.TablaPromedios(IdTorneo);
      Grilla.DataSource = tb;
      Grilla.DataBind();
      CargarFoto();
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
