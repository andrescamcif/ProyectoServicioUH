using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace WebApplication4.CapaDatos
{
    public class Cls_usuario
    {
        public  int id { get; set; }
        public  string nombre { get; set; }
        public  string telefono { get; set; }
        public  string clave { get; set; }
        public  string correo { get; set; }
        public  Cls_Rol idrol { get; set; }

       

    }

   
}