<%@ Page Title="Vendedores inactivos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UsuariosInactivos.aspx.cs" Inherits="ComercioWeb.UsuariosInactivos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1 class="mb-4">Vendedores inactivos</h1>

    <div class="mb-3">
        <a href="Usuarios.aspx">Volver a usuarios</a>
    </div>

    <asp:GridView ID="gvVendedoresInactivos"
        runat="server"
        OnSelectedIndexChanged="gvVendedoresInactivos_SelectedIndexChanged"
        CssClass="table table-striped"
        AutoGenerateColumns="false"
        DataKeyNames="Id"
        EmptyDataText="No hay vendedores inactivos.">

        <Columns>
            <asp:BoundField HeaderText="ID" DataField="Id" />
            <asp:BoundField HeaderText="Usuario" DataField="NombreUsuario" />
            <asp:BoundField HeaderText="Nombre" DataField="Nombre" />
            <asp:BoundField HeaderText="Apellido" DataField="Apellido" />

            <asp:TemplateField HeaderText="Acción" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end text-nowrap">
           <ItemTemplate>
            <asp:LinkButton
            runat="server"
            CommandName="Select"
            Text="Reactivar"
            CssClass="btn btn-sm btn-outline-success"
            OnClientClick="return confirm('¿Desea reactivar este vendedor?');" />
    </ItemTemplate>
</asp:TemplateField>
        </Columns>

    </asp:GridView>

</asp:Content>