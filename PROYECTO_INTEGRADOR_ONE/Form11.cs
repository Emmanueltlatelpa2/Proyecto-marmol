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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;


            label.Text = "Material";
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelDerecho_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form11_Load(object sender, EventArgs e)
        {
            MATERIALDAO dao = new MATERIALDAO();
            dao.ActualizarVista(dgv);
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)
        }

        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }
    }
}
