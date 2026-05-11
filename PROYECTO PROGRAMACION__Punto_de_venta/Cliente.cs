using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    internal class Cliente
    {
        public string nit;
        public string nombre;
        public string apellido;
        public string direccion;
        public string telefono;

        public Cliente(string nit, string nombre, string apellido,
                       string direccion, string telefono)
        {
            this.nit = nit;
            this.nombre = nombre;
            this.apellido = apellido;
            this.direccion = direccion;
            this.telefono = telefono;
        }
    }
}
