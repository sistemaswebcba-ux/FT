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
  public partial class FrmFixture : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"]);
        Fixture fix = new Fixture();
        int Fecha = fix.MaxFecha(IdTorneo);
        if (Fecha == 0)
          Fecha = 1;
        CargarFixture(IdTorneo, Fecha);
        CargarFoto();
      }
    }

    private void CargarFixture(int IdTorneo, int Fecha)
    {
      lblFecha.Text = Fecha.ToString();
      Fixture fix = new Fixture();
      DataTable trdo = fix.FixtureGetbyFecha(IdTorneo, Fecha);
      Grilla.DataSource = trdo;
      Grilla.DataBind();
      int TotalFechas = fix.TotalFechas(IdTorneo);
      if (Fecha == TotalFechas)
      {
        btnAtraz.Enabled = false;
      }
      else
      {
        btnAtraz.Enabled = true;
      }

      if (Fecha == 1)
      {
        btnSiguiente.Enabled = false;
      }
      else
      {
        btnSiguiente.Enabled = true;
      }

    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
      int Fecha = Convert.ToInt32(lblFecha.Text);
      int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"]);
      Fecha = Fecha - 1;
      CargarFixture(IdTorneo, Fecha);
      CargarFoto();
    }

    protected void btnAtraz_Click(object sender, EventArgs e)
    {
      int Fecha = Convert.ToInt32(lblFecha.Text);
      int IdTorneo = Convert.ToInt32(Request.QueryString["IdTorneo"]);
      Fecha = Fecha + 1;
      CargarFixture(IdTorneo, Fecha);
      CargarFoto();

    }

    protected void Grilla_RowDataBound(object sender, GridViewRowEventArgs e)
    {
      if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
      {
        e.Row.Cells[0].Visible = false;
        e.Row.Cells[1].Visible = false;
      }
    }

    private void CargarFoto()
    {      
      string FotoLocal = "";
      string FotoVisitante = "";
      string Ruta = "";
      foreach (GridViewRow Fila in Grilla.Rows)
      {  //ImgFotoVisitante
        FotoLocal = Fila.Cells[0].Text;
        FotoVisitante = Fila.Cells[1].Text;
        Image ImgFotoLocal = Fila.FindControl("ImgFotoLocal") as Image;
        Image ImgFotoVisitante = Fila.FindControl("ImgFotoVisitante") as Image;       
        Ruta = "~/Imagen/" + FotoLocal;
        ImgFotoLocal.ImageUrl = Ruta;
        Ruta = "~/Imagen/" + FotoVisitante;
        ImgFotoVisitante.ImageUrl = Ruta;
      }
    }
  }
}
