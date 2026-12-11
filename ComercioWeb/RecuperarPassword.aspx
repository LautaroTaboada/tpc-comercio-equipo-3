
<%@ Page Title="Recuperar contraseña" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarPassword.aspx.cs" Inherits="boostrabdesdecero.RecuperarPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row justify-content-center">
        <div class="col-md-5">

            <h2 class="mb-4">Recuperar contraseña</h2>

            <div class="alert alert-info">
                Ingresá tu nombre de usuario para identificar tu cuenta.
                El administrador podrá verificar tus datos y asignarte una nueva contraseña.
            </div>

            <div class="mb-3">
                <label class="form-label">Nombre de usuario</label>
                <asp:TextBox ID="txtUsuario" runat="server"
                    CssClass="form-control"
                    placeholder="Ingresá tu nombre de usuario">
                </asp:TextBox>
            </div>

            <asp:Button ID="btnSolicitar" runat="server"
                Text="Solicitar restablecimiento"
                CssClass="btn btn-primary"
                OnClick="btnSolicitar_Click" />

            <asp:Label ID="lblMensaje" runat="server"
                CssClass="d-block mt-3" />

            <div class="mt-3">
                <a href="Login.aspx">Volver al inicio de sesión</a>
            </div>

        </div>
    </div>

</asp:Content>
