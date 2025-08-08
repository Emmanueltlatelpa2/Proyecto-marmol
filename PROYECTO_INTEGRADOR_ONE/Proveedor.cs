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
    public class Proveedor
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // Mostrar datos combinados proveedor + material + cantidad
        public DataTable ObtenerDatosProveedorMaterial()
        {
            string consulta = @"
        SELECT 
            p.id AS ID_Proveedor,
            p.nombre AS Nombre_Proveedor,
            m.id AS ID_Material,
            m.nombre AS Nombre_Material,
            m.cantidad AS Cantidad,
            m.costo AS Costo,
            m.fecha AS Fecha
        FROM proveedor p
        INNER JOIN material m ON m.id_proveedor = p.id;
    ";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // Insertar proveedor + material
        public void InsertarProveedorMaterial(string nombreProveedor, string nombreMaterial, decimal costo, DateTime fecha)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                string queryProveedor = "INSERT INTO proveedor (nombre) VALUES (@nombreProveedor); SELECT LAST_INSERT_ID();";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@nombreProveedor", nombreProveedor);
                int idProveedor = Convert.ToInt32(cmdProveedor.ExecuteScalar());

                string queryMaterial = "INSERT INTO material (nombre, costo, fecha, id_proveedor) VALUES (@nombreMaterial, @costo, @fecha, @idProveedor)";
                MySqlCommand cmdMaterial = new MySqlCommand(queryMaterial, conexion);
                cmdMaterial.Parameters.AddWithValue("@nombreMaterial", nombreMaterial);
                cmdMaterial.Parameters.AddWithValue("@costo", costo);
                cmdMaterial.Parameters.AddWithValue("@fecha", fecha);
                cmdMaterial.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdMaterial.ExecuteNonQuery();
            }
        }

        // Modificar proveedor + material
        public void ModificarProveedorMaterial(int idProveedor, string nuevoNombreProveedor, int idMaterial, string nuevoNombreMaterial, decimal nuevoCosto, DateTime nuevaFecha)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                string queryProveedor = "UPDATE proveedor SET nombre = @nombre WHERE id = @idProveedor";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@nombre", nuevoNombreProveedor);
                cmdProveedor.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdProveedor.ExecuteNonQuery();

                string queryMaterial = "UPDATE material SET nombre = @nombre, costo = @costo, fecha = @fecha WHERE id = @idMaterial";
                MySqlCommand cmdMaterial = new MySqlCommand(queryMaterial, conexion);
                cmdMaterial.Parameters.AddWithValue("@nombre", nuevoNombreMaterial);
                cmdMaterial.Parameters.AddWithValue("@costo", nuevoCosto);
                cmdMaterial.Parameters.AddWithValue("@fecha", nuevaFecha);
                cmdMaterial.Parameters.AddWithValue("@idMaterial", idMaterial);
                cmdMaterial.ExecuteNonQuery();
            }
        }

        // Eliminar proveedor + material
        public void EliminarProveedorMaterial(int idProveedor, int idMaterial)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                string queryMaterial = "DELETE FROM material WHERE id = @idMaterial";
                MySqlCommand cmdMaterial = new MySqlCommand(queryMaterial, conexion);
                cmdMaterial.Parameters.AddWithValue("@idMaterial", idMaterial);
                cmdMaterial.ExecuteNonQuery();

                string queryProveedor = "DELETE FROM proveedor WHERE id = @idProveedor";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdProveedor.ExecuteNonQuery();
            }
        }

        // Mostrar en DataGridView
        public void MostrarMaterialEnDataGrid(DataGridView dgv)
        {
            dgv.DataSource = ObtenerDatosProveedorMaterial();
        }


    }
}