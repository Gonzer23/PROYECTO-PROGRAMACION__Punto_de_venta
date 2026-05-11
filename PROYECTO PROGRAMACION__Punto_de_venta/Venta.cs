using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    public class Venta
    {
        public string nit;
        public string nombre;
        public string apellido;
        public string fecha;
        public string estado;
        public double total;

        public Venta(string nit, string nombre,
                     string apellido, string fecha,
                     string estado, double total)
        {
            this.nit = nit;
            this.nombre = nombre;
            this.apellido = apellido;
            this.fecha = fecha;
            this.estado = estado;
            this.total = total;
        }
    }
}
