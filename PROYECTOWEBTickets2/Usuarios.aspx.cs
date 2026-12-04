using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class Usuarios : System.Web.UI.Page
    {
        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null || Session["IdRol"]?.ToString() != "1")
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblUsuarioTop.Text = Session["Nombre"]?.ToString();
                CargarUsuarios();
            }
        }

        protected void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (ViewState["IdUsuarioActual"] == null)
            {
                Response.Write("<script>alert('Primero busca el usuario que deseas eliminar.');</script>");
                return;
            }

            // Evita que el administrador se borre a sí mismo
            if (ViewState["IdUsuarioActual"].ToString() == Session["IdUsuario"].ToString())
            {
                Response.Write("<script>alert('No puedes eliminar tu propia cuenta mientras tienes la sesión iniciada.');</script>");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))

                {
                    string query = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IdUsuario", ViewState["IdUsuarioActual"].ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ViewState["IdUsuarioActual"] = null;
                LimpiarCampos();
                CargarUsuarios();
                Response.Write("<script>alert('Usuario eliminado correctamente.');</script>");
            }
            catch (SqlException ex)
            {
                // Error 547 ocurre si el usuario ya creó o atendió tickets (integridad referencial)
                if (ex.Number == 547)
                    Response.Write("<script>alert('No se puede eliminar este usuario porque tiene tickets asociados en el historial.');</script>");
                else
                    Response.Write("<script>alert('Error al eliminar: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }
        
        protected void btnGuardarUsuario_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                Response.Write("<script>alert('Por favor completa Nombre, Usuario y Contraseña.');</script>");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    string query = @"INSERT INTO Usuarios (Nombre, Usuario, Clave, IdRol) 
                                     VALUES (@Nombre, @Usuario, @Clave, @IdRol)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());
                    cmd.Parameters.AddWithValue("@IdRol", ddlRol.SelectedValue);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LimpiarCampos();
                CargarUsuarios();
                Response.Write("<script>alert('Usuario registrado correctamente.');</script>");
            }
            catch (SqlException ex)
            {
                // Error 2627 o 2601 ocurre si el nombre de Usuario ya existe (restricción UNIQUE)
                if (ex.Number == 2627 || ex.Number == 2601)
                    Response.Write("<script>alert('Ese nombre de usuario ya existe. Elige otro.');</script>");
                else
                    Response.Write("<script>alert('Error al guardar: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

      
        protected void btnBuscarUsuario_Click(object sender, EventArgs e)
        {
            string criterio = !string.IsNullOrWhiteSpace(txtUsuario.Text) ? txtUsuario.Text.Trim() : txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterio))
            {
                Response.Write("<script>alert('Escribe el Nombre o Usuario de acceso para buscar.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"SELECT TOP 1 IdUsuario, Nombre, Usuario, Clave, IdRol 
                                 FROM Usuarios 
                                 WHERE Usuario LIKE @Criterio OR Nombre LIKE @Criterio";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Criterio", "%" + criterio + "%");

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    ViewState["IdUsuarioActual"] = reader["IdUsuario"].ToString();

                    txtNombre.Text = reader["Nombre"].ToString();
                    txtUsuario.Text = reader["Usuario"].ToString();
                    txtClave.Text = reader["Clave"].ToString();
                    ddlRol.SelectedValue = reader["IdRol"].ToString();
                }
                else
                {
                    Response.Write("<script>alert('No se encontró ningún usuario con esos datos.');</script>");
                }
            }
        }

       
        protected void btnActualizarUsuario_Click(object sender, EventArgs e)
        {
            if (ViewState["IdUsuarioActual"] == null)
            {
                Response.Write("<script>alert('Primero busca un usuario usando el botón Buscar Usuario.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"UPDATE Usuarios 
                                 SET Nombre = @Nombre, 
                                     Usuario = @Usuario, 
                                     Clave = @Clave, 
                                     IdRol = @IdRol
                                 WHERE IdUsuario = @IdUsuario";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());
                cmd.Parameters.AddWithValue("@IdRol", ddlRol.SelectedValue);
                cmd.Parameters.AddWithValue("@IdUsuario", ViewState["IdUsuarioActual"].ToString());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            ViewState["IdUsuarioActual"] = null;
            LimpiarCampos();
            CargarUsuarios();
            Response.Write("<script>alert('Usuario actualizado correctamente.');</script>");
        }

        
        private void CargarUsuarios()
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"SELECT 
                                    U.IdUsuario,
                                    U.Nombre,
                                    U.Usuario,
                                    R.Nombre AS Rol
                                 FROM Usuarios U
                                 INNER JOIN Roles R ON U.IdRol = R.IdRol
                                 ORDER BY U.IdUsuario ASC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsuarios.DataSource = dt;
                gvUsuarios.DataBind();

                lblTotalUsuarios.Text = $"Mostrando {dt.Rows.Count} usuario(s)";
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtUsuario.Text = "";
            txtClave.Text = "";
            ddlRol.SelectedIndex = 0;
        }
    }
}



    
