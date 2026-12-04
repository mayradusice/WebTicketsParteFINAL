using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROYECTOWEBTickets2
{
    public partial class NuevaCuenta : System.Web.UI.Page
    {
        string cadena = ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Soporte_de_Tickets;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
           
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            
            string nombreCompleto = $"{txtNombre.Text.Trim()} {txtApellido.Text.Trim()}";

            
            string primerNombre = txtNombre.Text.Trim().Split(' ')[0];
            primerNombre = char.ToUpper(primerNombre[0]) + primerNombre.Substring(1).ToLower();
            string numerosAleatorios = new Random().Next(1000, 9999).ToString();
            string usuarioGenerado = primerNombre + numerosAleatorios; 

            int idRol = Convert.ToInt32(ddlRoles.SelectedValue);

            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    
                    string queryUsuario = @"INSERT INTO Usuarios (Nombre, Usuario, Clave, IdRol) 
                                            OUTPUT INSERTED.IdUsuario
                                            VALUES (@Nombre, @Usuario, @Clave, @IdRol)";

                    SqlCommand cmdUser = new SqlCommand(queryUsuario, con, transaccion);
                    cmdUser.Parameters.AddWithValue("@Nombre", nombreCompleto);
                    cmdUser.Parameters.AddWithValue("@Usuario", usuarioGenerado);
                    cmdUser.Parameters.AddWithValue("@Clave", txtContraseña.Text.Trim());
                    cmdUser.Parameters.AddWithValue("@IdRol", idRol);

                    int nuevoIdUsuario = (int)cmdUser.ExecuteScalar();

                    
                    if (idRol == 3)
                    {
                        string queryCliente = @"INSERT INTO Clientes (IdUsuario, Empresa, Telefono, Correo) 
                                                VALUES (@IdUsuario, @Empresa, @Telefono, @Correo)";

                        SqlCommand cmdCliente = new SqlCommand(queryCliente, con, transaccion);
                        cmdCliente.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                        cmdCliente.Parameters.AddWithValue("@Empresa", string.IsNullOrWhiteSpace(txtCiudad.Text) ? "Particular" : txtCiudad.Text.Trim());
                        cmdCliente.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                        cmdCliente.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                        cmdCliente.ExecuteNonQuery();
                    }

                    transaccion.Commit();

                    
                    string mensaje = $"¡Cuenta creada con éxito!\\nTu usuario de acceso es: {usuarioGenerado}\\nÚsalo junto con tu contraseña para iniciar sesión.";
                    string script = $"alert('{mensaje}'); window.location='Login.aspx';";
                    ClientScript.RegisterStartupScript(this.GetType(), "RegistroExitoso", script, true);
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    Response.Write("<script>alert('Error al crear la cuenta: " + ex.Message.Replace("'", "") + "');</script>");
                }
            }
        }



        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}