<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Tickets.aspx.cs" Inherits="PROYECTOWEBTickets2.Tickets" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

   <div class="dashboard"> 
    <!-- ----------------------------------- -->
    <aside class="sidebar">
        <div class="logo">
            <strong>▣ Tickets</strong>
        </div>
        <nav class="menu">
            <a href="login.aspx">◉ Inicio</a>
            <a href="Tickets.aspx" class="active">Tickets</a>
            <a href="CrearTicket.aspx">+ Nuevo Ticket</a>
            <asp:Button ID="btnVolver" runat="server" Text="← Volver" CssClass="btn-get-started" OnClientClick="history.back(); return false;" />
        </nav>
        <div class="user-sidebar">
            <div class="user-icon">A</div>
            <div>
                <a href="Inicio.aspx" class="btn-volver">Página Principal</a>
                <small><asp:Label ID="lblRolSidebar" runat="server" Text="Usuario del sistema"></asp:Label></small>
            </div>
        </div>
    </aside>
</div>

    <!--------------------------------------------->
    <main class="main-content ticket-page">
        <header class="topbar">
            <h1>Listado General de Tickets</h1>
            <div class="topbar-right">
                <span class="breadcrumb">Soporte / <strong>Tickets</strong></span>
                <div class="profile">
                    <span class="profile-badge">US</span>
                    <span><asp:Label ID="lblUsuarioTop" runat="server" Text="Usuario"></asp:Label></span>
                </div>
            </div>
        </header>

       <div class="ticket-card">
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 15px;">
        <h2>Tickets Registrados</h2>
        <a href="CrearTicket.aspx" class="btn-ticket-primary" style="text-decoration: none;">+ Crear Nuevo Ticket</a>
    </div>

    
    <div class="form-row-2" style="margin-bottom: 20px; align-items: end;">
        <div class="form-group" style="margin-bottom: 0;">
            <label>Buscar por Título o Folio</label>
            <div style="display: flex; gap: 8px;">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="input-ticket" placeholder="Ej. Error 500 o 1..."></asp:TextBox>
                <asp:Button ID="btnFiltrar" runat="server" Text="🔍 Buscar" CssClass="btn-ticket-outline" OnClick="btnFiltrar_Click" />
            </div>
        </div>

        <div class="form-group" style="margin-bottom: 0;">
            <label>Filtrar por Estado</label>
            <asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="input-ticket" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltroEstado_SelectedIndexChanged">
                <asp:ListItem Text="Todos los estados" Value="0" />
                <asp:ListItem Text="Abierto" Value="1" />
                <asp:ListItem Text="En Proceso" Value="2" />
                <asp:ListItem Text="Resuelto" Value="3" />
            </asp:DropDownList>
        </div>
    </div>

    <!-- Tabla para los Tickets -->
    <div class="history-table-wrap">
        <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False" 
            CssClass="history-table" GridLines="None" Width="100%"
            EmptyDataText="No se encontraron tickets con esos filtros.">
            <Columns>
                <asp:BoundField DataField="IdTicket" HeaderText="Folio #" />
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:BoundField DataField="Prioridad" HeaderText="Prioridad" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="Cliente" HeaderText="Creado por" />
                <asp:BoundField DataField="Agente" HeaderText="Atendido por" />
                <asp:BoundField DataField="FechaDeCreacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            </Columns>
        </asp:GridView>
     </div>
   </div>
  </main>
</asp:Content>
