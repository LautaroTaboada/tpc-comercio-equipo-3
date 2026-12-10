<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HistorialVentas.aspx.cs" Inherits="ComercioWeb.HistorialVentas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="mb-3">Historial de ventas</h1>
    <div class="mb-3 col-md-4">
        <asp:TextBox ID="txtFiltro" runat="server" CssClass="form-control"
            placeholder="Buscar por factura o cliente"
            AutoPostBack="true" OnTextChanged="txtFiltro_TextChanged" />
    </div>
    <asp:GridView ID="gvVentas" runat="server"
        DataKeyNames="Id"
        CssClass="table"
        AutoGenerateColumns="false"
        OnSelectedIndexChanged="gvVentas_SelectedIndexChanged">
        <Columns>
            <asp:BoundField HeaderText="Factura" DataField="NumeroFactura" />
            <asp:BoundField HeaderText="Fecha" DataField="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:TemplateField HeaderText="Cliente">
                <ItemTemplate><%# Eval("Cliente.NombreCompleto") %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Total" DataField="Total" DataFormatString="{0:C2}" />
            <asp:TemplateField HeaderText="Acción" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Select" Text="Ver detalle" CssClass="btn btn-sm btn-outline-secondary" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>