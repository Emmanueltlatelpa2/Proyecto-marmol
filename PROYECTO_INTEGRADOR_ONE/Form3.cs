using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace PROYECTO_INTEGRADOR_ONE
{
    public partial class Form3 : Form
    {

        ProductoDAO dao = new ProductoDAO(); // Tu clase que se conecta a la base

        public Form3()
        {
            InitializeComponent(); // ✅ Esto está bien
            CargarProductos();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;


            label.Text = "Productos";
            label.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            label.Dock = DockStyle.Bottom;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Height = 50; // Altura del label
            label.AutoSize = false;


            Panel panelAlerta = new Panel();
            panelAlerta.Name = "panelAlerta";
            panelAlerta.Size = new Size(350, 50);
            panelAlerta.BackColor = Color.FromArgb(255, 234, 167); // Amarillo suave
            panelAlerta.BorderStyle = BorderStyle.FixedSingle;
            panelAlerta.Visible = false;
            panelAlerta.Location = new Point(20, 20); // Ubicación en tu formulario

            Label lblMensaje = new Label();
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Text = "⚠ Stock bajo: por favor repón el inventario.";
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblMensaje.ForeColor = Color.FromArgb(40, 40, 40);
            lblMensaje.Location = new Point(10, 15);

            panelAlerta.Controls.Add(lblMensaje);
            this.Controls.Add(panelAlerta);








            // === PANEL INFERIOR ===
            Panel panelInferior = new Panel();
            panelInferior.Dock = DockStyle.Bottom;
            panelInferior.Height = 100;
            panelInferior.BackColor = Color.White;

            // === BOTONES EN PANEL INFERIOR ===
            TableLayoutPanel tblBotones = new TableLayoutPanel();
            tblBotones.Dock = DockStyle.Fill;
            tblBotones.ColumnCount = 4;

            for (int i = 0; i < 4; i++)
            {
                tblBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            btnModificar.Dock = DockStyle.Fill;
            btnInsertar.Dock = DockStyle.Fill;
            btnEliminar.Dock = DockStyle.Fill;
            btnRegresarMenu.Dock = DockStyle.Fill;

            //Button[] botones = { btnModificar, btnInsertar, btnEliminar, btnRegresarMenu };

            //foreach (Button btn in botones)
            //{
            //    if (btn != null)
            //    {
            //        btn.BackColor = Color.Teal;
            //        btn.ForeColor = Color.White;
            //        btn.FlatStyle = FlatStyle.Flat;
            //        btn.FlatAppearance.BorderSize = 0;
            //        btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            //    }
            //}
            tblBotones.Controls.Add(btnModificar, 0, 0);
            tblBotones.Controls.Add(btnInsertar, 1, 0);
            tblBotones.Controls.Add(btnEliminar, 2, 0);
            tblBotones.Controls.Add(btnRegresarMenu, 3, 0);

            panelInferior.Controls.Add(tblBotones);

            this.Controls.Add(dgv);         // Se agrega primero para estar "atrás"
            this.Controls.Add(panelDerecho); // Se superpone a la derecha
            this.Controls.Add(panelInferior); // Se superpone abajo
        }

        private void comboBoxId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxId.SelectedValue == null || !(comboBoxId.SelectedValue is int))
                return;

            int idSeleccionado = Convert.ToInt32(comboBoxId.SelectedValue);
            ProductoDAO dao = new ProductoDAO();
            DataRow fila = dao.ObtenerProductoPorId(idSeleccionado);

            if (fila != null)
            {
                //txtNombre.Text = fila["nombre"].ToString();
                txtPrecio.Text = fila["precio"].ToString();
                txtStock.Text = fila["stock"].ToString();
                txtTipo.Text = fila["tipo"].ToString();
            }
        }

        private void CargarProductos()
        {
            dgv.DataSource = dao.ObtenerProductos();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            

            }
        

        private void Form3_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)

            ProductoDAO producto = new ProductoDAO();
            DataTable tabla = producto.ObtenerProductos();

           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void btnconsultar_Click(object sender, EventArgs e)
        {
            ProductoDAO dao = new ProductoDAO();
            dgv.DataSource = dao.ObtenerProductos();
           //  DataTable tabla = dao.ObtenerProductos();
            
            

        }

        public void LLenarComboBox_X_Id(System.Windows.Forms.ComboBox cmb1)
        {
            string cadenaConexion = "host=localhost;Uid=root;Database=prueba;Port=3306";
            using (MySqlConnection connection = new MySqlConnection(cadenaConexion))
            {
                string query = "select id from usuario";
                MySqlCommand cmd = new MySqlCommand(query, connection);

                connection.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmb1.Items.Add(reader["id"].ToString());
                }
                connection.Close();
            }


        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new ProductoDAO().ActualizarVista(dgv);
        }

        private void btninsertar_Click(object sender, EventArgs e)
        {
            
        }
        

        //private void btnEliminar_Click(object sender, EventArgs e)
        //{
        //    int id = Convert.ToInt32(txtId.Text);
        //    new ProductoDAO().EliminarProducto(id);

        //    CargarProductos(); // ✅ Recarga el DGV automáticamente
        //    txtId.Clear();
        //}

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (comboBoxId.SelectedValue == null)
            {
                MessageBox.Show("Por favor selecciona un ID de producto.");
                return;
            }

            int id = Convert.ToInt32(comboBoxId.SelectedValue);
           // string nombre = txtNombre.Text.Trim();
            string tipo = txtTipo.Text.Trim();

            if ( string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text) || string.IsNullOrWhiteSpace(tipo))
            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("El precio debe ser un número decimal.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("El stock debe ser un número entero.");
                return;
            }

            ProductoDAO producto = new ProductoDAO();
            producto.Modificar_Actualizar(id,  precio, stock, tipo);
            producto.ActualizarVista(dgv); // Esto actualiza el DataGridView si lo estás usando

            // Limpia los campos
            comboBoxId.SelectedIndex = -1;
           // txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtTipo.Clear();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnVerStock_Click(object sender, EventArgs e)
        {
            
        }

        private void panelDerecho_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ProductoDAO dao = new ProductoDAO();
            DataTable datos = dao.ObtenerSoloIdYNombre();

            comboBoxId.DisplayMember = "nombre";
            comboBoxId.ValueMember = "id";
            comboBoxId.DataSource = datos;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (comboBoxId.SelectedValue == null)
                return;

            int idSeleccionado = Convert.ToInt32(comboBoxId.SelectedValue);
            ProductoDAO dao = new ProductoDAO();
            DataRow fila = dao.ObtenerProductoPorId(idSeleccionado);

            if (fila != null)
            {
               // txtNombre.Text = fila["nombre"].ToString();
                txtPrecio.Text = fila["precio"].ToString();
                txtStock.Text = fila["stock"].ToString();
                txtTipo.Text = fila["tipo"].ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (comboBoxId.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un producto.");
                return;
            }

            int id = Convert.ToInt32(comboBoxId.SelectedValue);
            new ProductoDAO().EliminarProducto(id);

            // Refresca DGV si usas uno
            CargarProductos();

            // Limpia los controles
            comboBoxId.SelectedIndex = -1;
            //txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtTipo.Clear();
        }

        private void comboBoxId_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        //private void txtIdProducto_TextChanged(object sender, EventArgs e)
        //{

        //}
        ////public  void CargarProductos()
        ////{
        ////    dgv.DataSource = dao.ObtenerProductos(); // Llena el DataGridView
        ////}
    }
}