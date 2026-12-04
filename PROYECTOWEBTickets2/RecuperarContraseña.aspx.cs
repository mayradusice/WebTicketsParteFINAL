using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class RecuperarContraseña : System.Web.UI.Page
    {
        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = "UPDATE Usuarios SET Clave = @NuevaClave WHERE Usuario = @Usuario";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NuevaClave", txtContraseña.Text.Trim());
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());

                con.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    
                    lblMensaje.Visible = true;
                    lblMensaje.Text = "✓ Se restableció tu nueva contraseña. Redirigiendo al login...";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;

                    
                    Response.AddHeader("REFRESH", "2;URL=Login.aspx");
                }
                else
                {
                    
                    lblMensaje.Visible = true;
                    lblMensaje.Text = "* No se encontró ningún usuario con ese nombre.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }






            }
        }
    }
}