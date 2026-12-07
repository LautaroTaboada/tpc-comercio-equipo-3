using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio
{
    public class DashboardNegocio
    {
        // Total de ventas realizadas durante el día
        public decimal obtenerVentasDelDia()
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(@"SELECT ISNULL(SUM(total), 0)
                    FROM Venta
                    WHERE fecha >= CONVERT(DATE, GETDATE())
                    AND fecha < DATEADD(DAY, 1, CONVERT(DATE, GETDATE()))");

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToDecimal(datos.Lector[0]);

                return 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Total de compras realizadas durante el mes
        public decimal obtenerComprasDelMes()
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(@"SELECT ISNULL(SUM(total), 0)
                    FROM Compra
                    WHERE fecha >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                    AND fecha < DATEADD(MONTH, 1,
                        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))");

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToDecimal(datos.Lector[0]);

                return 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Cantidad de productos cuyo stock llegó al mínimo o está por debajo
        public int obtenerProductosStockBajo()
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(@"SELECT COUNT(*)
                    FROM Producto
                    WHERE activo = 1
                    AND stockActual <= stockMinimo");

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector[0]);

                return 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        // Cantidad de vendedores aprobados y activos
        public int obtenerVendedoresActivos()
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(@"SELECT COUNT(*)
                    FROM Usuario
                    WHERE idPerfil = 2
                    AND aprobado = 1
                    AND activo = 1");

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector[0]);

                return 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}

