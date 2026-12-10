using negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ComercioWeb
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarDashboard();
            }
        }

        private void cargarDashboard()
        {
            DashboardNegocio negocio = new DashboardNegocio();

            lblVentasDia.Text = negocio.obtenerVentasDelDia().ToString("C2");
            lblComprasMes.Text = negocio.obtenerComprasDelMes().ToString("C2");
            lblStockBajo.Text = negocio.obtenerProductosStockBajo().ToString();
            lblVendedoresActivos.Text = negocio.obtenerVendedoresActivos().ToString();

            bool esAdmin = Seguridad.esAdmin(Session["usuario"]);
            phCompras.Visible = esAdmin;
            phVendedores.Visible = esAdmin;
        }
    }
}
