using System;

namespace CapaModelo
{
    public class ClienteFrecuente
    {
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public int CantidadComprada { get; set; } // total unidades compradas
        public string TopProducto { get; set; } // producto más comprado por este cliente
        public int TopProductoCantidad { get; set; } // cantidad del top producto
    }
}