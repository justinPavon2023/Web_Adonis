using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Reportes
    {
        public static CD_Reportes _instancia = null;

        private CD_Reportes()
        {

        }

        public static CD_Reportes Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    _instancia = new CD_Reportes();
                }
                return _instancia;
            }
        }

        public List<ReporteProducto> ReporteProductoTienda(int IdTienda, string CodigoProducto)
        {
            List<ReporteProducto> lista = new List<ReporteProducto>();

            NumberFormatInfo formato = new CultureInfo("es-PE").NumberFormat;
            formato.CurrencyGroupSeparator = ".";

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                SqlCommand cmd = new SqlCommand("usp_rptProductoTienda", oConexion);
                cmd.Parameters.AddWithValue("@IdTienda", IdTienda);
                cmd.Parameters.AddWithValue("@Codigo", CodigoProducto);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ReporteProducto()
                            {
                                RucTienda = dr["Ruc Tienda"].ToString(),
                                NombreTienda = dr["Nombre Tienda"].ToString(),
                                DireccionTienda = dr["Direccion Tienda"].ToString(),
                                CodigoProducto = dr["Codigo Producto"].ToString(),
                                NombreProducto = dr["Nombre Producto"].ToString(),
                                DescripcionProducto = dr["Descripcion Producto"].ToString(),
                                StockenTienda = dr["Stock en tienda"].ToString(),
                                PrecioCompra = Convert.ToDecimal(dr["Precio Compra"].ToString(), new CultureInfo("es-PE")).ToString("N", formato),
                                PrecioVenta = Convert.ToDecimal(dr["Precio Venta"].ToString(), new CultureInfo("es-PE")).ToString("N", formato)
                            });
                        }

                    }

                }
                catch (Exception ex)
                {
                    lista = new List<ReporteProducto>();
                }
            }

            return lista;
        }

        public List<ReporteVenta> ReporteVenta(DateTime FechaInicio, DateTime FechaFin, int IdTienda)
        {
            List<ReporteVenta> lista = new List<ReporteVenta>();

            NumberFormatInfo formato = new CultureInfo("es-PE").NumberFormat;
            formato.CurrencyGroupSeparator = ".";

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                SqlCommand cmd = new SqlCommand("usp_rptVenta", oConexion);
                cmd.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", FechaFin);
                cmd.Parameters.AddWithValue("@IdTienda", IdTienda);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ReporteVenta()
                            {
                                FechaVenta = dr["Fecha Venta"].ToString(),
                                NumeroDocumento = dr["Numero Documento"].ToString(),
                                TipoDocumento = dr["Tipo Documento"].ToString(),
                                NombreTienda = dr["Nombre Tienda"].ToString(),
                                RucTienda = dr["Ruc Tienda"].ToString(),
                                NombreEmpleado = dr["Nombre Empleado"].ToString(),
                                CantidadUnidadesVendidas = dr["Cantidad Unidades Vendidas"].ToString(),
                                CantidadProductos = dr["Cantidad Productos"].ToString(),
                                TotalVenta = Convert.ToDecimal(dr["Total Venta"].ToString(), new CultureInfo("es-PE")).ToString("N", formato)
                            });
                        }

                    }

                }
                catch (Exception ex)
                {
                    lista = new List<ReporteVenta>();
                }
            }

            return lista;

        }

        public class ReporteProductoMasVendido
        {
            public string NombreProducto { get; set; }
            public int CantidadVendida { get; set; }
        }

        public List<ReporteProductoMasVendido> ObtenerProductosMasVendidos()
        {
            List<ReporteProductoMasVendido> lista = new List<ReporteProductoMasVendido>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                string query = @"
            SELECT TOP 10 p.Nombre AS NombreProducto, SUM(dv.Cantidad) AS CantidadVendida
            FROM DETALLE_VENTA dv
            INNER JOIN PRODUCTO p ON dv.IdProducto = p.IdProducto
            GROUP BY p.Nombre
            ORDER BY CantidadVendida DESC";

                SqlCommand cmd = new SqlCommand(query, oConexion);
                cmd.CommandType = CommandType.Text;

                oConexion.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new ReporteProductoMasVendido()
                    {
                        NombreProducto = dr["NombreProducto"].ToString(),
                        CantidadVendida = Convert.ToInt32(dr["CantidadVendida"])
                    });
                }
            }
            return lista;
        }

        // Nuevo: obtiene clientes frecuentes + su producto top
        public List<ClienteFrecuente> ObtenerClientesFrecuentes(int top = 10)
        {
            var lista = new List<ClienteFrecuente>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                string query = @"
SELECT TOP (@Top) c.IdCliente, c.Nombre AS NombreCliente, SUM(dv.Cantidad) AS TotalCantidad
FROM VENTA v
INNER JOIN CLIENTE c ON v.IdCliente = c.IdCliente
INNER JOIN DETALLE_VENTA dv ON v.IdVenta = dv.IdVenta
GROUP BY c.IdCliente, c.Nombre
ORDER BY TotalCantidad DESC";

                SqlCommand cmd = new SqlCommand(query, oConexion);
                cmd.Parameters.AddWithValue("@Top", top);
                cmd.CommandType = CommandType.Text;

                oConexion.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var cliente = new ClienteFrecuente
                        {
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            NombreCliente = dr["NombreCliente"].ToString(),
                            CantidadComprada = Convert.ToInt32(dr["TotalCantidad"]),
                            TopProducto = "",
                            TopProductoCantidad = 0
                        };
                        lista.Add(cliente);
                    }
                }

                // Para cada cliente, obtener su producto top
                string prodQuery = @"
SELECT TOP 1 p.Nombre AS NombreProducto, SUM(dv.Cantidad) AS Cantidad
FROM VENTA v
INNER JOIN DETALLE_VENTA dv ON v.IdVenta = dv.IdVenta
INNER JOIN PRODUCTO p ON dv.IdProducto = p.IdProducto
WHERE v.IdCliente = @IdCliente
GROUP BY p.Nombre
ORDER BY Cantidad DESC";

                foreach (var c in lista)
                {
                    using (SqlCommand cmd2 = new SqlCommand(prodQuery, oConexion))
                    {
                        cmd2.Parameters.AddWithValue("@IdCliente", c.IdCliente);
                        cmd2.CommandType = CommandType.Text;

                        using (SqlDataReader dr2 = cmd2.ExecuteReader())
                        {
                            if (dr2.Read())
                            {
                                c.TopProducto = dr2["NombreProducto"].ToString();
                                c.TopProductoCantidad = dr2["Cantidad"] != DBNull.Value ? Convert.ToInt32(dr2["Cantidad"]) : 0;
                            }
                        }
                    }
                }
            }

            return lista;
        }

        // Nuevo: obtiene la distribución de productos comprados por un cliente
        public List<ProductoPorCliente> ObtenerProductosPorCliente(int idCliente)
        {
            var lista = new List<ProductoPorCliente>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                string query = @"
SELECT p.Nombre AS NombreProducto, SUM(dv.Cantidad) AS Cantidad
FROM VENTA v
INNER JOIN DETALLE_VENTA dv ON v.IdVenta = dv.IdVenta
INNER JOIN PRODUCTO p ON dv.IdProducto = p.IdProducto
WHERE v.IdCliente = @IdCliente
GROUP BY p.Nombre
ORDER BY Cantidad DESC";

                SqlCommand cmd = new SqlCommand(query, oConexion);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                cmd.CommandType = CommandType.Text;

                oConexion.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ProductoPorCliente
                        {
                            NombreProducto = dr["NombreProducto"].ToString(),
                            Cantidad = dr["Cantidad"] != DBNull.Value ? Convert.ToInt32(dr["Cantidad"]) : 0
                        });
                    }
                }
            }

            return lista;
        }
    }
}