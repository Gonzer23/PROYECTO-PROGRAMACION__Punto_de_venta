using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    public class DetalleVenta
    {
        public int numeroFactura;
        public int codigoProducto;
        public int cantidad;

        public DetalleVenta(int numeroFactura,
                            int codigoProducto,
                            int cantidad)
        {
            this.numeroFactura = numeroFactura;
            this.codigoProducto = codigoProducto;
            this.cantidad = cantidad;
        }
    }
}
