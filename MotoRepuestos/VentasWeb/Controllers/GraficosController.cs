using System.Web.Mvc;
using System.Linq;
using System.Collections.Generic;
using CapaDatos;
using CapaModelo;

namespace VentasWeb.Controllers
{
    public class GraficosController : Controller
    {
        public ActionResult Index()
        {
            CD_Reportes cd = CD_Reportes.Instancia;
            // Productos mas vendidos (ya existente)
            var listaProductos = cd.ObtenerProductosMasVendidos();

            var datos = listaProductos.Select(p => new {
                nombre = p.NombreProducto,
                cantidad = p.CantidadVendida
            }).ToList();

            ViewBag.DatosGrafico = datos;

            // Clientes frecuentes + su top producto
            var clientes = cd.ObtenerClientesFrecuentes(10);
            var datosClientes = clientes.Select(c => new {
                idCliente = c.IdCliente,
                nombreCliente = c.NombreCliente,
                cantidad = c.CantidadComprada,
                topProducto = c.TopProducto,
                topProductoCantidad = c.TopProductoCantidad
            }).ToList();

            ViewBag.ClientesFrecuentes = datosClientes;

            return View();
        }

        // Endpoint para obtener productos por cliente (consumible desde JS)
        public JsonResult GetProductosPorCliente(int idCliente)
        {
            CD_Reportes cd = CD_Reportes.Instancia;
            var lista = cd.ObtenerProductosPorCliente(idCliente);
            var result = lista.Select(p => new { nombre = p.NombreProducto, cantidad = p.Cantidad }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}