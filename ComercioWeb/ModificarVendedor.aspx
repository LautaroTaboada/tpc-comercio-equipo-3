
<%@ Page Title="Modificar vendedor" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ModificarVendedor.aspx.cs" Inherits="ComercioWeb.ModificarVendedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1 class="mb-4">Modificar vendedor</h1>

    <div class="row">
        <div class="col-md-6">

            <div class="mb-3">
                <label class="form-label">ID</label>
                <asp:TextBox runat="server" ID="txtId" CssClass="form-control" Enabled="false" />
            </div>

            <div class="mb-3">
                <label class="form-label">Nombre</label>
                <asp:TextBox runat="server" ID="txtNombre" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator
                    ErrorMessage="El nombre es obligatorio"
                    ControlToValidate="txtNombre"
                    CssClass="text-danger"
                    Display="Dynamic"
                    runat="server" />
            </div>

            <div class="mb-3">
                <label class="form-label">Apellido</label>
                <asp:TextBox runat="server" ID="txtApellido" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator
                    ErrorMessage="El apellido es obligatorio"
                    ControlToValidate="txtApellido"
                    CssClass="text-danger"
                    Display="Dynamic"
                    runat="server" />
            </div>

            <div class="mb-3">
                <label class="form-label">Nombre de usuario</label>
                <asp:TextBox runat="server" ID="txtNombreUsuario" CssClass="form-control" MaxLength="50" />
                <asp:RequiredFieldValidator
                    ErrorMessage="El nombre de usuario es obligatorio"
                    ControlToValidate="txtNombreUsuario"
                    CssClass="text-danger"
                    Display="Dynamic"
                    runat="server" />
            </div>
            <div class="mb-3">
                <label class="form-label">Nueva contraseña (dejar vacío para no cambiarla)</label>
                <asp:TextBox runat="server" ID="txtPassword" CssClass="form-control" TextMode="Password" MaxLength="200" />
            </div>


            <div class="mb-3">
                <asp:Label runat="server" ID="lblError" CssClass="text-danger" Visible="false" />
            </div>

            <div class="mb-3">
                <asp:Button
                    Text="Guardar cambios"
                    runat="server"
                    ID="btnGuardar"
                    CssClass="btn btn-primary"
                    OnClick="btnGuardar_Click" />

                <a href="Usuarios.aspx" class="btn btn-link">Cancelar</a>
            </div>

        </div>
    </div>

</asp:Content>
