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
    public partial class HistorialVentas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                VentaNegocio negocio = new VentaNegocio();
                Session["listaVentas"] = negocio.listar();
                gvVentas.DataSource = Session["listaVentas"];
                gvVentas.DataBind();
            }
        }
        protected void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            List<Venta> lista = (List<Venta>)Session["listaVentas"];
            string filtro = txtFiltro.Text.ToUpper();

            gvVentas.DataSource = lista.FindAll(x =>
                x.NumeroFactura.ToUpper().Contains(filtro) ||
                x.Cliente.Nombre.ToUpper().Contains(filtro) ||
                x.Cliente.Apellido.ToUpper().Contains(filtro));
            gvVentas.DataBind();
        }
        protected void gvVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = gvVentas.SelectedDataKey.Value.ToString();
            Response.Redirect("Factura.aspx?id=" + id);
        }
    }
}