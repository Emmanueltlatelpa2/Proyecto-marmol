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
    public partial class Form7 : Form
    {

        Proveedor dao = new Proveedor();
        public Form7()
        {
            InitializeComponent(); // ✅ Esto está bien
           

            labelTitulo.Text = "Proveedor";
            labelTitulo.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            labelTitulo.Dock = DockStyle.Bottom;
            labelTitulo.TextAlign = ContentAlignment.MiddleCenter;
            labelTitulo.Height = 50; // Altura del label
            labelTitulo.AutoSize = false;

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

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
        


        private void button3_Click(object sender, EventArgs e)
        {
        }
        private void CargarDatos()
        {
            Proveedor dao = new Proveedor();
            dgv.DataSource = dao.ObtenerDatosProveedorMaterial();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)


            Proveedor dao = new Proveedor();
            dao.MostrarMaterialEnDataGrid(dgv);

            CargarDatos();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void LimpiarCampos()
        {
            txtIdProveedor.Clear();
            txtNombreProveedor.Clear();
            txtIdMaterial.Clear();
            txtNombreMaterial.Clear();
            txtCantidad.Clear();
            txtCosto.Clear();
            dtpFecha.Value = DateTime.Now;
        }


        private void btnConsulta_Click(object sender, EventArgs e)
        {
           
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    Proveedor dao = new Proveedor();

                    int idProveedor = Convert.ToInt32(dgv.CurrentRow.Cells["ID_Proveedor"].Value);
                    int idMaterial = Convert.ToInt32(dgv.CurrentRow.Cells["ID_Material"].Value);

                    string nuevoNombreProveedor = txtNombreProveedor.Text;
                    string nuevoNombreMaterial = txtNombreMaterial.Text;
                    int nuevaCantidad = int.Parse(txtCantidad.Text);
                    decimal nuevoCosto = decimal.Parse(txtCosto.Text);
                    DateTime nuevaFecha = dtpFecha.Value;

                    dao.ModificarProveedorMaterial(idProveedor, nuevoNombreProveedor, idMaterial, nuevoNombreMaterial, nuevoCosto, nuevaFecha);

                    MessageBox.Show("Datos modificados correctamente.");
                    LimpiarCampos();
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Selecciona una fila para modificar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
            ;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                Proveedor dao = new Proveedor();
                string nombreProveedor = txtNombreProveedor.Text;
                string nombreMaterial = txtNombreMaterial.Text;
                int cantidad = int.Parse(txtCantidad.Text);
                decimal costo = decimal.Parse(txtCosto.Text);
                DateTime fecha = dtpFecha.Value;

                dao.InsertarProveedorMaterial(nombreProveedor, nombreMaterial, costo, fecha);
                MessageBox.Show("Datos insertados correctamente.");

                LimpiarCampos();
                // Recargar el DataGridView
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    Proveedor dao = new Proveedor();

                    int idProveedor = Convert.ToInt32(dgv.CurrentRow.Cells["ID_Proveedor"].Value);
                    int idMaterial = Convert.ToInt32(dgv.CurrentRow.Cells["ID_Material"].Value);

                    dao.EliminarProveedorMaterial(idProveedor, idMaterial);

                    MessageBox.Show("Datos eliminados correctamente.");
                    LimpiarCampos();
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Selecciona una fila para eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void btnActualizar_Click(object sender, EventArgs e)
        //{
        //   new  Proveedor().ActualizarVista(dgv);
        //}
    }
}
