using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    internal class Producto
    {
        public int codigo;
        public string nombre;
        public string marca;
        public double precioCompra;
        public double precioVenta;
        public int existencia;

        public Producto(int codigo, string nombre, string marca,
                        double precioCompra, double precioVenta, int existencia)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.marca = marca;
            this.precioCompra = precioCompra;
            this.precioVenta = precioVenta;
            this.existencia = existencia;
        }
    }
}
