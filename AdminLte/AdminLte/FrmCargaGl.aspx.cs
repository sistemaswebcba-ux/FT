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
  public partial class FrmCargaGl : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
        int IdPartido = Convert.ToInt32(Request.QueryString["IdPartido"]);
        CargarGrilla(IdPartido);
         }
    }

    private void CargarGrilla (int IdPartido)
    {
      DataTable tbGoles = new DataTable();
      tbGoles.Columns.Add("IdEquipo");
      tbGoles.Columns.Add("Equipo");
      tbGoles.Columns.Add("IdRival");
      tbGoles.Columns.Add("Rival");
      string Local = "", Visitante = "";
      int gl = 0, gv = 0, i = 0,IdLocal = 0, IdVisitante = 0;
      Fixture fix = new Fixture();
      DataTable trdo = fix.GetFixturexPartido(IdPartido);
      if (trdo.Rows.Count >0)
      {
        Local = trdo.Rows[0]["Local"].ToString();
        Visitante = trdo.Rows[0]["Visitante"].ToString();

        gl = Convert.ToInt32(trdo.Rows[0]["gl"].ToString());
        gv = Convert.ToInt32(trdo.Rows[0]["gv"].ToString());
        IdLocal = Convert.ToInt32(trdo.Rows[0]["IdLocal"].ToString());
        IdVisitante = Convert.ToInt32(trdo.Rows[0]["IdVisitante"].ToString());
        if (gl>0)
        {
          for ( i = 0; i < gl; i++)
          {
            DataRow fila = tbGoles.NewRow();
            fila[0] = IdLocal;
            fila[1] = Local;
            fila[2] = IdVisitante;
            fila[3] = Visitante;
            tbGoles.Rows.Add(fila);
          }
        }

        if (gv > 0)
        {
          for ( i = 0; i < gv; i++)
          {
            DataRow fila = tbGoles.NewRow();
            fila[0] = IdVisitante;
            fila[1] = Visitante;
            fila[2] = IdLocal;
            fila[3] = Local;
            tbGoles.Rows.Add(fila);
          }
        }
        Grilla.DataSource = tbGoles;
        Grilla.DataBind();
        TablaDLL.Jug objJug = new TablaDLL.Jug();
        DataTable tbTiempo = new DataTable();
        tbTiempo = objJug.GetTiempo();
        //CmbJugada
       
        DataTable tbJugada = objJug.GetTipoJugada();
        foreach (GridViewRow row in Grilla.Rows)
        {  //CmbTiempo
           DropDownList CmbJugada = row.FindControl("CmbJugada") as DropDownList;
           CmbJugada.DataSource = tbJugada;
           CmbJugada.DataTextField = "jugada";
           CmbJugada.DataValueField = "id";
           CmbJugada.DataBind();
           DropDownList CmbTiempo = row.FindControl("CmbTiempo") as DropDownList;
           CmbTiempo.DataSource = tbTiempo;
           CmbTiempo.DataTextField = "Nombre";
           CmbTiempo.DataValueField = "IdTiempo";
           CmbTiempo.DataBind();
        }
      }
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
      Goles objGoles = new Goles();
      int IdPartido = Convert.ToInt32(Request.QueryString["IdPartido"]);
      int IdJugada = 0, Tiempo = 0, IdEquipo = 0, IdRival = 0;
      objGoles.BorrarGoles(IdPartido);
      int b = 0;
      foreach (GridViewRow row in Grilla.Rows)
      {
         b = 1;
         DropDownList CmbJugada = row.FindControl("CmbJugada") as DropDownList;
         DropDownList CmbTiempo = row.FindControl("CmbTiempo") as DropDownList;
         IdJugada = Convert.ToInt32(CmbJugada.SelectedValue);
         Tiempo = Convert.ToInt32(CmbTiempo.SelectedValue);
         IdEquipo = Convert.ToInt16(row.Cells[0].Text);
         IdRival = Convert.ToInt16(row.Cells[4].Text);
         objGoles.Insertar(IdPartido, IdEquipo, IdJugada, Tiempo,IdRival);
      }

      if (b == 1)
      {
        lblMensaje.Text = "Datos grabados ";
        Response.Redirect("FrmPartido.aspx");
      }
        
    }
  }
}
