using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    public class Venta
    {
        public string cliente;
        public string fecha;
        public string estado;
        public double total;

        public Venta(string cliente, string fecha,
                     string estado, double total)
        {
            this.cliente = cliente;
            this.fecha = fecha;
            this.estado = estado;
            this.total = total;
        }
    }
}
