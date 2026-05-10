using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    public partial class Form1 : Form
    {
        List<Producto> listaProductos = new List<Producto>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(textBox1.Text);
            string nombre = textBox2.Text;
            string marca = textBox3.Text;
            double precioCompra = Convert.ToDouble(textBox4.Text);
            double precioVenta = Convert.ToDouble(textBox5.Text);
            int existencia = Convert.ToInt32(textBox6.Text);

            Producto nuevoProducto = new Producto(
                codigo,
                nombre,
                marca,
                precioCompra,
                precioVenta,
                existencia
            );

            listaProductos.Add(nuevoProducto);

            dataGridView1.Rows.Add(
                nuevoProducto.codigo,
                nuevoProducto.nombre,
                nuevoProducto.marca,
                nuevoProducto.precioCompra,
                nuevoProducto.precioVenta,
                nuevoProducto.existencia
            );

            MessageBox.Show("Producto agregado correctamente");
        }
    }
}
