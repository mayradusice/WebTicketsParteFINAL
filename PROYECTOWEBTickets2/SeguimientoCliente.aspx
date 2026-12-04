<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SeguimientoCliente.aspx.cs" Inherits="PROYECTOWEBTickets2.SeguimientoCliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <link href="CSS.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="dashboard">
        <aside class="sidebar">
            <div class="logo">
                <h2>▣ SISTICKET</h2>
                <span>SISTEMA DE GESTIÓN INTEGRAL</span>
            </div>
            <nav class="menu">
                <a href="MenuPrincipalCliente.aspx">◉ Menú Principal</a>
                <a href="CrearTicket.aspx">⊕ Crear Ticket</a>
                <a href="SeguimientoCliente.aspx" class="active">◆ Seguimiento y Chat</a>
            </nav>
            <div class="user-sidebar">
                <div class="user-icon">CL</div>
                <div>
                    <strong>Cliente</strong>
                    <a href="Login.aspx" class="btn-volver">Cerrar sesión</a>
                </div>
            </div>
        </aside>

        <main class="main-content ticket-page">
            <header class="topbar">
                <h1>Seguimiento y Respuestas</h1>
                <div class="topbar-right">
                    <span class="breadcrumb">Cliente / <strong>Chat de Soporte</strong></span>
                </div>
            </header>

            <div class="ticket-grid" style="display: grid; grid-template-columns: 1fr 1.5fr; gap: 20px;">
                
                <!-- Lista de tickets del cliente -->
                <div class="ticket-card">
                    <h2>Mis Tickets</h2>
                    <asp:GridView ID="gvTicketsCliente" runat="server" AutoGenerateColumns="False" DataKeyNames="IdTicket"
                        CssClass="history-table" OnSelectedIndexChanged="gvTicketsCliente_SelectedIndexChanged" 
                        EmptyDataText="No tienes tickets creados." Width="100%">
                        <Columns>
                            <asp:BoundField DataField="IdTicket" HeaderText="Folio" />
                            <asp:BoundField DataField="Titulo" HeaderText="Asunto" />
                            <asp:BoundField DataField="TipoEstado" HeaderText="Estado" />
                            <asp:CommandField ShowSelectButton="True" SelectText="Chat→" ControlStyle-CssClass="btn-ticket-primary" />
                        </Columns>
                    </asp:GridView>
                </div>

                <!-- Conversación con el Agente -->
                <div class="ticket-card">
                    <asp:Panel ID="pnlChat" runat="server" Visible="false">
                        <div style="border-bottom: 1px solid #e2e8f0; padding-bottom: 10px;">
                            <h2 style="margin:0;"><asp:Label ID="lblTitulo" runat="server"></asp:Label></h2>
                            <small>Folio #<asp:Label ID="lblFolio" runat="server"></asp:Label> | Agente: <strong><asp:Label ID="lblAgente" runat="server"></asp:Label></strong></small>
                        </div>

                        <div style="background: #f8fafc; padding: 12px; border-radius: 8px; margin: 12px 0; border-left: 4px solid #0284c7;">
                            <strong>Tu reporte:</strong><br />
                            <asp:Label ID="lblDescripcion" runat="server"></asp:Label>
                        </div>

                        <h3>Historial de Mensajes</h3>
                        <div style="height: 260px; overflow-y: auto; background: #ffffff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 15px; margin-bottom: 12px;">
                            <asp:Repeater ID="rptChat" runat="server">
                                <ItemTemplate>
                                    <div class='<%# Eval("IdRol").ToString() == "2" ? "msg-agente" : "msg-cliente" %>' style="margin-bottom: 12px; padding: 10px; border-radius: 8px; border: 1px solid #e2e8f0;">
                                        <div style="display: flex; justify-content: space-between; font-size: 12px; color: #475569; margin-bottom: 4px;">
                                            <strong><%# Eval("Nombre") %> (<%# Eval("Rol") %>)</strong>
                                            <span><%# Eval("FechaEnvio", "{0:dd/MM/yyyy HH:mm}") %></span>
                                        </div>
                                        <div style="font-size: 14px; color: #1e293b;">
                                            <%# Eval("Mensaje") %>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Label ID="lblVacio" runat="server" Text="Aún no hay respuestas en este ticket." ForeColor="Gray" Visible="false"></asp:Label>
                        </div>

                        <div style="display: flex; gap: 10px;">
                            <asp:TextBox ID="txtMensaje" runat="server" CssClass="input-ticket" placeholder="Escribe tu respuesta para el agente..." style="flex: 1;"></asp:TextBox>
                            <asp:Button ID="btnEnviar" runat="server" Text="Enviar ➤" CssClass="btn-ticket-primary" OnClick="btnEnviar_Click" />
                        </div>
                    </asp:Panel>

                    <asp:Label ID="lblInstruccion" runat="server" Text="← Selecciona un ticket de tu lista para ver las respuestas del agente." ForeColor="#64748b"></asp:Label>
                </div>

            </div>
        </main>
    </div>
</asp:Content>
