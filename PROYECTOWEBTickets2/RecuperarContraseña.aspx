<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="RecuperarContraseña.aspx.cs" Inherits="PROYECTOWEBTickets2.RecuperarContraseña" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS.css" rel="stylesheet" />
    
</asp:Content>
   <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="form-grup">
            
            <asp:Label ID="lblContraseña" runat="server" Text="¿Olvidaste tu contraseña?" CssClass="form-titulo"></asp:Label>

       </div>

          <div class="campo-grupo">
               <asp:Label ID="lblUsuarioRec" runat="server" Text="Usuario" CssClass="form-label"></asp:Label>
               <asp:TextBox ID="txtUsuario" runat="server" placeholder="Ej. Mayra1234" CssClass="form-input"></asp:TextBox>
               <asp:RequiredFieldValidator ID="rfvUsuario" runat="server"
                   ControlToValidate="txtUsuario"
                   ErrorMessage="* Ingresa tu usuario"
                   Display="Dynamic" CssClass="validation-error"></asp:RequiredFieldValidator>
         </div>
     

            <div class="campo-grupo">
                <asp:Label ID="albContraseñaA" runat="server" Text="Nueva Contraseña" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtContraseña" runat="server" TextMode="Password" placeholder="*********" CssClass="form-input"></asp:TextBox>
                
                <asp:RegularExpressionValidator ID="revNuevaContraseña" 
                    runat="server" 
                    ControlToValidate="txtContraseña"
                    ValidationExpression="^.{8,}$" 
                    ErrorMessage="* Mínimo 8 caracteres"
                    Display="Dynamic" 
                    CssClass="validation-error"></asp:RegularExpressionValidator>
                
                <asp:RequiredFieldValidator ID="rfvcontraseña" 
                    runat="server"
                    ControlToValidate="txtContraseña"
                    ErrorMessage="* Este campo es obligatorio"
                    Display="Dynamic" 
                    CssClass="validation-error"></asp:RequiredFieldValidator>
      </div>
            <div class="campo-grupo">
                <asp:Label ID="albNuevaContraseña" runat="server" Text="Confirmar Contraseña" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="txtNuevaContraseña" runat="server" TextMode="Password" placeholder="*********" CssClass="form-input"></asp:TextBox>

                <asp:CompareValidator ID="cvConfirmarContraseña" 
                    runat="server" 
                    ErrorMessage="* Las contraseñas no coinciden"
                    ControlToValidate="txtNuevaContraseña" 
                    ControlToCompare="txtContraseña" 
                    Operator="Equal"
                    Display="Dynamic" 
                    CssClass="validation-error"></asp:CompareValidator>
            </div>

            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="btn-guardar" />

            <asp:Label ID="lblMensaje" runat="server" Text="Se restableció tu nueva contraseña" CssClass="mensaje-exito" Visible="false"></asp:Label>

        </div>
    
</asp:Content>

