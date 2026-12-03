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
  public partial class FrmCargarPromedio : System.Web.UI.Page
  {
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
      {
        CargarEquipos();
      }
    }

    private void CargarEquipos()
    {
      Equipo eq = new Equipo();
      DataTable trdo = eq.EquiposGetbyCategoria(1);
      Grilla.DataSource = trdo;
      Grilla.DataBind();
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
      int IdTorneo = 2;
      int Temp2 = 0;
      int Temp3 = 0;
      int Pj = 0;
      int IdEquipo = 0;
      int b = 0;
      Promedio objProm = new Promedio();
      foreach (GridViewRow Fila in Grilla.Rows)
      {
        Temp2 = 0;
        Temp3 = 0;
        Pj = 0;
        IdEquipo = Convert.ToInt32(Fila.Cells[0].Text);
        TextBox txtTemp2 = Fila.FindControl("txtTemp2") as TextBox;
        TextBox txtTemp3 = Fila.FindControl("txtTemp3") as TextBox;
        TextBox txtPj = Fila.FindControl("txtPj") as TextBox;
        if (txtTemp2.Text != "")
        {
          Temp2 = Convert.ToInt16(txtTemp2.Text);
        }

        if (txtTemp3.Text != "")
        {
          Temp3 = Convert.ToInt16(txtTemp3.Text);
        }

        if (txtPj.Text != "")
        {
          Pj = Convert.ToInt16(txtPj.Text);
        }
        objProm.Insertar(IdTorneo, IdEquipo, Temp2, Temp3, Pj);
        b = 1;
      }
      if (b ==1)
      {
        Response.Write("Datos grabados correctamente");
      }
    }
  }
}

