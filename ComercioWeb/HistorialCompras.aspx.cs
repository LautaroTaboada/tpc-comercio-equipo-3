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
                gvCompras.DataSource = negocio.listar();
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
    }
}