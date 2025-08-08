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

    
    public partial class Form8 : Form
    {
        ClienteProductoDAO dao = new ClienteProductoDAO();
        int idRelacionSeleccionada = -1;
        public Form8()
        {
            InitializeComponent();
            this.Controls.Add(panelDerecho); // Se superpone a la derecha

            

            this.WindowState = FormWindowState.Maximized;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 80; // altura fija (ajústala según tu gusto)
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
        private DataTable tablaClientes;

        private void LlenarComboClientesPorID()
        {
            ClienteProductoDAO dao = new ClienteProductoDAO();
            tablaClientes = dao.ObtenerClientesDetallado(); // Este método debe traer id, nombre, apellido_pa, apellido_ma, sexo

            comboClientes.DisplayMember = "id";       // Muestra solo el ID
            comboClientes.ValueMember = "id";         // Valor real que se usa
            comboClientes.DataSource = tablaClientes;
        }
        private void comboClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboClientes.SelectedItem is DataRowView fila)
            {
               // MessageBox.Show("Cliente seleccionado: " + fila["id"]);  // ✅ Esto DEBE aparecer

                txtNombreCliente.Text = fila["nombre"].ToString();
                txtApellidoPaterno.Text = fila["apellido_pa"].ToString();
                txtApellidoMaterno.Text = fila["apellido_ma"].ToString();
                txtSexo.Text = fila["sexo"].ToString();
            }
            else
            {
              //  MessageBox.Show("comboClientes.SelectedItem es NULL o no es un DataRowView");
            }
        }
        private DataTable tablaProductos;

        private void LlenarComboProductosPorID()
        {
            ClienteProductoDAO dao = new ClienteProductoDAO();
            tablaProductos = dao.ObtenerProductosDetallado();

            // Mostrar solo el ID del producto
            comboProductos.DisplayMember = "id";   // lo que ve el usuario
            comboProductos.ValueMember = "id";     // valor real
            comboProductos.DataSource = tablaProductos;

            comboProductos.SelectedIndexChanged += comboProductos_SelectedIndexChanged;
        }


        private void comboProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboProductos.SelectedItem is DataRowView filaProd && comboClientes.SelectedItem is DataRowView filaCliente)
            {
                int idProducto = Convert.ToInt32(filaProd["id"]);
                int idCliente = Convert.ToInt32(filaCliente["id"]);

                // Llenar campos del producto
                txtNombreProducto.Text = filaProd["nombre"].ToString();
                txtPrecioProducto.Text = filaProd["precio"].ToString();
                txtCategoria.Text = filaProd["categoria"].ToString();

                // Buscar cantidad cliente-producto
                ClienteProductoDAO dao = new ClienteProductoDAO();
                int cantidad = dao.ObtenerCantidadPorClienteYProducto(idCliente, idProducto);
                txtCantidad.Text = cantidad.ToString();
            }
        }








        private void Form8_Load(object sender, EventArgs e)
        {
            //CargarCombos();

            ClienteProductoDAO dao = new ClienteProductoDAO();
            dgv.DataSource = dao.ObtenerRelacionesDetalladas();


            comboClientes.SelectedIndexChanged += comboClientes_SelectedIndexChanged;


            tablaClientes = dao.ObtenerClientesDetallado();  // Debe traer columnas: id, nombre, apellido_pa, apellido_ma, sexo

            comboClientes.DisplayMember = "id";     // Muestra el ID en el ComboBox
            comboClientes.ValueMember = "id";       // El valor real es el ID
            comboClientes.DataSource = tablaClientes;



            tablaProductos = dao.ObtenerProductosDetallado();
            comboProductos.DisplayMember = "nombre";   // Muestra solo el nombre
            comboProductos.ValueMember = "id";         // El valor real es el ID
            comboProductos.DataSource = tablaProductos;

            comboProductos.SelectedIndexChanged += comboProductos_SelectedIndexChanged; 


                    LlenarComboClientesPorID();
            LlenarComboProductosPorID();


         
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila para eliminar.");
                return;
            }

            int idCliente = Convert.ToInt32(dgv.CurrentRow.Cells["id_cliente"].Value);
            string nombreProducto = dgv.CurrentRow.Cells["nombre_producto"].Value.ToString();

            // Buscar ID del producto por nombre
            int idProducto = dao.ObtenerIdProductoPorNombre(nombreProducto);

            dao.EliminarRelacion(idCliente, idProducto);
            MessageBox.Show("Relación eliminada.");
            CargarRelaciones();
        }

        private void button3_Click(object sender, EventArgs e)
       
        {
           
        }

        
        

        private void button2_Click(object sender, EventArgs e)
        {
            Form menu = new Form2();
            menu.Show();
            this.Hide();
        }
        private void CargarRelaciones()
        {
            dgv.DataSource = dao.ObtenerRelacionesDetalladas();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            Form2 menu = new Form2();
            menu.Show();
            this.Hide(); 
        }

        private void panelDerecho_Paint(object sender, PaintEventArgs e)
        {

        }






        // MessageBox.Show("Error al insertar la relación: " + ex.Message);

    }

}

