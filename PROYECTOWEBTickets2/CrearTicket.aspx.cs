using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class CrearTicket : System.Web.UI.Page
    {


        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
            {
                if (Session["IdUsuario"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }

                if (!IsPostBack)
                {
                    
                    txtUsuarioCreador.Text = Session["Nombre"].ToString();
                    txtFechaCreacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
                }
            }

           
            protected void btnGuardarTicket_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    Response.Write("<script>alert('Por favor llena el título y la descripción.');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(cadena))
                {
                    string query = @"INSERT INTO Tickets (Titulo, Descripcion, IdPrioridad, IdEstadosTickets, Cliente, FechaDeCreacion) 
                                 VALUES (@Titulo, @Descripcion, @IdPrioridad, @IdEstado, @Cliente, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                    cmd.Parameters.AddWithValue("@IdPrioridad", ddlPrioridad.SelectedValue);
                    cmd.Parameters.AddWithValue("@IdEstado", ddlEstado.SelectedValue);
                    cmd.Parameters.AddWithValue("@Cliente", Session["IdUsuario"].ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LimpiarCampos();
                Response.Write("<script>alert('Ticket guardado correctamente.');</script>");
            }

            
            protected void btnBuscarTicket_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    Response.Write("<script>alert('Escribe el título del ticket que deseas buscar.');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(cadena))
                {
                    string query = @"SELECT TOP 1 T.IdTicket, T.Titulo, T.Descripcion, T.IdPrioridad, 
                                        T.IdEstadosTickets, T.FechaDeCreacion, U.Nombre AS Creador
                                 FROM Tickets T
                                 INNER JOIN Usuarios U ON T.Cliente = U.IdUsuario
                                 WHERE T.Titulo LIKE @Titulo
                                 ORDER BY T.IdTicket DESC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Titulo", "%" + txtTitulo.Text.Trim() + "%");

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                      
                        ViewState["IdTicketActual"] = reader["IdTicket"].ToString();

                        txtTitulo.Text = reader["Titulo"].ToString();
                        txtDescripcion.Text = reader["Descripcion"].ToString();
                        ddlPrioridad.SelectedValue = reader["IdPrioridad"].ToString();
                        ddlEstado.SelectedValue = reader["IdEstadosTickets"].ToString();
                        txtUsuarioCreador.Text = reader["Creador"].ToString();
                        txtFechaCreacion.Text = Convert.ToDateTime(reader["FechaDeCreacion"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        Response.Write("<script>alert('No se encontró ningún ticket con ese título.');</script>");
                    }
                }
            }

            protected void btnActualizarTicket_Click(object sender, EventArgs e)
            {
                if (ViewState["IdTicketActual"] == null)
                {
                    Response.Write("<script>alert('Primero busca un ticket para poder actualizarlo.');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(cadena))
                {
                    string query = @"UPDATE Tickets 
                                 SET Titulo = @Titulo, 
                                     Descripcion = @Descripcion, 
                                     IdPrioridad = @IdPrioridad, 
                                     IdEstadosTickets = @IdEstado
                                 WHERE IdTicket = @IdTicket";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                    cmd.Parameters.AddWithValue("@IdPrioridad", ddlPrioridad.SelectedValue);
                    cmd.Parameters.AddWithValue("@IdEstado", ddlEstado.SelectedValue);
                    cmd.Parameters.AddWithValue("@IdTicket", ViewState["IdTicketActual"].ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ViewState["IdTicketActual"] = null;
                LimpiarCampos();
                Response.Write("<script>alert('Ticket actualizado correctamente.');</script>");
            }

            private void LimpiarCampos()
            {
                txtTitulo.Text = "";
                txtDescripcion.Text = "";
                ddlPrioridad.SelectedIndex = 0;
                ddlEstado.SelectedIndex = 0;
                txtUsuarioCreador.Text = Session["Nombre"]?.ToString();
                txtFechaCreacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        
    }
}
