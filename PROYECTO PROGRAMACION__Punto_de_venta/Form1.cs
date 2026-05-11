using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace PROYECTO_PROGRAMACION__Punto_de_venta
{
    public partial class Form1 : Form
    {
        List<Producto> listaProductos = new List<Producto>();
        string rutaArchivo = "productos.json";
        public Form1()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
                  
        }
        private void GuardarProductos()
        {
            string json = JsonConvert.SerializeObject(listaProductos, Formatting.Indented);

            File.WriteAllText(rutaArchivo, json);
        }

        private void CargarProductos()
        {
            if (File.Exists(rutaArchivo))
            {
                string json = File.ReadAllText(rutaArchivo);

                listaProductos = JsonConvert.DeserializeObject<List<Producto>>(json);

                dataGridView1.Rows.Clear();

                foreach (Producto producto in listaProductos)
                {
                    dataGridView1.Rows.Add(
                        producto.codigo,
                        producto.nombre,
                        producto.marca,
                        producto.precioCompra,
                        producto.precioVenta,
                        producto.existencia
                    );
                }
            }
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
            GuardarProductos();

            dataGridView1.Rows.Add(
                nuevoProducto.codigo,
                nuevoProducto.nombre,
                nuevoProducto.marca,
                nuevoProducto.precioCompra,
                nuevoProducto.precioVenta,
                nuevoProducto.existencia
            );

            MessageBox.Show("Producto agregado correctamente");
            GuardarProductos();
            limpiar();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = fila.Cells[0].Value.ToString();
                textBox2.Text = fila.Cells[1].Value.ToString();
                textBox3.Text = fila.Cells[2].Value.ToString();
                textBox4.Text = fila.Cells[3].Value.ToString();
                textBox5.Text = fila.Cells[4].Value.ToString();
                textBox6.Text = fila.Cells[5].Value.ToString();
            }
        }



        private void button3_Click(object sender, EventArgs e)

        {
            if (dataGridView1.CurrentRow != null)
            {
                int fila = dataGridView1.CurrentRow.Index;


                listaProductos[fila].codigo = Convert.ToInt32(textBox1.Text);
                listaProductos[fila].nombre = textBox2.Text;
                listaProductos[fila].marca = textBox3.Text;
                listaProductos[fila].precioCompra = Convert.ToDouble(textBox4.Text);
                listaProductos[fila].precioVenta = Convert.ToDouble(textBox5.Text);
                listaProductos[fila].existencia = Convert.ToInt32(textBox6.Text);

                dataGridView1.Rows[fila].Cells[0].Value = textBox1.Text;
                dataGridView1.Rows[fila].Cells[1].Value = textBox2.Text;
                dataGridView1.Rows[fila].Cells[2].Value = textBox3.Text;
                dataGridView1.Rows[fila].Cells[3].Value = textBox4.Text;
                dataGridView1.Rows[fila].Cells[4].Value = textBox5.Text;
                dataGridView1.Rows[fila].Cells[5].Value = textBox6.Text;

                MessageBox.Show("Producto editado correctamente");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int fila = dataGridView1.CurrentRow.Index;

                listaProductos[fila].codigo = Convert.ToInt32(textBox1.Text);
                listaProductos[fila].nombre = textBox2.Text;
                listaProductos[fila].marca = textBox3.Text;
                listaProductos[fila].precioCompra = Convert.ToDouble(textBox4.Text);
                listaProductos[fila].precioVenta = Convert.ToDouble(textBox5.Text);
                listaProductos[fila].existencia = Convert.ToInt32(textBox6.Text);

                dataGridView1.Rows[fila].Cells[0].Value = textBox1.Text;
                dataGridView1.Rows[fila].Cells[1].Value = textBox2.Text;
                dataGridView1.Rows[fila].Cells[2].Value = textBox3.Text;
                dataGridView1.Rows[fila].Cells[3].Value = textBox4.Text;
                dataGridView1.Rows[fila].Cells[4].Value = textBox5.Text;
                dataGridView1.Rows[fila].Cells[5].Value = textBox6.Text;

                MessageBox.Show("Producto editado correctamente");
            }
        }

        private void limpiar()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = fila.Cells[0].Value.ToString();
                textBox2.Text = fila.Cells[1].Value.ToString();
                textBox3.Text = fila.Cells[2].Value.ToString();
                textBox4.Text = fila.Cells[3].Value.ToString();
                textBox5.Text = fila.Cells[4].Value.ToString();
                textBox6.Text = fila.Cells[5].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int fila = dataGridView1.CurrentRow.Index;

                listaProductos[fila].codigo = Convert.ToInt32(textBox1.Text);
                listaProductos[fila].nombre = textBox2.Text;
                listaProductos[fila].marca = textBox3.Text;
                listaProductos[fila].precioCompra = Convert.ToDouble(textBox4.Text);
                listaProductos[fila].precioVenta = Convert.ToDouble(textBox5.Text);
                listaProductos[fila].existencia = Convert.ToInt32(textBox6.Text);

                dataGridView1.Rows[fila].Cells[0].Value = textBox1.Text;
                dataGridView1.Rows[fila].Cells[1].Value = textBox2.Text;
                dataGridView1.Rows[fila].Cells[2].Value = textBox3.Text;
                dataGridView1.Rows[fila].Cells[3].Value = textBox4.Text;
                dataGridView1.Rows[fila].Cells[4].Value = textBox5.Text;
                dataGridView1.Rows[fila].Cells[5].Value = textBox6.Text;

                MessageBox.Show("Producto editado correctamente");
            }
        }
    }
}


