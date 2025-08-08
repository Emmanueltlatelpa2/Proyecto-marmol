using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR_ONE
{
    public  class Catalogo
    {
        private ComboBox comboCategorias;
        private PictureBox pictureBox;
        private Button btnAnterior;
        private Button btnSiguiente;
        private Dictionary<string, List<Image>> imagenesPorCategoria;
        private int indiceActual = 0;
        private Form form2;  // formulario donde agregar controles

        public Catalogo(Form form, Point comboLocation, Point pictureLocation, Size pictureSize, Point btnAntLocation, Point btnSigLocation)
        {
            this.form2 = form;

            // Crear controles
            comboCategorias = new ComboBox();
            pictureBox = new PictureBox();
            btnAnterior = new Button();
            btnSiguiente = new Button();

            // Configurar ComboBox
            comboCategorias.Location = comboLocation;
            comboCategorias.Width = 150;
            comboCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCategorias.SelectedIndexChanged += ComboCategorias_SelectedIndexChanged;

            // Configurar PictureBox
            pictureBox.Location = pictureLocation;
            pictureBox.Size = pictureSize;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;

            // Configurar botones
            btnAnterior.Text = "Anterior";
            btnAnterior.Location = btnAntLocation;
            btnAnterior.Click += BtnAnterior_Click;

            btnSiguiente.Text = "Siguiente";
            btnSiguiente.Location = btnSigLocation;
            btnSiguiente.Click += BtnSiguiente_Click;

            // Agregar controles al formulario
            form.Controls.Add(comboCategorias);
            form.Controls.Add(pictureBox);
            form.Controls.Add(btnAnterior);
            form.Controls.Add(btnSiguiente);

            // Inicializar diccionario de imágenes
            imagenesPorCategoria = new Dictionary<string, List<Image>>();
        }

        // Método para agregar categoría con lista de imágenes
        public void AgregarCategoria(string categoria, List<Image> imagenes)
        {
            if (!imagenesPorCategoria.ContainsKey(categoria))
            {
                imagenesPorCategoria[categoria] = imagenes;
                comboCategorias.Items.Add(categoria);

                // Seleccionar el primer ítem si es el primero agregado
                if (comboCategorias.Items.Count == 1)
                    comboCategorias.SelectedIndex = 0;
            }
        }

        private void ComboCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            indiceActual = 0;
            MostrarImagenActual();
        }

        private void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (comboCategorias.SelectedItem == null) return;
            string categoria = comboCategorias.SelectedItem.ToString();
            if (imagenesPorCategoria.ContainsKey(categoria))
            {
                indiceActual--;
                if (indiceActual < 0)
                    indiceActual = imagenesPorCategoria[categoria].Count - 1;
                MostrarImagenActual();
            }
        }

        private void BtnSiguiente_Click(object sender, EventArgs e)
        {
            if (comboCategorias.SelectedItem == null) return;
            string categoria = comboCategorias.SelectedItem.ToString();
            if (imagenesPorCategoria.ContainsKey(categoria))
            {
                indiceActual++;
                if (indiceActual >= imagenesPorCategoria[categoria].Count)
                    indiceActual = 0;
                MostrarImagenActual();
            }
        }

        private void MostrarImagenActual()
        {
            if (comboCategorias.SelectedItem == null) return;
            string categoria = comboCategorias.SelectedItem.ToString();

            if (imagenesPorCategoria.ContainsKey(categoria) && imagenesPorCategoria[categoria].Count > 0)
            {
                pictureBox.Image = imagenesPorCategoria[categoria][indiceActual];
            }
            else
            {
                pictureBox.Image = null;
            }
        }
    }
}
