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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        private void CentrarControles()
        {
            // Centrar imagen arriba
            pictureBox1.Left = (this.ClientSize.Width - pictureBox1.Width) / 2;
            pictureBox1.Top = 20; // margen superior

            // Centrar el panel debajo de la imagen
            panelRegistro.Left = (this.ClientSize.Width - panelRegistro.Width) / 2;
            panelRegistro.Top = pictureBox1.Bottom + 20; // 20 px debajo de la imagen
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();

            var correo = txtGmail.Text;
            var pass = txtPass.Text;
            var confirmar = txtConfirmar.Text;

            if (pass != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            var usuario = new Usuario();
            bool registrado = usuario.Registrar(correo, pass);

            if (registrado)
            {
                MessageBox.Show("¡Usuario registrado correctamente! Ahora puedes iniciar sesión.");
                this.Close(); // Cierra FormRegistro y vuelve al Login
            }
            else
            {
                MessageBox.Show("El correo ya existe o ocurrió un error.");
            }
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


        private void Form4_Load(object sender, EventArgs e)
        {
            CentrarControles();
            this.WindowState = FormWindowState.Maximized;

            panelRegistro.BackColor = Color.FromArgb(52, 73, 94);
            panelRegistro.ForeColor = Color.White;

            // Habilita el evento Paint
            panelRegistro.Paint += panelRegistro_Paint;

            // Estilo de labels
            lblGmail.ForeColor = Color.White;
            lblPass.ForeColor = Color.White;
            lblConfirmar.ForeColor = Color.White;

            lblGmail.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPass.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblConfirmar.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Textboxes
            txtGmail.Font = new Font("Segoe UI", 10);
            txtPass.Font = new Font("Segoe UI", 10);
            txtPass.PasswordChar = '*';
            txtConfirmar.Font = new Font("Segoe UI", 10);
            txtConfirmar.PasswordChar = '*';

            // Botón
            btnRegistrarCuenta.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegistrarCuenta.BackColor = Color.FromArgb(39, 174, 96); // verde
            btnRegistrarCuenta.FlatStyle = FlatStyle.Flat;
            btnRegistrarCuenta.ForeColor = Color.White;



        }

        private void Form4_Resize(object sender, EventArgs e)
        {
            CentrarControles();

        }

        private void groupBoxRegistro_Enter(object sender, EventArgs e)
        {

        }
    }
}
