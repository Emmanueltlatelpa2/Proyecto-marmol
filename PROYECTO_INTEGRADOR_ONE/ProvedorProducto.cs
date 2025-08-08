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
    public class ProvedorProducto
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // ✅ Mostrar los datos combinados en DataGridView
        public DataTable ObtenerDatosProveedorProducto()
        {
            string consulta = @"
            SELECT 
                p.id AS ID_Proveedor,
                p.nombre AS Nombre_Proveedor,
                pr.id AS ID_Producto,
                pr.nombre AS Nombre_Producto,
                cp.cantidad AS Cantidad,
                pr.precio AS Precio,
                pr.fecha AS Fecha
            FROM proveedor p
            INNER JOIN producto pr ON pr.id_proveedor = p.id
            LEFT JOIN cliente_producto cp ON cp.id_producto = pr.id
        ";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // ✅ Insertar proveedor y producto
        public void InsertarProveedorProducto(string nombreProveedor, string nombreProducto, decimal precio, DateTime fecha)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                // Insertar proveedor
                string queryProveedor = "INSERT INTO proveedor (nombre) VALUES (@nombreProveedor); SELECT LAST_INSERT_ID();";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@nombreProveedor", nombreProveedor);
                int idProveedor = Convert.ToInt32(cmdProveedor.ExecuteScalar());

                // Insertar producto
                string queryProducto = "INSERT INTO producto (nombre, precio, fecha, id_proveedor) VALUES (@nombreProducto, @precio, @fecha, @idProveedor)";
                MySqlCommand cmdProducto = new MySqlCommand(queryProducto, conexion);
                cmdProducto.Parameters.AddWithValue("@nombreProducto", nombreProducto);
                cmdProducto.Parameters.AddWithValue("@precio", precio);
                cmdProducto.Parameters.AddWithValue("@fecha", fecha);
                cmdProducto.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdProducto.ExecuteNonQuery();
            }
        }

        // ✅ Modificar proveedor y producto
        public void ModificarProveedorProducto(int idProveedor, string nuevoNombreProveedor, int idProducto, string nuevoNombreProducto, decimal nuevoPrecio, DateTime nuevaFecha)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                string queryProveedor = "UPDATE proveedor SET nombre = @nombre WHERE id = @idProveedor";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@nombre", nuevoNombreProveedor);
                cmdProveedor.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdProveedor.ExecuteNonQuery();

                string queryProducto = "UPDATE producto SET nombre = @nombre, precio = @precio, fecha = @fecha WHERE id = @idProducto";
                MySqlCommand cmdProducto = new MySqlCommand(queryProducto, conexion);
                cmdProducto.Parameters.AddWithValue("@nombre", nuevoNombreProducto);
                cmdProducto.Parameters.AddWithValue("@precio", nuevoPrecio);
                cmdProducto.Parameters.AddWithValue("@fecha", nuevaFecha);
                cmdProducto.Parameters.AddWithValue("@idProducto", idProducto);
                cmdProducto.ExecuteNonQuery();
            }
        }

        // ✅ Eliminar proveedor y producto
        public void EliminarProveedorProducto(int idProveedor, int idProducto)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();

                // Eliminar producto
                string queryProducto = "DELETE FROM producto WHERE id = @idProducto";
                MySqlCommand cmdProducto = new MySqlCommand(queryProducto, conexion);
                cmdProducto.Parameters.AddWithValue("@idProducto", idProducto);
                cmdProducto.ExecuteNonQuery();

                // Eliminar proveedor
                string queryProveedor = "DELETE FROM proveedor WHERE id = @idProveedor";
                MySqlCommand cmdProveedor = new MySqlCommand(queryProveedor, conexion);
                cmdProveedor.Parameters.AddWithValue("@idProveedor", idProveedor);
                cmdProveedor.ExecuteNonQuery();
            }
        }

        // ✅ Mostrar en DataGridView
        public void MostrarEnDataGrid(DataGridView dgv)
        {
            dgv.DataSource = ObtenerDatosProveedorProducto();
        }
    }
}
