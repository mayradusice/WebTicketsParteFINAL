<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AtenderTicket.aspx.cs" Inherits="PROYECTOWEBTickets2.AtenderTicket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="dashboard">
        
        
        <aside class="sidebar">
            <div class="logo"><strong>▣ Tickets</strong></div>
            <nav class="menu">
                <a href="MenuPrincipalAgente.aspx">◉ Panel Agente</a>
                <a href="Tickets.aspx">Ver Tickets</a>
                <a href="AtenderTicket.aspx" class="active">Resolver y Chat</a>
                <asp:Button ID="btnVolver" runat="server" Text="← Volver" CssClass="btn-get-started" OnClientClick="history.back(); return false;" />
            </nav>
            <div class="user-sidebar">
                <div class="user-icon">AG</div>
                <div>
                    <a href="Login.aspx" class="btn-volver">Cerrar Sesión</a>
                    <small>Agente de Soporte</small>
                </div>
            </div>
        </aside>

        <main class="main-content ticket-page">
            <header class="topbar">
                <h1>Mesa de Resolución y Chat</h1>
                <div class="topbar-right">
                    <span class="breadcrumb">Agente / <strong>Resolver Tickets</strong></span>
                </div>
            </header>

            <div class="ticket-grid" style="display: grid; grid-template-columns: 1fr 1.5fr; gap: 20px;">
                
                <!-- COLUMNA IZQUIERDA: Lista de Tickets para seleccionar -->
                <div class="ticket-card">
                    <h2>Bandeja de Tickets</h2>
                    <p style="font-size: 13px; color: #666;">Selecciona un ticket para abrir el chat y resolverlo:</p>
                    
                    <asp:GridView ID="gvBandeja" runat="server" AutoGenerateColumns="False" DataKeyNames="IdTicket"
                        CssClass="history-table" OnSelectedIndexChanged="gvBandeja_SelectedIndexChanged" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="IdTicket" HeaderText="Folio" />
                            <asp:BoundField DataField="Titulo" HeaderText="Asunto" />
                            <asp:BoundField DataField="TipoPrioridad" HeaderText="Prioridad" />
                            <asp:BoundField DataField="TipoEstado" HeaderText="Estado" />
                            <asp:CommandField ShowSelectButton="True" SelectText="Atender" ControlStyle-CssClass="btn-ticket-primary" />
                        </Columns>
                    </asp:GridView>
                </div>

                <!-- COLUMNA DERECHA: Detalle, Cambio de Estado y Chat -->
                <div class="ticket-card">
                    <asp:Panel ID="pnlDetalleChat" runat="server" Visible="false">
                        <div style="display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #eee; padding-bottom: 10px;">
                            <div>
                                <h2 style="margin:0;"><asp:Label ID="lblTituloTicket" runat="server"></asp:Label></h2>
                                <small>Cliente: <strong><asp:Label ID="lblCliente" runat="server"></asp:Label></strong> | Folio #<asp:Label ID="lblFolio" runat="server"></asp:Label></small>
                            </div>
                            <asp:Button ID="btnTomarTicket" runat="server" Text="✋ Asignarme Ticket" CssClass="btn-ticket-outline" OnClick="btnTomarTicket_Click" />
                        </div>

                        
                        <div style="background: #f8fafc; padding: 12px; border-radius: 8px; margin: 12px 0; border-left: 4px solid #1e3a8a;">
                            <strong>Problema reportado:</strong><br />
                            <asp:Label ID="lblDescripcion" runat="server"></asp:Label>
                        </div>

                        
                        <div class="form-row-2" style="display: flex; gap: 10px; align-items: flex-end; margin-bottom: 15px;">
                            <div class="form-group" style="flex: 1; margin: 0;">
                                <label>Estado del Ticket</label>
                                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="input-ticket">
                                    <asp:ListItem Text="Abierto" Value="1" />
                                    <asp:ListItem Text="En Proceso" Value="2" />
                                    <asp:ListItem Text="Resuelto" Value="3" />
                                    <asp:ListItem Text="Cerrado" Value="4" />
                                </asp:DropDownList>
                            </div>
                            <asp:Button ID="btnCambiarEstado" runat="server" Text="Guardar Estado" CssClass="btn-ticket-dark" OnClick="btnCambiarEstado_Click" />
                        </div>

                        <hr />

                        <!-- Área de Chat -->
<h3>Conversación con el Cliente</h3>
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
    <asp:Label ID="lblSinMensajes" runat="server" Text="No hay mensajes aún. Escribe la primera respuesta para el cliente." ForeColor="Gray" Visible="false"></asp:Label>
</div>


                        
                        <div style="display: flex; gap: 10px;">
                            <asp:TextBox ID="txtMensaje" runat="server" CssClass="input-ticket" placeholder="Escribe tu respuesta o solución para el cliente..." style="flex: 1;"></asp:TextBox>
                            <asp:Button ID="btnEnviarMensaje" runat="server" Text="Enviar ➤" CssClass="btn-ticket-primary" OnClick="btnEnviarMensaje_Click" />
                        </div>
                    </asp:Panel>

                    <asp:Label ID="lblPlaceholder" runat="server" Text="← Selecciona un ticket de la lista izquierda para ver los detalles y responder." ForeColor="#64748b"></asp:Label>
                </div>

            </div>
        </main>
    </div>
</asp:Content>
