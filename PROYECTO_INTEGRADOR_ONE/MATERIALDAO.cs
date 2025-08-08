using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using MySql.Data.MySqlClient;



namespace PROYECTO_INTEGRADOR_ONE
{
    public class MATERIALDAO
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // ✅ Solo trae las columnas que quieres mostrar
        public DataTable ObtenerMateriales()
        {
            string consulta = "SELECT id, nombre, costo, cantidad FROM material";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        public void InsertarMaterial(int id, string nombre, DateTime fecha, decimal largo, decimal ancho, int cantidad, decimal costo)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "INSERT INTO material (id, nombre, fecha, M_largo, M_ancho, cantidad, costo) " +
                                   "VALUES (@id, @nombre, @fecha, @largo, @ancho, @cantidad, @costo)";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@largo", largo);
                    cmd.Parameters.AddWithValue("@ancho", ancho);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@costo", costo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar material: " + ex.Message);
            }
        }

        public void ModificarMaterial(int idMaterial, string nombre, DateTime fecha, decimal largo, decimal ancho, int cantidad, decimal nuevoCosto)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "UPDATE material SET nombre = @nombre, fecha = @fecha, M_largo = @largo, M_ancho = @ancho, cantidad = @cantidad, costo = @costo WHERE id = @id";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@largo", largo);
                    cmd.Parameters.AddWithValue("@ancho", ancho);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@costo", nuevoCosto);
                    cmd.Parameters.AddWithValue("@id", idMaterial);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar material: " + ex.Message);
            }
        }

        public void EliminarMaterial(int idMaterial)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "DELETE FROM material WHERE id = @id";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@id", idMaterial);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar material: " + ex.Message);
            }
        }

        // ✅ Actualiza el DataGridView solo con los campos necesarios
        public void ActualizarVista(DataGridView dgv)
        {
            DataTable tabla = ObtenerMateriales();
            dgv.DataSource = tabla;
        }






    }
}