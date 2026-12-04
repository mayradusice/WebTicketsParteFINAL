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
    public partial class AtenderTicket : System.Web.UI.Page
    {
        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarBandeja();
            }
        }

        private void CargarBandeja()
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"SELECT T.IdTicket, T.Titulo, P.TipoPrioridad, E.TipoEstado
                                 FROM Tickets T
                                 INNER JOIN Prioridades P ON T.IdPrioridad = P.IdPrioridad
                                 INNER JOIN EstadosTickets E ON T.IdEstadosTickets = E.IdEstadosTickets
                                 ORDER BY T.IdEstadosTickets ASC, T.FechaDeCreacion DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBandeja.DataSource = dt;
                gvBandeja.DataBind();
            }
        }

        protected void gvBandeja_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idTicket = Convert.ToInt32(gvBandeja.SelectedDataKey.Value);
            ViewState["TicketSeleccionado"] = idTicket;

            pnlDetalleChat.Visible = true;
            lblPlaceholder.Visible = false;

            CargarDetalleTicket(idTicket);
            CargarChat(idTicket);
        }

        private void CargarDetalleTicket(int idTicket)
        {
            using (SqlConnection con = new SqlConnection(cadena))

            {
                string query = @"SELECT T.IdTicket, T.Titulo, T.Descripcion, T.IdEstadosTickets, U.Nombre AS Cliente
                                 FROM Tickets T
                                 INNER JOIN Usuarios U ON T.Cliente = U.IdUsuario
                                 WHERE T.IdTicket = @IdTicket";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);
                con.Open();

                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    lblFolio.Text = r["IdTicket"].ToString();
                    lblTituloTicket.Text = r["Titulo"].ToString();
                    lblDescripcion.Text = r["Descripcion"].ToString();
                    lblCliente.Text = r["Cliente"].ToString();
                    ddlEstado.SelectedValue = r["IdEstadosTickets"].ToString();
                }
            }
        }

        private void CargarChat(int idTicket)
        {
            using (SqlConnection con = new SqlConnection(cadena))

            {
                string query = @"SELECT M.Mensaje, M.FechaEnvio, U.Nombre, U.IdRol, R.Nombre AS Rol
                                 FROM MensajesTickets M
                                 INNER JOIN Usuarios U ON M.IdUsuario = U.IdUsuario
                                 INNER JOIN Roles R ON U.IdRol = R.IdRol
                                 WHERE M.IdTicket = @IdTicket
                                 ORDER BY M.FechaEnvio ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptChat.DataSource = dt;
                rptChat.DataBind();
                lblSinMensajes.Visible = (dt.Rows.Count == 0);
            }
        }

        protected void btnTomarTicket_Click(object sender, EventArgs e)
        {
            if (ViewState["TicketSeleccionado"] == null) return;
            int idTicket = Convert.ToInt32(ViewState["TicketSeleccionado"]);

            using (SqlConnection con = new SqlConnection())

            {
                string query = "UPDATE Tickets SET TrabajadorAtendiendo = @IdAgente, IdEstadosTickets = 2 WHERE IdTicket = @IdTicket";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdAgente", Session["IdUsuario"].ToString());
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ddlEstado.SelectedValue = "2";
            CargarBandeja();
            Response.Write("<script>alert('Ticket asignado a tu usuario y puesto En Proceso.');</script>");
        }

        protected void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (ViewState["TicketSeleccionado"] == null) return;
            int idTicket = Convert.ToInt32(ViewState["TicketSeleccionado"]);

            using (SqlConnection con = new SqlConnection())

            {
                string query = "UPDATE Tickets SET IdEstadosTickets = @Estado WHERE IdTicket = @IdTicket";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            CargarBandeja();
            Response.Write("<script>alert('Estado del ticket actualizado.');</script>");
        }

        protected void btnEnviarMensaje_Click(object sender, EventArgs e)
        {
            if (ViewState["TicketSeleccionado"] == null || string.IsNullOrWhiteSpace(txtMensaje.Text)) return;
            int idTicket = Convert.ToInt32(ViewState["TicketSeleccionado"]);

            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = "INSERT INTO MensajesTickets (IdTicket, IdUsuario, Mensaje) VALUES (@IdTicket, @IdUsuario, @Mensaje)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);
                cmd.Parameters.AddWithValue("@IdUsuario", Session["IdUsuario"].ToString());
                cmd.Parameters.AddWithValue("@Mensaje", txtMensaje.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtMensaje.Text = "";
            CargarChat(idTicket);
        }








    }

}