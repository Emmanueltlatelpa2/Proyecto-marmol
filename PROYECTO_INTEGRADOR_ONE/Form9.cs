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


namespace PROYECTO_INTEGRADOR_ONE
{
    public partial class Form9 : Form
    {
        Cliente dao = new Cliente();

        public Form9()
        {
            InitializeComponent();
            CargarClientes();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            labelTitulo.Text = "Clientes";
            labelTitulo.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            labelTitulo.Dock = DockStyle.Bottom;
            labelTitulo.TextAlign = ContentAlignment.MiddleCenter;
            labelTitulo.Height = 50; // Altura del label
            labelTitulo.AutoSize = false;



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

            Button[] botones = { btnModificar, btnInsertar, btnEliminar, btnRegresarMenu };
            foreach (Button btn in botones)
            {
                btn.BackColor = Color.Teal;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            }

            tblBotones.Controls.Add(btnModificar, 0, 0);
            tblBotones.Controls.Add(btnInsertar, 1, 0);
            tblBotones.Controls.Add(btnEliminar, 2, 0);
            tblBotones.Controls.Add(btnRegresarMenu, 3, 0);

            panelInferior.Controls.Add(tblBotones);

            this.Controls.Add(dgv);         // Se agrega primero para estar "atrás"
            this.Controls.Add(panelDerecho); // Se superpone a la derecha
                                             //  this.Controls.Add(panelDerecho); // Se superpone a la derecha
            this.Controls.Add(panelInferior); // Se superpone abajo

        }
        private void CargarClientes()
        {
            dgv.DataSource = dao.ObtenerClientes();
            dao.ActualizarVista(dgv); // Asume que 'dgv' es tu DataGridView
        }
        private void button1_Click(object sender, EventArgs e)
        {

            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            new Cliente().ActualizarVista(dgv);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debes ingresar el ID del cliente que deseas eliminar.");
                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            Cliente dao = new Cliente();
            dao.EliminarCliente(id);

            CargarClientes();
            txtId.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            long telefono = Convert.ToInt64(txtTelefono.Text);
            string gmail = txtGmail.Text.Trim();

            Cliente dao = new Cliente();
            dao.InsertarCliente(nombre, telefono, gmail);

            CargarClientes(); // ✅ Refresca el DataGridView

            // Limpieza de campos
            txtId.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtGmail.Clear();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

       

        private void Form9_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            Cliente dao = new Cliente();
            dgv.DataSource = dao.ObtenerClientes();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtId.Text);
            string nuevoNombre = txtNombre.Text.Trim();
            long nuevoTelefono = Convert.ToInt64(txtTelefono.Text);
            string nuevoGmail = txtGmail.Text.Trim();

            Cliente dao = new Cliente();
            dao.ModificarCliente(id, nuevoNombre, nuevoTelefono, nuevoGmail);

            CargarClientes(); // ✅ Refresca el DataGridView

            // Limpieza de campos
            txtId.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtGmail.Clear();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}
