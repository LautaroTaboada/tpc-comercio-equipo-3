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
                gvVentas.DataSource = negocio.listar();
                gvVentas.DataBind();
            }
        }

        protected void gvVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = gvVentas.SelectedDataKey.Value.ToString();
            Response.Redirect("Factura.aspx?id=" + id);
        }
    }
}