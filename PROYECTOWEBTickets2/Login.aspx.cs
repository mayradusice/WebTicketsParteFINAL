using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
        public partial class Login : System.Web.UI.Page
        {
            protected void Page_Load(object sender, EventArgs e)
            {
                ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            }

            protected void btnIngresar_Click(object sender, EventArgs e)
            {
                
                if (ddlRoles.SelectedValue == "0")
                {
                    Response.Write("<script>alert('Por favor selecciona un rol de acceso.');</script>");
                    return;
                }

                 string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");

                using (SqlConnection con = new SqlConnection(cadena))
                {
                    string query = @"SELECT IdUsuario, Nombre, IdRol 
                                 FROM Usuarios 
                                 WHERE Usuario = @Usuario AND Clave = @Clave AND IdRol = @IdRol";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@Clave", txtContraseña.Text.Trim());
                    cmd.Parameters.AddWithValue("@IdRol", ddlRoles.SelectedValue);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
    
                        Session["IdUsuario"] = reader["IdUsuario"].ToString();
                        Session["Nombre"] = reader["Nombre"].ToString();
                        Session["IdRol"] = reader["IdRol"].ToString();
                    int idRol = Convert.ToInt32(reader["IdRol"]);

            
                        if (idRol == 1)
                            Response.Redirect("MenuPrincipal.aspx");
                        else if (idRol == 2)
                            Response.Redirect("MenuPrincipalAgente.aspx");
                        else if (idRol == 3)
                            Response.Redirect("MenuPrincipalCliente.aspx");
                    }
                    else
                    {
                        Response.Write("<script>alert('Usuario, contraseña o rol incorrectos.');</script>");
                    }
                }
            }

            protected void btnNuevaCuenta_Click(object sender, EventArgs e)
            {
                Response.Redirect("NuevaCuenta.aspx");
            }

            protected void btnAtras_Click(object sender, EventArgs e)
            {
                Response.Redirect("Inicio.aspx");
            }

            protected void btnRecuperar_Click1(object sender, EventArgs e)
            {
                Response.Redirect("RecuperarContraseña.aspx");
            }
        }
    }
