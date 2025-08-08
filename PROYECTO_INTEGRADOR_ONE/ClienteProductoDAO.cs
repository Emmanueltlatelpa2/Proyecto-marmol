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
    public class ClienteProductoDAO
    {

        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        // ✅ Obtener nombre combinado, cliente, producto, precio y cantidad
        public DataTable ObtenerRelacionesConNombre()
        {
            string consulta = @"
        SELECT 
            CONCAT(cl.nombre, ' - ', pr.nombre) AS relacion,
            cl.nombre AS cliente,
            pr.nombre AS producto,
            pr.precio AS precio,
            cp.cantidad
        FROM cliente_producto cp
        JOIN cliente cl ON cp.id_cliente = cl.id
        JOIN producto pr ON cp.id_producto = pr.id";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // ✅ Insertar nueva relación con cantidad
      



        // ✅ Modificar relación (cliente, producto y cantidad)
        public void ModificarRelacion(int idClienteActual, int idProductoActual, int nuevoIdCliente, int nuevoIdProducto, int nuevaCantidad)
        {
            string query = @"
        UPDATE cliente_producto 
        SET id_cliente = @nuevoCliente, id_producto = @nuevoProducto, cantidad = @cantidad
        WHERE id_cliente = @clienteActual AND id_producto = @productoActual";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nuevoCliente", nuevoIdCliente);
                cmd.Parameters.AddWithValue("@nuevoProducto", nuevoIdProducto);
                cmd.Parameters.AddWithValue("@cantidad", nuevaCantidad);
                cmd.Parameters.AddWithValue("@clienteActual", idClienteActual);
                cmd.Parameters.AddWithValue("@productoActual", idProductoActual);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Eliminar relación por clave compuesta
        public void EliminarRelacion(int idCliente, int idProducto)
        {
            string query = "DELETE FROM cliente_producto WHERE id_cliente = @cliente AND id_producto = @producto";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@cliente", idCliente);
                cmd.Parameters.AddWithValue("@producto", idProducto);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Obtener detalles de las relaciones (cliente + producto + cantidad + precio + categoría)
        public DataTable ObtenerRelacionesDetalladas()
        {
            string consulta = @"
    SELECT 
        cl.id AS id_cliente,
        cl.nombre AS nombre_cliente,
        cl.apellido_pa AS apellido_paterno,
        cl.apellido_ma AS apellido_materno,
        cl.sexo,
        pr.id AS id_producto,
        pr.nombre AS nombre_producto,
        pr.precio AS precio_producto,
        cp.cantidad,
        cat.nombre AS categoria
    FROM cliente_producto cp
    JOIN cliente cl ON cl.id = cp.id_cliente
    JOIN producto pr ON pr.id = cp.id_producto
    JOIN categoria cat ON cat.id = pr.id_categoria;
    ";

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(consulta, conn);
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);
                return tabla;
            }
        }



        // ✅ Obtener todos los clientes (para ComboBox)
        public DataTable ObtenerTodos()
        {
            string query = "SELECT id, nombre FROM cliente";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // ✅ Duplicado útil si se usa en distintas secciones
        public DataTable ObtenerTodosClientes()
        {
            string query = "SELECT id, nombre FROM cliente";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ✅ Obtener productos (para ComboBox)
        public DataTable ObtenerTodosProductos()
        {
            string query = "SELECT id, nombre FROM producto";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ✅ Obtener ID de producto por nombre
        public int ObtenerIdProductoPorNombre(string nombre)
        {
            string query = "SELECT id FROM producto WHERE nombre = @nombre";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
        public DataTable ObtenerClientesDetallado()
        {
            string query = "SELECT id, nombre, apellido_pa, apellido_ma, sexo FROM cliente";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable ObtenerProductosDetallado()
        {
            string query = @"
        SELECT 
            p.id,
            p.nombre,
            p.precio,
            c.nombre AS categoria
        FROM producto p
        JOIN categoria c ON p.id_categoria = c.id";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int ObtenerCantidadPorClienteYProducto(int idCliente, int idProducto)
        {
            string query = "SELECT cantidad FROM cliente_producto WHERE id_cliente = @idCliente AND id_producto = @idProducto";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@idProducto", idProducto);
                object resultado = cmd.ExecuteScalar();
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
        }
        public void InsertarCliente(string nombre, string apellidoPa, string apellidoMa, string sexo)
        {
            string query = "INSERT INTO cliente (nombre, apellido_pa, apellido_ma, sexo) VALUES (@nombre, @ap, @am, @sexo)";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@ap", apellidoPa);
                cmd.Parameters.AddWithValue("@am", apellidoMa);
                cmd.Parameters.AddWithValue("@sexo", sexo);
                cmd.ExecuteNonQuery();
            }
        }


        public void InsertarProducto(string nombre, decimal precio, int idCategoria)
        {
            string query = "INSERT INTO producto (nombre, precio, id_categoria) VALUES (@nombre, @precio, @categoria)";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@categoria", idCategoria);
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertarRelacion(int idCliente, int idProducto, int cantidad)
        {
            string query = "INSERT INTO cliente_producto (id_cliente, id_producto, cantidad) VALUES (@idCliente, @idProducto, @cantidad)";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@idProducto", idProducto);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.ExecuteNonQuery();
            }
        }

        public int InsertarClienteYObtenerId(string nombre, string apellidoPa, string apellidoMa, string sexo)
        {
            string query = "INSERT INTO cliente (nombre, apellido_pa, apellido_ma, sexo) VALUES (@nombre, @ap, @am, @sexo)";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@ap", apellidoPa);
                cmd.Parameters.AddWithValue("@am", apellidoMa);
                cmd.Parameters.AddWithValue("@sexo", sexo);
                cmd.ExecuteNonQuery();

                return (int)cmd.LastInsertedId; // ← Aquí obtienes el ID del nuevo cliente
            }
        }

        public int InsertarProductoYObtenerId(string nombre, decimal precio, int idCategoria)
        {
            string query = "INSERT INTO producto (nombre, precio, id_categoria) VALUES (@nombre, @precio, @categoria)";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                conexion.Open();
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@categoria", idCategoria);
                cmd.ExecuteNonQuery();

                return (int)cmd.LastInsertedId; // ← Aquí obtienes el ID del nuevo producto
            }
        }

        public DataTable ObtenerCategorias()
        {
            string query = "SELECT id, nombre FROM categoria";
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ObtenerTodas()
        {
            string query = "SELECT id, nombre FROM categoria";

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);
                return tabla;
            }
        }



    }
}