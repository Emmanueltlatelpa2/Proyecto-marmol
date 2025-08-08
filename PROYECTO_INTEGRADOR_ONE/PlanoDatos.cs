using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;


namespace PROYECTO_INTEGRADOR_ONE
{
    public class PlanoDatos
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public DataTable ObtenerDatosPlano()
        {
            string query = @"
            SELECT 
                p.nombre AS Nombre_del_Producto, 
                m.nombre AS Nombre_del_Material, 
                m.costo AS Costo
            FROM 
                material m
            INNER JOIN 
                productos p ON m.id_producto = p.id;";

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
