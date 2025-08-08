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
    public class Cotizacion
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // Obtener nombre y precio del producto
        public DataRow ObtenerProductoPorId(int idProducto)
        {
            string query = "SELECT nombre, precio FROM productos WHERE id = @id";
            using (var conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    using (var adaptador = new MySqlDataAdapter(cmd))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        return tabla.Rows.Count > 0 ? tabla.Rows[0] : null;
                    }
                }
            }
        }

        // Calcular total de la cotización y tiempo de entrega
        public (decimal total, int diasEntrega) CalcularCotizacion(decimal precioUnitario, int cantidad)
        {
            decimal total = precioUnitario * cantidad;
            int diasEntrega = cantidad * 2; // 2 días por unidad como ejemplo
            return (total, diasEntrega);
        }

        // Obtener stock actual de un producto
        public int ObtenerStockProducto(int idProducto)
        {
            string query = "SELECT stock FROM productos WHERE id = @id";
            using (var conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // Actualizar el stock de un producto
        public void ActualizarStock(int idProducto, int nuevoStock)
        {
            string query = "UPDATE productos SET stock = @stock WHERE id = @id";
            using (var conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@stock", nuevoStock);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}
