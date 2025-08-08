using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using WebApplication4.CapaDatos;
using WebApplication4.CapaConexion;

namespace WebApplication4.CapaLogica
{
    public class usuario_logica
    {

       static List<Cls_usuario> usuarios = new List<Cls_usuario>();

        public static List<Cls_usuario> ObtenerUsuarios()
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {

                using (Conn = Conexion.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("consulta_usuario ", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    
                    retorno = cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cls_usuario usuario = new Cls_usuario();
                            usuario.id = reader.GetInt32(0);
                            usuario.nombre = reader.GetString(1);
                            usuario.correo = reader.GetString(2);
                            usuario.clave = reader.GetString(3);
                            usuario.telefono = reader.GetString(4);
                            usuario.idrol.id = reader.GetInt32(5);
                            usuarios.Add(usuario);
                        }

                    }
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                return usuarios;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return usuarios;
        }


        public static List<Cls_usuario> ObtenerUsuariosFiltro()
        {
            int retorno = 0;
            Cls_usuario usuario = new Cls_usuario();
            SqlConnection Conn = new SqlConnection();
            try
            {

                using (Conn = Conexion.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("consulta_usuario_filtro", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.Add(new SqlParameter("@id", usuario.id));
                    
                    retorno = cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuario.id = reader.GetInt32(0);
                            usuario.nombre = reader.GetString(1);
                            usuario.correo = reader.GetString(2);
                            usuario.clave = reader.GetString(3);
                            usuario.telefono = reader.GetString(4);
                            usuario.idrol.id = reader.GetInt32(5);
                            usuarios.Add(usuario);
                        }

                    }
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                return usuarios;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return usuarios;
        }
        public static Cls_usuario ValidarUsuario(string CORREO, string CLAVE)
        {
            Cls_usuario usuario = new Cls_usuario
            {
                correo= CORREO,
                clave = CLAVE
            };
            usuario.idrol = new Cls_Rol();

            SqlConnection Conn = new SqlConnection();
            try
            {
               
                using (Conn = Conexion.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("validar_usuario", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.Add(new SqlParameter("@Correo", usuario.correo));
                    cmd.Parameters.Add(new SqlParameter("@Clave", usuario.clave));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario.nombre = Convert.ToString(reader["nombre"]);
                            usuario.id = Convert.ToInt32(reader["UsuarioID"]);
                            usuario.idrol.id = Convert.ToInt32(reader["idrol"]);
                            
                        }
                        else
                        {
                            usuario = null; // Usuario no encontrado
                        }
                    }
                }
            }
            catch (SqlException)
            {
                usuario = null;
            }
            finally
            {
                Conn.Close();
            }

            return usuario;
        }

        public static void Agregar() { }
        public static void Borrar() { }
        public static void Modificar() { }
        public static void Consultar() { }
    }
}