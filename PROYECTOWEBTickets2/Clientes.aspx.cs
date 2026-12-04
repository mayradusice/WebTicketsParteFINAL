using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class Clientes : System.Web.UI.Page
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
                CargarClientes();
            }
        }

       
        protected void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                Response.Write("<script>alert('Nombre, Usuario y Contraseña son obligatorios.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                   
                    string queryUsuario = @"INSERT INTO Usuarios (Nombre, Usuario, Clave, IdRol) 
                                            OUTPUT INSERTED.IdUsuario
                                            VALUES (@Nombre, @Usuario, @Clave, 3)";

                    SqlCommand cmdUser = new SqlCommand(queryUsuario, con, transaccion);
                    cmdUser.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());

                    int nuevoIdUsuario = (int)cmdUser.ExecuteScalar();

                    string queryCliente = @"INSERT INTO Clientes (IdUsuario, Empresa, Telefono, Correo) 
                                            VALUES (@IdUsuario, @Empresa, @Telefono, @Correo)";

                    SqlCommand cmdCliente = new SqlCommand(queryCliente, con, transaccion);
                    cmdCliente.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                    cmdCliente.Parameters.AddWithValue("@Empresa", txtEmpresa.Text.Trim());
                    cmdCliente.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                    cmdCliente.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                    cmdCliente.ExecuteNonQuery();

                    transaccion.Commit();

                    LimpiarCampos();
                    CargarClientes();
                    Response.Write("<script>alert('Cliente registrado correctamente.');</script>");
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    Response.Write("<script>alert('Error al registrar cliente: " + ex.Message.Replace("'", "") + "');</script>");
                }
            }
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            
            string criterio = "";
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                criterio = txtNombre.Text.Trim();
            else if (!string.IsNullOrWhiteSpace(txtEmpresa.Text))
                criterio = txtEmpresa.Text.Trim();
            else if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
                criterio = txtUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterio))
            {
                Response.Write("<script>alert('Escribe un Nombre, Empresa o Usuario para buscar.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cadena))

            {
                string query = @"SELECT TOP 1 
                                ISNULL(C.IdCliente, 0) AS IdCliente, 
                                U.IdUsuario, 
                                U.Nombre, 
                                U.Usuario, 
                                U.Clave, 
                                ISNULL(C.Empresa, '') AS Empresa, 
                                ISNULL(C.Telefono, '') AS Telefono, 
                                ISNULL(C.Correo, '') AS Correo
                         FROM Usuarios U
                         LEFT JOIN Clientes C ON U.IdUsuario = C.IdUsuario
                         WHERE U.IdRol = 3 
                           AND (U.Nombre LIKE @Criterio OR C.Empresa LIKE @Criterio OR U.Usuario LIKE @Criterio)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Criterio", "%" + criterio + "%");

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    ViewState["IdClienteActual"] = reader["IdCliente"].ToString();
                    ViewState["IdUsuarioActual"] = reader["IdUsuario"].ToString();

                    txtNombre.Text = reader["Nombre"].ToString();
                    txtUsuario.Text = reader["Usuario"].ToString();
                    txtClave.Text = reader["Clave"].ToString();
                    txtEmpresa.Text = reader["Empresa"].ToString();
                    txtTelefono.Text = reader["Telefono"].ToString();
                    txtCorreo.Text = reader["Correo"].ToString();
                }
                else
                {
                    Response.Write("<script>alert('No se encontró ningún cliente con ese dato.');</script>");
                }
            }
        }

        protected void btnActualizarCliente_Click(object sender, EventArgs e)
        {
            if (ViewState["IdClienteActual"] == null || ViewState["IdUsuarioActual"] == null)
            {
                Response.Write("<script>alert('Primero busca un cliente para poder actualizarlo.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cadena))

            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryUser = @"UPDATE Usuarios 
                                         SET Nombre = @Nombre, Usuario = @Usuario, Clave = @Clave 
                                         WHERE IdUsuario = @IdUsuario";

                    SqlCommand cmdUser = new SqlCommand(queryUser, con, transaccion);
                    cmdUser.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@IdUsuario", ViewState["IdUsuarioActual"].ToString());
                    cmdUser.ExecuteNonQuery();

                    string queryCliente = @"UPDATE Clientes 
                                            SET Empresa = @Empresa, Telefono = @Telefono, Correo = @Correo 
                                            WHERE IdCliente = @IdCliente";

                    SqlCommand cmdCliente = new SqlCommand(queryCliente, con, transaccion);
                    cmdCliente.Parameters.AddWithValue("@Empresa", txtEmpresa.Text.Trim());
                    cmdCliente.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                    cmdCliente.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                    cmdCliente.Parameters.AddWithValue("@IdCliente", ViewState["IdClienteActual"].ToString());
                    cmdCliente.ExecuteNonQuery();

                    transaccion.Commit();

                    ViewState["IdClienteActual"] = null;
                    ViewState["IdUsuarioActual"] = null;
                    LimpiarCampos();
                    CargarClientes();
                    Response.Write("<script>alert('Cliente actualizado correctamente.');</script>");
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    Response.Write("<script>alert('Error al actualizar: " + ex.Message.Replace("'", "") + "');</script>");
                }
            }
        }

        
        private void CargarClientes()
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"SELECT 
                                    C.IdCliente,
                                    U.Nombre,
                                    C.Empresa,
                                    C.Telefono,
                                    C.Correo
                                 FROM Clientes C
                                 INNER JOIN Usuarios U ON C.IdUsuario = U.IdUsuario
                                 ORDER BY C.IdCliente DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvClientes.DataSource = dt;
                gvClientes.DataBind();

                lblTotalClientes.Text = $"Mostrando {dt.Rows.Count} cliente(s)";
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtEmpresa.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtUsuario.Text = "";
            txtClave.Text = "";
        }
    }
}
