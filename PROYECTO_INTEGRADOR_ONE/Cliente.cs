using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR_ONE
{
    public  class Cliente
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public DataTable ObtenerClientes()
        {
            string consulta = "SELECT * FROM cliente";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        public void InsertarCliente(string nombre, long telefono, string gmail)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                string query = "INSERT INTO cliente (nombre, telefono, gmail) VALUES (@nombre, @telefono, @gmail)";
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@gmail", gmail);
                cmd.ExecuteNonQuery();
            }
        }

        public void ModificarCliente(int idCliente, string nuevoNombre, long nuevoTelefono, string nuevoGmail)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                string query = "UPDATE cliente SET nombre = @nombre, telefono = @telefono, gmail = @gmail WHERE id = @id";
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nuevoNombre);
                cmd.Parameters.AddWithValue("@telefono", nuevoTelefono);
                cmd.Parameters.AddWithValue("@gmail", nuevoGmail);
                cmd.Parameters.AddWithValue("@id", idCliente);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarCliente(int idCliente)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                string query = "DELETE FROM cliente WHERE id = @id";
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@id", idCliente);
                cmd.ExecuteNonQuery();
            }
        }


        public void ActualizarVista(DataGridView dgv)
        {
            DataTable tabla = ObtenerClientes();
            dgv.DataSource = tabla;
        }
    }
}
