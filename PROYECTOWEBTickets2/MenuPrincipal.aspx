<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MenuPrincipal.aspx.cs" Inherits="PROYECTOWEBTickets2.MenuPrincipal" %>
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

                <a href="index.aspx" class="active">
                    ◉ Administrador
                </a>

                <a href="CrearTicket.aspx">
                    ⊕ Crear Ticket
                </a>

                <p class="menu-title">ADMINISTRACIÓN</p>

                <a href="Clientes.aspx">♟ Clientes</a>

                <a href="Usuarios.aspx">▣ Usuarios</a>

                <a href="Tickets.aspx">◆ Tickets</a>

                 <a href="AtenderTicket.aspx">◆ Seguimiento</a>

                

               <a href="javascript:void(0);" onclick="toggleChatbot()" class="btn-chat-sidebar">
              ◈ Asistente Virtual
               </a>
                
               
            </nav>

            <div class="user-sidebar">
                <div class="user-icon">A</div>
                <div>
                    <strong>Administrador</strong>
                    <a href="Inicio.aspx" class="btn-volver">Cerrar sesion</a>
                    <small>Usuario del sistema</small>
                </div>
            </div>

        </aside>

        <main class="main-content">

            <header class="topbar">

                <span class="system-name">Sistema de Soporte</span>

                <div class="profile">
                    <span class="profile-icon">●</span>
                    Administrador
                </div>

            </header>


            <section class="content">

                <div class="page-heading">

                    <div>
                        <h1>◉ MENU</h1>
                        <p>Resumen general del sistema de tickets</p>
                    </div>

                    <a href="CrearTicket.aspx" class="btn-new">
                        + Nuevo Ticket
                    </a>
  
                </div>
       </section>

     <div class="stats">

          <div class="stat-card blue">
              <span>Abiertos</span>
              <h2><asp:Label ID="lblAbiertos" runat="server" Text="0"></asp:Label></h2>
              <div class="stat-icon">✉</div>
          </div>

         <div class="stat-card orange">
             <span>Pendientes</span>
             <h2><asp:Label ID="lblPendientes" runat="server" Text="0"></asp:Label></h2>
             <div class="stat-icon">◷</div>
        </div>

       <div class="stat-card green">
           <span>Resueltos</span>
           <h2><asp:Label ID="lblResueltos" runat="server" Text="0"></asp:Label></h2>
          <div class="stat-icon">✓</div>
      </div>

  <div class="stat-card dark">
         <span>Total Activos</span>
         <h2><asp:Label ID="lblTotalActivos" runat="server" Text="0"></asp:Label></h2>
        <div class="stat-icon">▥</div>
  </div>
  </div>


                <details class="filters">

                    <summary>▼ Filtros y Reportes</summary>

                    <div class="filter-content">

                        <div>
                            <label>Estado</label>
                            <select>
                                <option>Todos</option>
                                <option>Abierto</option>
                                <option>Pendiente</option>
                                <option>Resuelto</option>
                            </select>
                        </div>

                        <div>
                            <label>Prioridad</label>
                            <select>
                                <option>Todas</option>
                                <option>Alta</option>
                                <option>Media</option>
                                <option>Baja</option>
                            </select>
                        </div>

                        <div>
                            <label>Buscar ticket</label>
                            <input type="text" placeholder="Buscar..." />
                        </div>

                    </div>

                </details>


     <div class="table-section">
    <h3>Resultados <small>(<asp:Label ID="lblConteoTabla" runat="server" Text="0"></asp:Label> tickets)</small></h3>

    <div class="table-container">
        <table>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>ASUNTO</th>
                    <th>CLIENTE</th>
                    <th>AGENTE</th>
                    <th>ESTADO</th>
                    <th>PRIORIDAD</th>
                    <th>FECHA</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptTicketsMenu" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td>#<%# Eval("IdTicket") %></td>
                            <td><%# Eval("Titulo") %></td>
                            <td><%# Eval("Cliente") %></td>
                            <td><%# Eval("Agente") %></td>
                            <td><%# Eval("Estado") %></td>
                            <td><%# Eval("Prioridad") %></td>
                            <td><%# Eval("FechaDeCreacion", "{0:dd/MM/yyyy HH:mm}") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>

                <!-- Fila vacía que solo se muestra si no hay registros -->
                <tr id="trVacio" runat="server" visible="false">
                    <td colspan="7" class="empty">
                        <div class="empty-icon">▱</div>
                        No se encontraron tickets.
                    </td>
                </tr>
            </tbody>
        </table>
     </div>
   </div>
 </main>
</div>

    
    <div id="chatbot-ventana" class="chat-box">
        <div class="chat-header">
            <span>◈ Asistente SISTICKET</span>
            <button type="button" class="btn-cerrar-chat" onclick="toggleChatbot()">✖</button>
        </div>

        <div id="chat-mensajes" class="chat-body">
            <div class="msg-bot">Hola Administrador, ¿en qué te ayudo con la gestión de tickets hoy?</div>
        </div>

        <div class="chat-footer">
            <input type="text" id="chat-input" placeholder="Escribe tu consulta..." onkeypress="verificarEnter(event)" />
            <button type="button" onclick="enviarMensaje()">Enviar</button>
        </div>
    </div>

    
    <script>
function toggleChatbot() {
    var ventana = document.getElementById("chatbot-ventana");
    if (ventana.style.display === "flex") {
        ventana.style.display = "none";
    } else {
        ventana.style.display = "flex";
        document.getElementById("chat-input").focus();
    }
}

function verificarEnter(e) {
    if (e.key === "Enter") {
        e.preventDefault();
        enviarMensaje();
    }
}

function enviarMensaje() {
    var input = document.getElementById("chat-input");
    var texto = input.value.trim();
    if (texto === "") return;

    agregarBurbuja(texto, "msg-user");
    input.value = "";

    setTimeout(function() {
        var respuesta = obtenerRespuestaBot(texto.toLowerCase());
        agregarBurbuja(respuesta, "msg-bot");
    }, 400);
}

function agregarBurbuja(texto, clase) {
    var contenedor = document.getElementById("chat-mensajes");
    var div = document.createElement("div");
    div.className = clase;
    div.textContent = texto;
    contenedor.appendChild(div);
    contenedor.scrollTop = contenedor.scrollHeight;
}

function obtenerRespuestaBot(pregunta) {
    if (pregunta.includes("crear") || pregunta.includes("nuevo")) {
        return "Haz clic en '+ Nuevo Ticket' arriba a la derecha o en '⊕ Crear Ticket' en el menú lateral.";
    } else if (pregunta.includes("respaldo") || pregunta.includes("copia")) {
        return "Puedes generar un respaldo de la base de datos en la sección '▣ Copia de Seguridad' del menú.";
    } else if (pregunta.includes("cliente") || pregunta.includes("usuario")) {
        return "En la sección ADMINISTRACIÓN del menú lateral puedes dar de alta nuevos Clientes o Usuarios.";
    } else if (pregunta.includes("hola")) {
        return "¡Hola! Puedo orientarte sobre cómo crear tickets, gestionar usuarios o hacer respaldos.";
    } else {
        return "No tengo una respuesta exacta para eso, pero puedes revisar la sección '◆ Tickets' o '⚙ Configuración'.";
    }
        }
    </script>

</asp:Content>
