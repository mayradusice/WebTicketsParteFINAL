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
    public partial class SeguimientoCliente : System.Web.UI.Page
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
                CargarMisTickets();
            }
        }

        private void CargarMisTickets()
        {
            using (SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True"))
            {
                string query = @"SELECT T.IdTicket, T.Titulo, E.TipoEstado
                                 FROM Tickets T
                                 INNER JOIN EstadosTickets E ON T.IdEstadosTickets = E.IdEstadosTickets
                                 WHERE T.Cliente = @IdCliente
                                 ORDER BY T.FechaDeCreacion DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdCliente", Session["IdUsuario"].ToString());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTicketsCliente.DataSource = dt;
                gvTicketsCliente.DataBind();
            }
        }

        protected void gvTicketsCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idTicket = Convert.ToInt32(gvTicketsCliente.SelectedDataKey.Value);
            ViewState["TicketActual"] = idTicket;

            pnlChat.Visible = true;
            lblInstruccion.Visible = false;

            CargarDetalle(idTicket);
            CargarChat(idTicket);
        }

        private void CargarDetalle(int idTicket)
        {
            using (SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True"))
            {
                string query = @"SELECT T.IdTicket, T.Titulo, T.Descripcion,
                                        ISNULL(U_Age.Nombre, 'Pendiente de asignar') AS Agente
                                 FROM Tickets T
                                 LEFT JOIN Usuarios U_Age ON T.TrabajadorAtendiendo = U_Age.IdUsuario
                                 WHERE T.IdTicket = @IdTicket";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdTicket", idTicket);
                con.Open();

                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    lblFolio.Text = r["IdTicket"].ToString();
                    lblTitulo.Text = r["Titulo"].ToString();
                    lblDescripcion.Text = r["Descripcion"].ToString();
                    lblAgente.Text = r["Agente"].ToString();
                }
            }
        }
            private void CargarChat(int idTicket)
        {
            using (SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True"))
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
                lblVacio.Visible = (dt.Rows.Count == 0);
            }

        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (ViewState["TicketActual"] == null || string.IsNullOrWhiteSpace(txtMensaje.Text)) return;
            int idTicket = Convert.ToInt32(ViewState["TicketActual"]);

            using (SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True"))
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