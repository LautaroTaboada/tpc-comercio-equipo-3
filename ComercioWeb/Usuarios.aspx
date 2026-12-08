
<%@ Page Title="Gestión de usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ComercioWeb.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Usuarios pendientes de aprobación</h2>

    <asp:GridView ID="dgvUsuarios" runat="server"
        AutoGenerateColumns="False"
        CssClass="table table-striped"
        EmptyDataText="No hay usuarios pendientes de aprobación."
        OnRowCommand="dgvUsuarios_RowCommand">

        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" />
            <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="Apellido" HeaderText="Apellido" />

            <asp:TemplateField HeaderText="Acciones">
                <ItemTemplate>
                    <asp:Button
                        ID="btnAprobar"
                        runat="server"
                        Text="Aprobar"
                        CssClass="btn btn-success"
                        CommandName="Aprobar"
                        CommandArgument='<%# Eval("Id") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

    </asp:GridView>
                
<hr />

<h2 class="mt-4">Vendedores aprobados</h2>
    
<div class="row mb-3">
    <div class="col-md-6">
        <asp:TextBox
            ID="txtBuscarVendedor"
            runat="server"
            CssClass="form-control"
            placeholder="Buscar por nombre, apellido o usuario..."
            AutoPostBack="true"
            OnTextChanged="txtBuscarVendedor_TextChanged" />
    </div>
</div>

    <div class="mb-3">
    <a href="UsuariosInactivos.aspx">Ver vendedores inactivos</a>
</div>

<asp:GridView ID="dgvVendedores" runat="server"
    AutoGenerateColumns="False"
    CssClass="table table-striped"
    EmptyDataText="No hay vendedores aprobados."
    OnRowCommand="dgvVendedores_RowCommand">

    <Columns>
        <asp:BoundField DataField="Id" HeaderText="ID" />
        <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
        <asp:BoundField DataField="Apellido" HeaderText="Apellido" />

        <asp:TemplateField HeaderText="Acciones">
    <ItemTemplate>
        <asp:Button
            ID="btnEditar"
            runat="server"
            Text="Editar"
            CssClass="btn btn-primary btn-sm"
            CommandName="Editar"
            CommandArgument='<%# Eval("Id") %>' />

        <asp:Button
            ID="btnDesactivar"
            runat="server"
            Text="Desactivar"
            CssClass="btn btn-outline-danger btn-sm"
            CommandName="Desactivar"
            CommandArgument='<%# Eval("Id") %>'
            OnClientClick="return confirm('¿Está seguro de desactivar este vendedor?');" />
    </ItemTemplate>
</asp:TemplateField>
    </Columns>

</asp:GridView>



</asp:Content>

