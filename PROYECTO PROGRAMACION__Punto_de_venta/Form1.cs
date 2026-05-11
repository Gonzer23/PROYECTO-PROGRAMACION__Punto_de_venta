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
        List<Cliente> listaClientes = new List<Cliente>();
        double totalVenta = 0;
        string rutaClientes = "clientes.json";
        List<Venta> listaVentas = new List<Venta>();
        string rutaVentas = "ventas.json";
        List<DetalleVenta> listaDetalleVentas = new List<DetalleVenta>();
        int numeroFactura = 1;
        string rutaDetalleVentas = "detalleventas.json";
        public Form1()
        {
            InitializeComponent();
            CargarProductos();
            CargarClientes();
            CargarVentas();
            CargarDetalleVentas();
            CargarClientesComboBox();
            CargarProductosComboBox();
            MostrarVentas();
            MostrarVentasPendientes();
            MostrarProductosMasVendidos();
        }
        private void MostrarProductosMasVendidos()
        {
            dataGridView6.Rows.Clear();

            var productosVendidos = listaDetalleVentas
                .GroupBy(d => d.codigoProducto)
                .Select(g => new
                {
                    Codigo = g.Key,
                    CantidadVendida = g.Sum(x => x.cantidad)
                })
                .OrderByDescending(x => x.CantidadVendida);

            foreach (var productoVendido in productosVendidos)
            {
                Producto producto = listaProductos.Find(
                    p => p.codigo == productoVendido.Codigo
                );

                if (producto != null)
                {
                    dataGridView6.Rows.Add(
                        producto.codigo,
                        producto.nombre,
                        productoVendido.CantidadVendida
                    );
                }
            }
        }
        private void MostrarVentasPendientes()
        {
            dataGridView5.Rows.Clear();

            foreach (Venta venta in listaVentas)
            {
                if (venta.estado == "Pendiente")
                {
                    dataGridView5.Rows.Add(
                        venta.numeroFactura,
                        venta.nit,
                        venta.nombre,
                        venta.fecha,
                        venta.estado,
                        venta.total
                    );
                }
            }
        }
        private void GuardarDetalleVentas()
        {
            string json = JsonConvert.SerializeObject(listaDetalleVentas, Formatting.Indented);

            File.WriteAllText(rutaDetalleVentas, json);
        }
        private void CargarDetalleVentas()
        {
            if (File.Exists(rutaDetalleVentas))
            {
                string json = File.ReadAllText(rutaDetalleVentas);

                listaDetalleVentas = JsonConvert.DeserializeObject<List<DetalleVenta>>(json);
            }
        }
        private void MostrarVentas()
        {
            dataGridView4.Rows.Clear();

            foreach (Venta venta in listaVentas)
            {
                dataGridView4.Rows.Add(
                    venta.nit,
                    venta.nombre,
                    venta.apellido,
                    venta.fecha,
                    venta.estado,
                    venta.total
                );
            }
        }
        private void CargarVentas()
        {
            if (File.Exists(rutaVentas))
            {
                string json = File.ReadAllText(rutaVentas);

                listaVentas = JsonConvert.DeserializeObject<List<Venta>>(json);
            }
        }
        private void GuardarVentas()
        {
            string json = JsonConvert.SerializeObject(listaVentas, Formatting.Indented);

            File.WriteAllText(rutaVentas, json);
        }
        private void GuardarProductos()
        {
            string json = JsonConvert.SerializeObject(listaProductos, Formatting.Indented);

            File.WriteAllText(rutaArchivo, json);
        }

        private void GuardarClientes()
        {
            string json = JsonConvert.SerializeObject(listaClientes, Formatting.Indented);

            File.WriteAllText(rutaClientes, json);
        }

        private void CargarClientes()
        {
            if (File.Exists(rutaClientes))
            {
                string json = File.ReadAllText(rutaClientes);

                listaClientes = JsonConvert.DeserializeObject<List<Cliente>>(json);

                dataGridView2.Rows.Clear();

                foreach (Cliente cliente in listaClientes)
                {
                    dataGridView2.Rows.Add(
                        cliente.nit,
                        cliente.nombre,
                        cliente.apellido,
                        cliente.direccion,
                        cliente.telefono
                    );
                }
            }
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

        private void CargarClientesComboBox()
        {
            comboBox1.Items.Clear();

            foreach (Cliente cliente in listaClientes)
            {
                comboBox1.Items.Add(cliente.nit + " - " + cliente.nombre);
            }
        }
        private void CargarProductosComboBox()
        {
            comboBox2.Items.Clear();

            foreach (Producto producto in listaProductos)
            {
                comboBox2.Items.Add(producto.codigo + " - " + producto.nombre);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" ||
                textBox2.Text == "" ||
                textBox3.Text == "" ||
                textBox4.Text == "" ||
                textBox5.Text == "" ||
                textBox6.Text == "")
            {
                MessageBox.Show("Complete todos los campos");

                return;
            }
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
            CargarProductosComboBox();
            limpiarCampos();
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

        private void limpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int fila = dataGridView1.CurrentRow.Index;

                listaProductos.RemoveAt(fila);

                dataGridView1.Rows.RemoveAt(fila);

                GuardarProductos();

                MessageBox.Show("Producto eliminado correctamente");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox7.Text == "" ||
                textBox8.Text == "" ||
                textBox9.Text == "" ||
                textBox10.Text == "" ||
                textBox11.Text == "")
            {
                MessageBox.Show("Complete todos los campos");

                return;
            }
            string nit = textBox7.Text;
            string nombre = textBox8.Text;
            string apellido = textBox9.Text;
            string direccion = textBox10.Text;
            string telefono = textBox11.Text;

            Cliente nuevoCliente = new Cliente(
                nit,
                nombre,
                apellido,
                direccion,
                telefono
            );

            listaClientes.Add(nuevoCliente);

            dataGridView2.Rows.Add(
                nuevoCliente.nit,
                nuevoCliente.nombre,
                nuevoCliente.apellido,
                nuevoCliente.direccion,
                nuevoCliente.telefono
            );

            GuardarClientes();

            MessageBox.Show("Cliente agregado correctamente");
            limpiar_clientes();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView2.Rows[e.RowIndex];

                textBox7.Text = fila.Cells[0].Value.ToString();
                textBox8.Text = fila.Cells[1].Value.ToString();
                textBox9.Text = fila.Cells[2].Value.ToString();
                textBox10.Text = fila.Cells[3].Value.ToString();
                textBox11.Text = fila.Cells[4].Value.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                int fila = dataGridView2.CurrentRow.Index;

                listaClientes[fila].nit = textBox7.Text;
                listaClientes[fila].nombre = textBox8.Text;
                listaClientes[fila].apellido = textBox9.Text;
                listaClientes[fila].direccion = textBox10.Text;
                listaClientes[fila].telefono = textBox11.Text;

                dataGridView2.Rows[fila].Cells[0].Value = textBox7.Text;
                dataGridView2.Rows[fila].Cells[1].Value = textBox8.Text;
                dataGridView2.Rows[fila].Cells[2].Value = textBox9.Text;
                dataGridView2.Rows[fila].Cells[3].Value = textBox10.Text;
                dataGridView2.Rows[fila].Cells[4].Value = textBox11.Text;

                GuardarClientes();

                MessageBox.Show("Cliente editado correctamente");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                int fila = dataGridView2.CurrentRow.Index;

                listaClientes.RemoveAt(fila);

                dataGridView2.Rows.RemoveAt(fila);

                GuardarClientes();

                MessageBox.Show("Cliente eliminado correctamente");
            }
        }

        private void limpiar_clientes()
        {
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indice = comboBox1.SelectedIndex;

            if (indice >= 0)
            {
                textBox12.Text = listaClientes[indice].nombre;
                textBox13.Text = listaClientes[indice].apellido;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente");

                return;
            }

            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto");

                return;
            }

            if (textBox14.Text == "")
            {
                MessageBox.Show("Ingrese cantidad");

                return;
            }
            int indice = comboBox2.SelectedIndex;

            if (indice >= 0)
            {
                Producto producto = listaProductos[indice];
                int cantidad = Convert.ToInt32(textBox14.Text);

                if (cantidad > producto.existencia)
                {
                    MessageBox.Show("No hay suficiente stock");

                    return;
                }

                double subtotal = producto.precioVenta * cantidad;

                dataGridView3.Rows.Add(
                    producto.codigo,
                    producto.nombre,
                    cantidad,
                    producto.precioVenta,
                    subtotal
                );

                totalVenta += subtotal;

                textBox15.Text = totalVenta.ToString();

                MessageBox.Show("Producto agregado a la venta");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView3.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta");

                return;
            }

            string nit = comboBox1.Text;

            string nombre = textBox12.Text;

            string apellido = textBox13.Text;

            string fecha = dateTimePicker1.Value.ToShortDateString();

            string estado = comboBox3.Text;

            double total = totalVenta;

            Venta nuevaVenta = new Venta(
                numeroFactura,
                nit,
                nombre,
                apellido,
                fecha,
                estado,
                total
            );

            listaVentas.Add(nuevaVenta);

            foreach (DataGridViewRow fila in dataGridView3.Rows)
            {
                int codigoProducto = Convert.ToInt32(fila.Cells[0].Value);

                int cantidad = Convert.ToInt32(fila.Cells[2].Value);

                foreach (Producto producto in listaProductos)
                {
                    if (producto.codigo == codigoProducto)
                    {
                        producto.existencia -= cantidad;
                    }
                }

                DetalleVenta nuevoDetalle = new DetalleVenta(
                    numeroFactura,
                    codigoProducto,
                    cantidad
                );

                listaDetalleVentas.Add(nuevoDetalle);
            }
            GuardarVentas();
            GuardarDetalleVentas();
            GuardarProductos();
            CargarProductos();
            MostrarVentas();
            MostrarVentasPendientes();
            MostrarProductosMasVendidos();

            MessageBox.Show("Venta generada correctamente");

            numeroFactura++;

            dataGridView3.Rows.Clear();

            totalVenta = 0;

            textBox15.Text = "";
            limpiar_venta();
        }

        private void limpiar_venta()
        {
            comboBox1.SelectedIndex = -1;
            textBox12.Clear();
            textBox13.Clear();
            comboBox2.SelectedIndex = -1;
            textBox14.Clear();
            textBox15.Clear();
            comboBox3.SelectedIndex = -1;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio = dateTimePicker2.Value.Date;

            DateTime fechaFinal = dateTimePicker3.Value.Date;

            double totalVentas = 0;

            foreach (Venta venta in listaVentas)
            {
                DateTime fechaVenta =
                    Convert.ToDateTime(venta.fecha);

                if (fechaVenta >= fechaInicio &&
                    fechaVenta <= fechaFinal)
                {
                    totalVentas += venta.total;
                }
            }

            textBox16.Text = totalVentas.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio = dateTimePicker4.Value.Date;

            DateTime fechaFinal = dateTimePicker5.Value.Date;

            double gananciaTotal = 0;

            foreach (Venta venta in listaVentas)
            {
                DateTime fechaVenta =
                    Convert.ToDateTime(venta.fecha);

                if (fechaVenta >= fechaInicio &&
                    fechaVenta <= fechaFinal)
                {
                    foreach (DetalleVenta detalle in listaDetalleVentas)
                    {
                        if (detalle.numeroFactura ==
                            venta.numeroFactura)
                        {
                            Producto producto =
                                listaProductos.Find(
                                    p => p.codigo ==
                                    detalle.codigoProducto
                                );

                            if (producto != null)
                            {
                                double gananciaProducto =
                                    (producto.precioVenta -
                                     producto.precioCompra)
                                     * detalle.cantidad;

                                gananciaTotal +=
                                    gananciaProducto;
                            }
                        }
                    }
                }
            }

            textBox17.Text =
                gananciaTotal.ToString();
        }
    }
}
