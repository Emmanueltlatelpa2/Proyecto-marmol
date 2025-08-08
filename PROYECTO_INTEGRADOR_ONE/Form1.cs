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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void CentrarControles()
        {
            panelRegistro.Left = (this.ClientSize.Width - panelRegistro.Width) / 2;
            pictureBox1.Left = (this.ClientSize.Width - pictureBox1.Width) / 2;

            panelRegistro.Top = (this.ClientSize.Height - (panelRegistro.Height + pictureBox1.Height + 10)) / 2 + pictureBox1.Height + 10;
            pictureBox1.Top = panelRegistro.Top - pictureBox1.Height - 10;
        }

        private void panelRegistro_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle rect = panelRegistro.ClientRectangle;
            rect.Inflate(-1, -1);

            using (GraphicsPath path = RoundedRect(rect, 20))
            using (Pen pen = new Pen(Color.White, 2))
            {
                g.DrawPath(pen, path);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            // top left
            path.AddArc(arc, 180, 90);

            // top right
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           // this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            CentrarControles();


            panelRegistro.BackColor = Color.FromArgb(52, 73, 94);
            panelRegistro.ForeColor = Color.White;

            // Habilita el evento Paint
            panelRegistro.Paint += panelRegistro_Paint;

           
            label2.ForeColor = Color.White;
            label3.ForeColor = Color.White;

            btnIniciarSesion.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnIniciarSesion.BackColor = Color.FromArgb(26, 188, 156);
            btnIniciarSesion.FlatStyle = FlatStyle.Flat;
            btnIniciarSesion.ForeColor = Color.White;

            btnRegistrar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegistrar.BackColor = Color.FromArgb(41, 128, 185);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = Color.White;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Form2 nuevoFormulario = new Form2();
            //nuevoFormulario.Show();
            //this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Form4 nuevoFormulario = new Form4();
            //nuevoFormulario.Show();
            //this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Form6 nuevoFormulario = new Form6();
            //nuevoFormulario.Show();
            //this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            //Form8 nuevoFormulario = new Form8();
            //nuevoFormulario.Show();
            //this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var correo = txtGmail.Text.Trim();
            var pass = txtPass.Text.Trim();

            // Validar que los campos no estén vacíos
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Por favor, llena todos los campos.");
                return; // No continúa
            }

            Usuario usuario = new Usuario();

            // Validar si los datos están registrados
            if (usuario.Validar(correo, pass))
            {
                MessageBox.Show("Bienvenido");
                Form2 menu = new Form2();
                menu.Show();
                this.Hide(); // Oculta el login
            }
            else
            {
                MessageBox.Show("Gmail o contraseña incorrectos.");
                txtPass.Clear();
            }
        }


        private void button2_Click_1(object sender, EventArgs e)
        {

            Form4 nuevoFormulario = new Form4();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button3_Click_3(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CentrarControles();
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Form2 menu = new Form2();
            menu.Show();
            this.Hide();
        }
    }
}
