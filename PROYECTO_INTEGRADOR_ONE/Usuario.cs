using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PROYECTO_INTEGRADOR_ONE
{
    public class Usuario

    {
        private string cadenaConexion = "Server=127.0.0.1;Port=3306;Database=tiendaM;Uid=root;Pwd=;";

        public bool Validar(string gmail, string contrasena)
        {
            try
            {
                using (var conexion = new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "SELECT COUNT(*) FROM usuario WHERE gmail = @gmail AND contrasena = @contrasena";
                    using (var cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@gmail", gmail);
                        cmd.Parameters.AddWithValue("@contrasena", contrasena);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Validar: " + ex.Message);
                return false;
            }
        }

        public bool Registrar(string gmail, string contrasena)
        {
            try
            {
                using (var conexion = new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    if (ExisteCorreo(gmail, conexion))
                        return false;

                    string insertQuery = "INSERT INTO usuario (gmail, contrasena) VALUES (@gmail, @contrasena)";
                    using (var cmd = new MySqlCommand(insertQuery, conexion))
                    {
                        cmd.Parameters.AddWithValue("@gmail", gmail);
                        cmd.Parameters.AddWithValue("@contrasena", contrasena);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Registrar: " + ex.Message);
                return false;
            }
        }

        private bool ExisteCorreo(string gmail, MySqlConnection conexion)
        {
            string query = "SELECT COUNT(*) FROM usuario WHERE gmail = @gmail";
            using (var cmd = new MySqlCommand(query, conexion))
            {
                cmd.Parameters.AddWithValue("@gmail", gmail);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}



