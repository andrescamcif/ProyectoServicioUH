using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication4.CapaDatos;
using WebApplication4.CapaLogica;

namespace WebApplication4.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Cls_Rol roles = new Cls_Rol();
            GridView1.DataSource = "";
                if (roles.id == 2)  // administrador
                      Cargarusuario();
                else
                      Cargarusuario2();

        }

        private void Cargarusuario()
        {
            
            List<Cls_usuario> usuarios = usuario_logica.ObtenerUsuarios();

            GridView1.DataSource = usuarios;
            GridView1.DataBind();
        }
        private void Cargarusuario2()
        {
            List<Cls_usuario> usuarios = usuario_logica.ObtenerUsuariosFiltro();

            GridView1.DataSource = usuarios;
            GridView1.DataBind();
        }
    }
}