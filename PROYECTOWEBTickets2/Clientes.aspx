<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="PROYECTOWEBTickets2.Clientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="dashboard"> 
    <aside class="sidebar">
        <div class="logo">
            <strong>▣ SISTICKET</strong>
        </div>
        <nav class="menu">
            <a href="MenuPrincipal.aspx">◉ Administrador</a>
            <a href="CrearTicket.aspx">⊕ Crear Ticket</a>
            <a href="Clientes.aspx" class="active">♟ Clientes</a>
            <a href="Usuarios.aspx">▣ Usuarios</a>
            <a href="Tickets.aspx">◆ Tickets</a>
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
            <h1>Gestión de Clientes</h1>
            <div class="topbar-right">
                <span class="breadcrumb">Administración / <strong>Clientes</strong></span>
            </div>
        </header>

        <div class="ticket-grid">
            
            <div class="ticket-card">
                <h2>Datos del Cliente</h2>

                <div class="form-row-2">
                    <div class="form-group">
                        <label>Nombre Completo</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="input-ticket" placeholder="Ej. Oswaldo Basurto"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label>Empresa</label>
                        <asp:TextBox ID="txtEmpresa" runat="server" CssClass="input-ticket" placeholder="Ej. Empresa S.A."></asp:TextBox>
                    </div>
                </div>

                <div class="form-row-2">
                    <div class="form-group">
                        <label>Teléfono</label>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="input-ticket" placeholder="Ej. 664-123-4567"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label>Correo Electrónico</label>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="input-ticket" placeholder="cliente@empresa.com"></asp:TextBox>
                    </div>
                </div>

                <div class="form-row-2">
                    <div class="form-group">
                        <label>Usuario de Acceso</label>
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input-ticket" placeholder="Ej. Cliente1234"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label>Contraseña</label>
                        <asp:TextBox ID="txtClave" runat="server" CssClass="input-ticket" placeholder="Mínimo 8 caracteres"></asp:TextBox>
                    </div>
                </div>

                <div class="ticket-actions">
                    <div class="actions-top">
                        <asp:Button ID="btnGuardarCliente" 
                            runat="server"
                            Text="Guardar Cliente" 
                            CssClass="btn-ticket-primary" OnClick="btnGuardarCliente_Click" />
                        <asp:Button ID="btnBuscarCliente" 
                            runat="server"
                            Text="🔍 Buscar Cliente"
                            CssClass="btn-ticket-outline"
                            CausesValidation="false" OnClick="btnBuscarCliente_Click" />
                    </div>
                    <div class="actions-bottom">
                        <asp:Button ID="btnActualizarCliente"
                            runat="server"
                            Text="↻ Actualizar Cliente" 
                            CssClass="btn-ticket-dark" OnClick="btnActualizarCliente_Click" />
                    </div>
                </div>
            </div>

            
            <div class="ticket-card history-card">
                <div class="history-header">
                    <h2>Clientes Registrados</h2>
                    <span class="history-icon">♟</span>
                </div>

                <div class="history-table-wrap">
                    <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="False" 
                        CssClass="history-table" GridLines="None" Width="100%"
                        EmptyDataText="No hay clientes registrados.">
                        <Columns>
                            <asp:BoundField DataField="IdCliente" HeaderText="ID" />
                            <asp:BoundField DataField="Nombre" HeaderText="Contacto" />
                            <asp:BoundField DataField="Empresa" HeaderText="Empresa" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:BoundField DataField="Correo" HeaderText="Correo" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="history-footer">
                    <asp:Label ID="lblTotalClientes" runat="server" Text="Mostrando 0 clientes"></asp:Label>
                </div>
            </div>
        </div>
    </main>
</div>
</asp:Content>
