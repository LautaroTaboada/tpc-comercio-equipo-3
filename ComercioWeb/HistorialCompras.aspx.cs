using dominio;
using negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ComercioWeb
{
    public partial class HistorialCompras : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CompraNegocio negocio = new CompraNegocio();
                Session["listaCompras"] = negocio.listar();
                gvCompras.DataSource = Session["listaCompras"];
                gvCompras.DataBind();
            }
        }

        protected void gvCompras_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(gvCompras.SelectedDataKey.Value);

            CompraNegocio negocio = new CompraNegocio();
            Compra compra = negocio.obtener(id);

            lblFecha.Text = compra.Fecha.ToString("dd/MM/yyyy HH:mm");
            lblProveedor.Text = compra.Proveedor.RazonSocial;
            gvDetalle.DataSource = compra.Detalles;
            gvDetalle.DataBind();
            lblTotal.Text = compra.Total.ToString("C2");
            pnlDetalle.Visible = true;
        }
        protected void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            List<Compra> lista = (List<Compra>)Session["listaCompras"];
            string filtro = txtFiltro.Text.ToUpper();

            gvCompras.DataSource = lista.FindAll(x =>
                x.Id.ToString().Contains(filtro) ||
                x.Proveedor.RazonSocial.ToUpper().Contains(filtro));
            gvCompras.DataBind();
            pnlDetalle.Visible = false;
        }
    }
}