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
    public partial class Tickets : System.Web.UI.Page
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
                lblUsuarioTop.Text = Session["Nombre"]?.ToString();
                CargarTickets();
            }
        }

       
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarTickets();
        }

      
        protected void ddlFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTickets();
        }

        private void CargarTickets()
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                
                string query = @"SELECT 
                                    T.IdTicket,
                                    T.Titulo,
                                    P.TipoPrioridad AS Prioridad,
                                    E.TipoEstado AS Estado,
                                    U_Cliente.Nombre AS Cliente,
                                    ISNULL(U_Agente.Nombre, 'Sin asignar') AS Agente,
                                    T.FechaDeCreacion
                                 FROM Tickets T
                                 INNER JOIN Prioridades P ON T.IdPrioridad = P.IdPrioridad
                                 INNER JOIN EstadosTickets E ON T.IdEstadosTickets = E.IdEstadosTickets
                                 INNER JOIN Usuarios U_Cliente ON T.Cliente = U_Cliente.IdUsuario
                                 LEFT JOIN Usuarios U_Agente ON T.TrabajadorAtendiendo = U_Agente.IdUsuario
                                 WHERE 1 = 1 ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

              
                if (ddlFiltroEstado.SelectedValue != "0")
                {
                    query += " AND T.IdEstadosTickets = @IdEstado ";
                    cmd.Parameters.AddWithValue("@IdEstado", ddlFiltroEstado.SelectedValue);
                }

                
                if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    query += " AND (T.Titulo LIKE @Busqueda OR CAST(T.IdTicket AS VARCHAR) = @FolioExacto) ";
                    cmd.Parameters.AddWithValue("@Busqueda", "%" + txtBuscar.Text.Trim() + "%");
                    cmd.Parameters.AddWithValue("@FolioExacto", txtBuscar.Text.Trim());
                }

                query += " ORDER BY T.FechaDeCreacion DESC";
                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
        }
    }

}

