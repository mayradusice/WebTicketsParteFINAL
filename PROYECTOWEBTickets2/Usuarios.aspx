<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="PROYECTOWEBTickets2.Usuarios" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="dashboard"> 

  
    <aside class="sidebar">
        <div class="logo">
            <strong>▣ Soporte</strong>
        </div>
        <nav class="menu">
            <a href="MenuPrincipal.aspx">◉ Inicio</a>
            <a href="Tickets.aspx">Tickets</a>
            <a href="Usuarios.aspx" class="active">Usuarios</a>
            <asp:Button ID="btnVolver" runat="server" Text="← Volver" CssClass="btn-get-started" OnClientClick="history.back(); return false;" />
        </nav>
        <div class="user-sidebar">
            <div class="user-icon">AD</div>
            <div>
                <a href="Inicio.aspx" class="btn-volver">Página Principal</a>
                <small>Administrador</small>
            </div>
        </div>
    </aside>

    

    <main class="main-content ticket-page">
        <header class="topbar">
            <h1>Gestión de Usuarios</h1>
            <div class="topbar-right">
                <span class="breadcrumb">Soporte / <strong>Usuarios</strong></span>
                <div class="profile">
                    <span class="profile-badge">AD</span>
                    <span><asp:Label ID="lblUsuarioTop" runat="server" Text="Admin"></asp:Label></span>
                </div>
            </div>
        </header>

        <div class="ticket-grid">

            
            <div class="ticket-card">
                <h2>Datos del Usuario</h2>

                <div class="form-group">
                    <label>Nombre Completo</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="input-ticket" placeholder="Ej. Mayra Jeronimo"></asp:TextBox>
                </div>

                <div class="form-row-2">
                    <div class="form-group">
                        <label>Usuario de Acceso</label>
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input-ticket" placeholder="Ej. Mayra1234"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label>Contraseña</label>
                        <asp:TextBox ID="txtClave" runat="server" CssClass="input-ticket" placeholder="Mínimo 8 caracteres"></asp:TextBox>
                    </div>
                </div>

                <div class="form-group">
                    <label>Rol en el Sistema</label>
                    <asp:DropDownList ID="ddlRol" runat="server" CssClass="input-ticket">
                        <asp:ListItem Text="Administrador" Value="1" />
                        <asp:ListItem Text="Agente" Value="2" />
                        <asp:ListItem Text="Cliente" Value="3" />
                    </asp:DropDownList>
                </div>

                <div class="ticket-actions">
                    <div class="actions-top">
                        <asp:Button ID="btnGuardarUsuario" runat="server" Text="Guardar Usuario" CssClass="btn-ticket-primary" OnClick="btnGuardarUsuario_Click" />
                        <asp:Button ID="btnBuscarUsuario" runat="server" Text="🔍 Buscar Usuario" CssClass="btn-ticket-outline" CausesValidation="false" OnClick="btnBuscarUsuario_Click" />
                    </div>
                    <div class="actions-bottom" style="display: flex; gap: 10px;">
                  <asp:Button ID="btnActualizarUsuario" runat="server" Text="↻ Actualizar Usuario" CssClass="btn-ticket-dark" OnClick="btnActualizarUsuario_Click" />
                   <asp:Button ID="btnEliminarUsuario" runat="server" Text="🗑️ Eliminar Usuario" CssClass="btn-ticket-outline" 
                    style="color: #dc2626; border-color: #dc2626;"
                      OnClientClick="return confirm('¿Estás seguro de que deseas eliminar este usuario?');" 
                      OnClick="btnEliminarUsuario_Click" />
                    </div>
                   </div>
                </div>
            </div>

            <!-- Columna Derecha: Lista de Usuarios Registrados -->
            <div class="ticket-card history-card">
                <div class="history-header">
                    <h2>Usuarios Registrados</h2>
                    <span class="history-icon">👥</span>
                </div>

                <div class="history-table-wrap">
                    <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" 
                        CssClass="history-table" GridLines="None" Width="100%"
                        EmptyDataText="No hay usuarios registrados.">
                        <Columns>
                            <asp:BoundField DataField="IdUsuario" HeaderText="ID" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
                            <asp:BoundField DataField="Rol" HeaderText="Rol" />
                        </Columns>
                    </asp:GridView>
                </div>
    
                <div class="history-footer">
                    <asp:Label ID="lblTotalUsuarios" runat="server" Text="Mostrando 0 usuarios"></asp:Label>
                </div>
            </div>
    </main>
</div>
</asp:Content>
