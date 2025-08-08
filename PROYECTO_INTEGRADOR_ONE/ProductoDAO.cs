using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_ONE
{
    using MySql.Data.MySqlClient;
    using System.Data;
    using System.Windows.Forms;

 
    public class ProductoDAO
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public DataTable ObtenerProductos()
        {
            string consulta = "SELECT * FROM producto";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }


        public void Modificar_Actualizar(int idProducto, decimal nuevoPrecio, int nuevoStock, string nuevoTipo)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "UPDATE producto SET nombre = @nombre, precio = @precio, stock = @stock, tipo = @tipo WHERE id = @id";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                   // cmd.Parameters.AddWithValue("@nombre", nuevoNombre);
                    cmd.Parameters.AddWithValue("@precio", nuevoPrecio);
                    cmd.Parameters.AddWithValue("@stock", nuevoStock);
                    cmd.Parameters.AddWithValue("@tipo", nuevoTipo);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar producto: " + ex.Message);
            }
        }


        public void InsertarProducto(string nombre, decimal precio, int stock, string tipo)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "INSERT INTO productos (nombre, precio, stock, tipo) VALUES (@nombre, @precio, @stock, @tipo)";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar producto: " + ex.Message);
            }
        }



        public void EliminarProducto(int idProducto)
        {
            string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = "DELETE FROM productos WHERE id = @id";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Silencio total en caso de error
            }
        }
        public void ActualizarVista(DataGridView dgv)
        {
            DataTable tabla = ObtenerProductos();

            dgv.DataSource = tabla;

            if (tabla.Columns.Contains("Mostrar"))
                tabla.Columns.Remove("Mostrar");

            tabla.Columns.Add("Mostrar", typeof(string), "CONVERT(id, 'System.String') + ' - ' + nombre");

            
        }
        public DataTable ObtenerSoloIdYNombre()
        {
            string consulta = "SELECT id, nombre FROM productos";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        public DataRow ObtenerProductoPorId(int idProducto)
        {
            string consulta = "SELECT * FROM productos WHERE id = @id";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlCommand cmd = new MySqlCommand(consulta, conexion);
                cmd.Parameters.AddWithValue("@id", idProducto);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                return tabla.Rows.Count > 0 ? tabla.Rows[0] : null;
            }
        }



        public DataTable ObtenerTodos()
        {
            string query = "SELECT id, nombre FROM producto";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

    }
}  