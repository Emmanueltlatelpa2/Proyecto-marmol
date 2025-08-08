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
    
    public partial class Form5 : Form
    {
        // private MaterialConsulta productoConsulta = new MaterialConsulta();
     

        public Form5()
        {
            InitializeComponent(); // ✅ Esto está bien
            
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;


            labelTitulo.Text = "Material";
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
            this.Controls.Add(panelInferior); // Se superpone abajo
        }

       

        private void button1_Click(object sender, EventArgs e)
        {

         
           

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)
            MATERIAL dao = new MATERIAL();
            dao.ActualizarVistaMaterialesConClientes(dgv);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        //private void btnConexion_Click(object sender, EventArgs e)
        //{
        //    string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        //    using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
        //    {
        //        try
        //        {
        //            conexion.Open();
        //            lblconexion.Text = ("Conectado a MySQL exitosamente");
        //        }
        //        catch (Exception ex)
        //        {
        //            lblconexion.Text = ("Error: " + ex.Message);
        //        }
        //    }
        

        private void btnModificar_Click(object sender, EventArgs e)
        {
           

        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
           

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

           
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
          new   MATERIALDAO().ActualizarVista(dgv);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }

