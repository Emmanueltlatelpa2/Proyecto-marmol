using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_ONE
{
    using System;
    using System.Data;
    using System.Windows.Forms;
    using MySql.Data.MySqlClient;

    public class MATERIAL
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // 🔵 Mostrar materiales junto con cliente (JOIN)
        public DataTable ObtenerMaterialesConClientes()
        {
            string consulta = @"
            SELECT 
                m.id AS ID_Material,
                m.nombre AS Nombre_Material,
                m.fecha,
                m.costo,
                m.cantidad,
                c.id AS ID_Cliente,
                CONCAT(c.nombre, ' ', c.apellido_pa, ' ', c.apellido_ma) AS Nombre_Cliente
            FROM material m
            INNER JOIN cliente c ON m.id_cliente = c.id";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // ✅ Insertar material (requiere id_cliente)
        public void InsertarMaterial(int id, string nombre, DateTime fecha, decimal largo, decimal ancho, int cantidad, decimal costo, int idCliente)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = @"INSERT INTO material (id, nombre, fecha, M_largo, M_ancho, cantidad, costo, id_cliente) 
                                 VALUES (@id, @nombre, @fecha, @largo, @ancho, @cantidad, @costo, @idCliente)";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@largo", largo);
                    cmd.Parameters.AddWithValue("@ancho", ancho);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@costo", costo);
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar material: " + ex.Message);
            }
        }

        // ✅ Modificar material
        public void ModificarMaterial(int idMaterial, string nombre, DateTime fecha, decimal largo, decimal ancho, int cantidad, decimal nuevoCosto, int idCliente)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    string query = @"UPDATE material 
                                 SET nombre = @nombre, fecha = @fecha, M_largo = @largo, M_ancho = @ancho, 
                                     cantidad = @cantidad, costo = @costo, id_cliente = @idCliente 
                                 WHERE id = @id";
                    conexion.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@largo", largo);
                    cmd.Parameters.AddWithValue("@ancho", ancho);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@costo", nuevoCosto);
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    cmd.Parameters.AddWithValue("@id", idMaterial);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar material: " + ex.Message);
            }
        }

        // ✅ Eliminar material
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

        // ✅ Actualizar DataGridView con materiales y clientes
        public void ActualizarVistaMaterialesConClientes(DataGridView dgv)
        {
            dgv.DataSource = ObtenerMaterialesConClientes();
        }

        // ✅ Obtener solo materiales (opcional)
        public DataTable ObtenerMaterialesConFecha()
        {
            string consulta = "SELECT id, nombre, fecha, costo, cantidad FROM material";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // ✅ Obtener solo clientes (opcional)
        public DataTable ObtenerClientes()
        {
            string consulta = "SELECT id, nombre, apellido_pa, apellido_ma FROM cliente";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

    }
}