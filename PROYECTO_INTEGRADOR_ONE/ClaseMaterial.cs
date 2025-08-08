using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;


namespace PROYECTO_INTEGRADOR_ONE
{
    public  class ClaseMaterial
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public DataTable ObtenerReporteMaterial()
        {
            string query = @"
            SELECT 
                pr.nombre AS 'Proveedor',
                p.nombre AS 'Producto',
                m.cantidad AS 'Cantidad',
                m.costo AS 'Costo',
                m.fecha AS 'Fecha'
            FROM 
                material m
            JOIN 
                productos p ON m.id_producto = p.id
            JOIN 
                proveedor pr ON m.id_proveedor = pr.id;";

            using (var conexion = new MySqlConnection(cadenaConexion))
            {
                MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }
    }
}
