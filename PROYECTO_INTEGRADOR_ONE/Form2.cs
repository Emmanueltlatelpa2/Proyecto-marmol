using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PROYECTO_INTEGRADOR_ONE
{
    public partial class Form2 : Form
    {
        //ProductoDAO dao = new ProductoDAO();

        public Form2()
        {
            InitializeComponent();
            //// Label grande "Bienvenido"
            //Label lblGrande = new Label();
            //lblGrande.Text = "Bienvenido";
            //lblGrande.Font = new Font("Arial", 24, FontStyle.Bold);
            //lblGrande.AutoSize = true;
            //lblGrande.ForeColor = Color.Black;

            //// Posicionar el Label centrado horizontalmente y arriba (10 píxeles del borde superior)
            //int x = (this.ClientSize.Width - lblGrande.PreferredWidth) / 2;
            //int y = 10;
            //lblGrande.Location = new Point(x, y);

            //this.Controls.Add(lblGrande);

            //// Label "Catálogo" debajo del anterior
            //Label lblCatalogo = new Label();
            //lblCatalogo.Text = "Catálogo";
            //lblCatalogo.Font = new Font("Arial", 18, FontStyle.Regular);
            //lblCatalogo.AutoSize = true;
            //lblCatalogo.ForeColor = Color.Black;

            //// Posicionar debajo del anterior (10 píxeles más abajo)
            //int x2 = (this.ClientSize.Width - lblCatalogo.PreferredWidth) / 2;
            //int y2 = lblGrande.Location.Y + lblGrande.Height + 10;
            //lblCatalogo.Location = new Point(x2, y2);

            //this.Controls.Add(lblCatalogo);




        }
        



        private void button1_Click(object sender, EventArgs e)
        {
            Form3 nuevoFormulario = new Form3();
            nuevoFormulario.Show();
            this.Hide();

           //new  dgv.DataSource = dao.ObtenerProductos();

          //   DataTable tabla = dao.ObtenerProductos();



        }


        private void button2_Click(object sender, EventArgs e)
        {
            Form5 nuevoFormulario = new Form5();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Form7 nuevoFormulario = new Form7();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Form9 nuevoFormulario = new Form9();
            nuevoFormulario.Show();
            this.Hide();
        }
        private void AplicarEstilo()
        {
            // Estilos generales
            this.BackColor = Color.Black;
            labelTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);

            Button[] botones = { btnProductos, btnMaterial, btnProveedor, btnCliente, btnCerrar };
            foreach (var btn in botones)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.Gray;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = comboBox1.SelectedItem.ToString();

            // Primero, ocultar todos
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            pictureBox5.Visible = false;
            // Primero, ocultar todos
            pictureBox7.Visible = false;
            pictureBox8.Visible = false;
            pictureBox9.Visible = false;
            pictureBox10.Visible = false;
            pictureBox11.Visible = false;

            switch (seleccion)
            {
                case "Recuerdos":
                    pictureBox1.Image = Properties.Resources.R;
                    pictureBox2.Image = Properties.Resources.C;
                    pictureBox3.Image = Properties.Resources.M;
                    pictureBox4.Image = Properties.Resources.CA;
                    pictureBox5.Image = Properties.Resources.V;
                    pictureBox7.Image = Properties.Resources.MAN;
                    pictureBox8.Image = Properties.Resources.MOR;
                    pictureBox9.Image = Properties.Resources.ENA;
                    pictureBox10.Image = Properties.Resources.DE;
                    pictureBox11.Image = Properties.Resources.PA;

                    label1.Text = "Portaretrato - $50";
                    label2.Text = "Cruz - $35";
                    label3.Text = "Mariposa - $45";
                    label4.Text = "Campana - $25";
                    
                    label5.Text = "Virgen - $60";
                    label6.Text = "Manzanas - $70";
                    label7.Text = "Mortero - $40";
                    label8.Text = "Familia - $55";
                    label9.Text = "Delfines negros - $65";
                    label10.Text = "Pantera negra - $25";
                   // label11.Text = "PortaAnillos - $38";
                    break;

                case "Lamparas":
                    pictureBox1.Image = Properties.Resources.B;
                    pictureBox2.Image = Properties.Resources.CUA;
                    pictureBox3.Image = Properties.Resources.A;
                    pictureBox4.Image = Properties.Resources.LA;
                    pictureBox5.Image = Properties.Resources.HO;
                    pictureBox7.Image = Properties.Resources.CO;
                    pictureBox8.Image = Properties.Resources.BA;
                    pictureBox9.Image = Properties.Resources.CU;
                    pictureBox10.Image = Properties.Resources.LAMPI;
                    pictureBox11.Image = Properties.Resources.HON;

                    label1.Text = " Bola - $480";
                    label2.Text = "  Cuadrada - $460";
                    label3.Text = " Angel - $180";
                    label4.Text = " Rectangulo - $490";
                    label5.Text = "  Hongo - $150";
                    label6.Text = " corazon - $190";
                    label7.Text = " Balon - $200";
                    label8.Text = " clindro - $550";
                    label9.Text = " Pino - $175";
                    label10.Text = "Hongo Noche - $200";
                   // label11.Text = "Estilo Rústico - $85";
                    break;

                case "Baño":
                    pictureBox1.Image = Properties.Resources.JA;
                    pictureBox2.Image = Properties.Resources.ES;
                    pictureBox3.Image = Properties.Resources.NE;
                    pictureBox4.Image = Properties.Resources.LAV;
                    pictureBox5.Image = Properties.Resources.ESP;
                    pictureBox7.Image = Properties.Resources.VA;
                    pictureBox8.Image = Properties.Resources.VE;
                    pictureBox9.Image = Properties.Resources.ESPE;
                    pictureBox10.Image = Properties.Resources.NA;
                    pictureBox11.Image = Properties.Resources.CONe;

                    label1.Text = "Jabonera - $130";
                    label2.Text = "Espejo de luz - $550";
                    label3.Text = "Jabonera - $90";
                    label4.Text = "Lavabo - $1200";
                    label5.Text = "Espejo redondo - $600";
                    label6.Text = "Vaso - $90";
                    label7.Text = "Lavabo - $900";
                    label8.Text = "Espejito - $500";
                    label9.Text = "Lavabo - $500";
                    label10.Text = "Juego - $350";
                   // label11.Text = "Contenedor - $50";
                    break;

                default:
                    return;
            }

            // Mostrar imágenes
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox7.Visible = true;
            pictureBox8.Visible = true;
            pictureBox9.Visible = true;
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;

            // Mostrar etiquetas
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            label7.Visible = true;
            label8.Visible = true;
            label9.Visible = true;
            label10.Visible = true;
          //  label11.Visible = true;

        }
        private void AjustarPictureBox()
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            AplicarEstilo();
            this.WindowState = FormWindowState.Maximized;
            // Agrega los ítems al ComboBox
            comboBox1.Items.Add("Recuerdos");
            comboBox1.Items.Add("Lamparas");
            comboBox1.Items.Add("Baño");

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // Cambiar texto y estilo de etiquetas
            labelTitulo.Text = "Bienvenido";
            labelTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            labelTitulo.ForeColor = Color.White;
            labelCatalogo.Text = "Catálogo";
            labelCatalogo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            labelCatalogo.ForeColor = Color.White;
            labelCatalogo.BackColor = Color.DarkSlateGray;
            labelCatalogo.Padding = new Padding(10, 5, 10, 5);
            labelCatalogo.BorderStyle = BorderStyle.FixedSingle;

            // Estilizar botones
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.BackColor = Color.White;
            btnProductos.ForeColor = Color.Black;
            btnProductos.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnProductos.FlatAppearance.BorderSize = 1;
            btnProductos.FlatAppearance.BorderColor = Color.Gray;

            // Fondos
            panelLateral.BackColor = Color.FromArgb(240, 240, 240);
            panelCatalogo.BackColor = Color.White;
            this.BackColor = Color.FromArgb(20, 20, 20);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void panelCatalogo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form6 menu = new Form6();
            menu.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form8 menu = new Form8();
            menu.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form11 nuevoFormulario = new Form11();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Form12 nuevoFormulario = new Form12();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
}
