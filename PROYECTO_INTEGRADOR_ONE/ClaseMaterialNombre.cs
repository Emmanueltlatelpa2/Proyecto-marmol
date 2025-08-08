using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;
namespace PROYECTO_INTEGRADOR_ONE
{
    public class ClaseMaterialNombre
    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public DataTable ObtenerMaterialConNombre()
        {
            string query = @"
            SELECT 
                m.id AS 'ID Material',
                m.nombre AS 'Nombre del Material',
                pr.nombre AS 'Proveedor',
                m.costo AS 'Costo',
                m.fecha AS 'Fecha',
                m.M_largo AS 'Largo',
                m.M_ancho AS 'Ancho',
                m.cantidad AS 'Cantidad'
            FROM 
                material m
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
