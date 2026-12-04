using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace PROYECTOWEBTickets2
{
    public partial class MenuPrincipalCliente : System.Web.UI.Page
    {
        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null || Session["IdRol"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarIndicadoresYTabla();
            }
        }

        private void CargarIndicadoresYTabla()
        {
            string idUsuario = Session["IdUsuario"].ToString();
            string idRol = Session["IdRol"].ToString();

           
            string filtroRol = "";
            if (idRol == "2") // Agente: ve los suyos y los que aún nadie atiende
            {
                filtroRol = " AND (T.TrabajadorAtendiendo = @IdUsuario OR T.TrabajadorAtendiendo IS NULL) ";
            }
            else if (idRol == "3") // Cliente: ve solo los tickets que él creó
            {
                filtroRol = " AND T.Cliente = @IdUsuario ";
            }
            // Si idRol == "1" (Administrador), filtroRol queda vacío para mostrar todos

            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();

               
                string queryStats = $@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN T.IdEstadosTickets = 1 THEN 1 ELSE 0 END), 0) AS Abiertos,
                        ISNULL(SUM(CASE WHEN T.IdEstadosTickets = 2 THEN 1 ELSE 0 END), 0) AS Pendientes,
                        ISNULL(SUM(CASE WHEN T.IdEstadosTickets = 3 THEN 1 ELSE 0 END), 0) AS Resueltos,
                        ISNULL(SUM(CASE WHEN T.IdEstadosTickets IN (1, 2) THEN 1 ELSE 0 END), 0) AS TotalActivos
                    FROM Tickets T
                    WHERE 1 = 1 {filtroRol}";

                SqlCommand cmdStats = new SqlCommand(queryStats, con);
                cmdStats.Parameters.AddWithValue("@IdUsuario", idUsuario);

                using (SqlDataReader reader = cmdStats.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblAbiertos.Text = reader["Abiertos"].ToString();
                        lblPendientes.Text = reader["Pendientes"].ToString();
                        lblResueltos.Text = reader["Resueltos"].ToString();
                        lblTotalActivos.Text = reader["TotalActivos"].ToString();
                    }
                }

                
                string queryTabla = $@"
                    SELECT 
                        T.IdTicket,
                        T.Titulo,
                        U_Cliente.Nombre AS Cliente,
                        ISNULL(U_Agente.Nombre, 'Sin asignar') AS Agente,
                        E.TipoEstado AS Estado,
                        P.TipoPrioridad AS Prioridad,
                        T.FechaDeCreacion
                    FROM Tickets T
                    INNER JOIN Prioridades P ON T.IdPrioridad = P.IdPrioridad
                    INNER JOIN EstadosTickets E ON T.IdEstadosTickets = E.IdEstadosTickets
                    INNER JOIN Usuarios U_Cliente ON T.Cliente = U_Cliente.IdUsuario
                    LEFT JOIN Usuarios U_Agente ON T.TrabajadorAtendiendo = U_Agente.IdUsuario
                    WHERE 1 = 1 {filtroRol}
                    ORDER BY T.FechaDeCreacion DESC";

                SqlCommand cmdTabla = new SqlCommand(queryTabla, con);
                cmdTabla.Parameters.AddWithValue("@IdUsuario", idUsuario);

                SqlDataAdapter da = new SqlDataAdapter(cmdTabla);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblConteoTabla.Text = dt.Rows.Count.ToString();

                if (dt.Rows.Count > 0)
                {
                    rptTicketsMenu.DataSource = dt;
                    rptTicketsMenu.DataBind();
                    trVacio.Visible = false;
                }
                else
                {
                    rptTicketsMenu.DataSource = null;
                    rptTicketsMenu.DataBind();
                    trVacio.Visible = true;
                }
            }
        }
    }

}    
