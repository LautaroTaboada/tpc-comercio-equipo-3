using dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio
{



    public class CompraNegocio
    {
        public void registrar(Compra compra)
        {
            decimal total = 0;
            foreach (DetalleCompra d in compra.Detalles)
                total += d.Subtotal;
            compra.Total = total;

            int idCompra = agregarCompra(compra);

            foreach (DetalleCompra d in compra.Detalles)
            {
                agregarDetalle(idCompra, d);
                sumarStock(d.Producto.Id, d.Cantidad);
            }
        }
        public List<Compra> listar()
        {
            List<Compra> lista = new List<Compra>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("Select c.idCompra, c.fecha, c.total, p.razonSocial From Compra c Inner Join Proveedor p On p.idProveedor = c.idProveedor Order By c.fecha Desc");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Compra aux = new Compra();
                    aux.Id = (int)datos.Lector["idCompra"];
                    aux.Fecha = (DateTime)datos.Lector["fecha"];
                    aux.Total = (decimal)datos.Lector["total"];
                    aux.Proveedor.RazonSocial = (string)datos.Lector["razonSocial"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public Compra obtener(int idCompra)
        {
            Compra compra = null;
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("Select c.idCompra, c.fecha, c.total, p.razonSocial, d.cantidad, d.precioCompra, pr.nombre as producto From Compra c Inner Join Proveedor p On p.idProveedor = c.idProveedor Inner Join DetalleCompra d On d.idCompra = c.idCompra Inner Join Producto pr On pr.idProducto = d.idProducto Where c.idCompra = @id");
                datos.setearParametro("@id", idCompra);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    if (compra == null)
                    {
                        compra = new Compra();
                        compra.Id = (int)datos.Lector["idCompra"];
                        compra.Fecha = (DateTime)datos.Lector["fecha"];
                        compra.Total = (decimal)datos.Lector["total"];
                        compra.Proveedor.RazonSocial = (string)datos.Lector["razonSocial"];
                    }

                    DetalleCompra linea = new DetalleCompra();
                    linea.Cantidad = (int)datos.Lector["cantidad"];
                    linea.PrecioCompra = (decimal)datos.Lector["precioCompra"];
                    linea.Producto.Nombre = (string)datos.Lector["producto"];
                    compra.Detalles.Add(linea);
                }
                return compra;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        private int agregarCompra(Compra compra)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("Insert into Compra (total, idProveedor, idUsuario) values (@total, @idProveedor, @idUsuario); Select SCOPE_IDENTITY()");
                datos.setearParametro("@total", compra.Total);
                datos.setearParametro("@idProveedor", compra.Proveedor.Id);
                datos.setearParametro("@idUsuario", compra.Usuario.Id);
                return datos.ejecutarAccionScalar();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private void agregarDetalle(int idCompra, DetalleCompra detalle)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("Insert into DetalleCompra (cantidad, precioCompra, idCompra, idProducto) values (@cantidad, @precio, @idCompra, @idProducto)");
                datos.setearParametro("@cantidad", detalle.Cantidad);
                datos.setearParametro("@precio", detalle.PrecioCompra);
                datos.setearParametro("@idCompra", idCompra);
                datos.setearParametro("@idProducto", detalle.Producto.Id);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private void sumarStock(int idProducto, int cantidad)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("Update Producto set stockActual = stockActual + @cantidad Where idProducto = @idProducto");
                datos.setearParametro("@cantidad", cantidad);
                datos.setearParametro("@idProducto", idProducto);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}