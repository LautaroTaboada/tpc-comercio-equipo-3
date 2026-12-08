using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using negocio;
using dominio;

namespace ComercioWeb
{
    public partial class Categorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarCategorias();
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {

            Page.Validate();
            if (!Page.IsValid) return;

            CategoriaNegocio negocio = new CategoriaNegocio();

            if (!string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                if (!negocio.existe(txtNombre.Text.Trim()))
                {
                    Categoria nueva = new Categoria();
                    nueva.Nombre = txtNombre.Text.Trim();

                    negocio.agregar(nueva);

                    cargarCategorias();


                    txtNombre.Text = "";
                    lblMensaje.Text = "Categoria agregada correctamente";
                }
                else
                {
                    lblMensaje.Text = "La categoria ya existe";
                }
            }
            else
            {
                lblMensaje.Text = "Debe ingresar un nombre";
            }
        }
        protected void dgvCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = dgvCategorias.SelectedDataKey.Value.ToString();
            Response.Redirect("FormularioCategoria.aspx?id=" + id);
        }
        protected void dgvCategorias_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(dgvCategorias.DataKeys[e.RowIndex].Value);

            CategoriaNegocio negocio = new CategoriaNegocio();

            negocio.eliminar(id);

            cargarCategorias();
        }

        private void cargarCategorias()
        {
            CategoriaNegocio negocio = new CategoriaNegocio();

            string filtro = txtBuscarCategoria.Text.Trim();

            if (filtro == "")
            {
                dgvCategorias.DataSource = negocio.listar();
            }
            else
            {
                dgvCategorias.DataSource = negocio.buscar(filtro);
            }

            dgvCategorias.DataBind();
        }

        protected void txtBuscarCategoria_TextChanged(object sender, EventArgs e)
        {
            cargarCategorias();
        }

    }
}