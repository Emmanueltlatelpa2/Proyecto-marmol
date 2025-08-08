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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            this.Controls.Add(panelDerecho); // Se superpone a la derecha

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlanoDatos plano = new PlanoDatos();
            dgv.DataSource = plano.ObtenerDatosPlano();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClaseMaterial claseMat = new ClaseMaterial();
            dgv.DataSource = claseMat.ObtenerReporteMaterial();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClaseMaterialNombre clase = new ClaseMaterialNombre();
            dgv.DataSource = clase.ObtenerMaterialConNombre();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 menu = new Form2();
            menu.Show();
            this.Hide();
        }
    }
}
