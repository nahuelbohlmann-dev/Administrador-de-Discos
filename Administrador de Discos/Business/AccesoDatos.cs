using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class AccesoDatos
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        //leer el lector desde afuera. Solo leerlo, no escribirlo
        public SqlDataReader Lector
        {
            get { return lector; }
        }

        //constructor
        public AccesoDatos()
        {
            conexion = new SqlConnection();
            conexion.ConnectionString = "server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true";
            comando = new SqlCommand();
        }

        public void ConsultaDB(string consulta)
        {
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta;
        }

        public void LecturaDB()
        {
            comando.Connection = conexion;

            try
            {
                //se abre la conexion
                conexion.Open();
                //para que se produzca la lectura
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //ExecuteNonQuery, ejecutar accion no consulta contra la DB

        public void AccionDB()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void CerrarConexion()
        {
            if (lector != null)
                lector.Close();
            conexion.Close();
        }
    }
}
