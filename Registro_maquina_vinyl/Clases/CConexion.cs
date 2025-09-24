using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Registro_maquina_vinyl.Clases
{
    internal class CConexion
    {
        SqlConnection conex = new SqlConnection();

        static string servidor = "GUADSPRODAPP01";
        static string bd = "TCMXParos";
        static string usuario = "TCMXParosUsr";
        static string password = "S1st3m!Usr@6";
        static string puerto = "1433";

        string cadena_conexion = "server=" + servidor + ";" + "user id=" + usuario + ";" + "password=" + password + ";" +
            "database=" + bd + ";";

        public SqlConnection establecerConexion()
        {
            try
            {
                conex.ConnectionString = cadena_conexion;
                conex.Open();
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo conectar a la base de datos\nerror:" + e.ToString());
            }

            return conex;
        }

        public SqlConnection cerrarConexion()
        {
            conex.Close();
            return conex;
        }
    }
}
