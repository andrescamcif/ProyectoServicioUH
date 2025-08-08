using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication4.CapaConexion;
using WebApplication4.CapaDatos;
using WebApplication4.CapaLogica;

namespace WebApplication4.CapaVistas
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Bingresar_Click(object sender, EventArgs e)
        {
            Cls_usuario usuario = usuario_logica.ValidarUsuario(tusuario.Text, tclave.Text);

            if (usuario != null)
            {
                // Guardar en sesión para reutilizar
                Session["usuario"] = usuario;
                Session["usuarioID"] = usuario.id;
                Session["nombre"] = usuario.nombre;
                Session["rolID"] = usuario.idrol.id;

                if (usuario.idrol.id == 2)
                    Response.Redirect("menu.aspx");
                else
                    Response.Redirect("menu2.aspx");
            }
            else
            {
                Conexion.MostrarAlerta(this, "Usuario o clave incorrecto.");
            }



        }
    }
}