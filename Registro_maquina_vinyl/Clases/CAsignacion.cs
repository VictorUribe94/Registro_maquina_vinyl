using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
    internal class CAsignacion
    {

        public void obtenerNombre(List<String> nombres)
        {
            CConexion objConexion = new CConexion();
            string query = "select * from asignacion_maquinas_vinyl order by numero_maquina;";
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, objConexion.establecerConexion());
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dtR in dt.Rows)
                    {
                        nombres.Add(dtR["numero_maquina"].ToString());
                    }
                }
                objConexion.cerrarConexion();
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo establecer conexion con la base de datos!");
            }
        }
        public String seleccionarMaquina(String maquina, TextBox txtCOM)
        {
            String direccionIP = "";
            CConexion objConexion = new CConexion();
            string query = "select * from asignacion_maquinas_vinyl where numero_maquina='" + maquina + "';";
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, objConexion.establecerConexion());
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dtR in dt.Rows)
                    {
                        direccionIP = dtR["direccion_ip"].ToString();
                        txtCOM.Text = dtR["strPuerto"].ToString();
                    }
                }
                objConexion.cerrarConexion();
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo establecer conexion con la base de datos!");
            }
            return direccionIP;
        }

        public void actualizarIp(String maquina, String direccionIp, String Com)
        {
            try
            {
                CConexion objConexion = new CConexion();
                string query = "update asignacion_maquinas_vinyl set direccion_ip='" +
                direccionIp + "', strPuerto='" + Com + "' where numero_maquina='" + maquina + "';";

                SqlCommand myCommand = new SqlCommand(query, objConexion.establecerConexion());
                SqlDataReader reader = myCommand.ExecuteReader();
                while (reader.Read())
                {

                }
                objConexion.cerrarConexion();
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo actualizar!\nError: \n" + e.ToString());
            }
        }
    }
}
