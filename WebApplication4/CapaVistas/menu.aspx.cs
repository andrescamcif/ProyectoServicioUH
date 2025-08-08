using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication4.CapaDatos;

namespace WebApplication4.CapaVistas
{
    public partial class menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mensaje.Text = "Bienvenido: " + Session["nombre"] + " Rol: " + Session["rolID"];
        }
    }
}