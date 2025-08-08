using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR_ONE
{
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
            ClienteProductoDAO dao = new ClienteProductoDAO();
            comboSexo.Items.AddRange(new string[] { "M", "F" });
            CargarCategorias();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form10_Load(object sender, EventArgs e)
        {
          
        }
       

        private void CargarCategorias()
        {
            ClienteProductoDAO dao = new ClienteProductoDAO();
            comboCategoria.DataSource = dao.ObtenerCategorias();
            comboCategoria.DisplayMember = "nombre";
            comboCategoria.ValueMember = "id";
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
        
            ClienteProductoDAO dao = new ClienteProductoDAO();

            // Obtener datos del cliente
            string nombre = txtNombreCliente.Text.Trim();
            string ap = txtApellidoPaterno.Text.Trim();
            string am = txtApellidoMaterno.Text.Trim();
            string sexo = comboSexo.SelectedItem?.ToString();

            // Validación cliente
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(ap) || string.IsNullOrEmpty(am) || string.IsNullOrEmpty(sexo))
            {
                MessageBox.Show("Completa todos los campos del cliente.");
                return;
            }

            // Obtener datos del producto
            string nombreProd = txtNombreProducto.Text.Trim();
            decimal precio;
            if (string.IsNullOrEmpty(nombreProd) || !decimal.TryParse(txtPrecioProducto.Text, out precio))
            {
                MessageBox.Show("Completa correctamente los datos del producto.");
                return;
            }

            // Obtener categoría
            string categoriaNombre = comboCategoria.Text;
            int idCategoria = Convert.ToInt32(comboCategoria.SelectedValue);

            // Validar cantidad
            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida.");
                return;
            }

            // Insertar cliente, producto y relación
            int idCliente = dao.InsertarClienteYObtenerId(nombre, ap, am, sexo);
            int idProducto = dao.InsertarProductoYObtenerId(nombreProd, precio, idCategoria);
            dao.InsertarRelacion(idCliente, idProducto, cantidad);

            // Mostrar todos los datos insertados en el DataGridView
            DataTable tabla = new DataTable();
            tabla.Columns.Add("Nombre del cliente");
            tabla.Columns.Add("Apellido paterno");
            tabla.Columns.Add("Apellido materno");
            tabla.Columns.Add("Sexo");
            tabla.Columns.Add("Nombre del producto");
            tabla.Columns.Add("Precio");
            tabla.Columns.Add("Cantidad");
            tabla.Columns.Add("Categoría");

            tabla.Rows.Add(nombre, ap, am, sexo, nombreProd, precio, cantidad, categoriaNombre);

            dataGridView1.DataSource = tabla;

            MessageBox.Show("Cliente, producto y relación insertados correctamente.");
        }

        
        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form8 nuevoFormulario = new Form8();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
}

