using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Administrador_de_Discos
{
    internal class DiscoBusiness
    {
        //metodo para obtener discos
        public List<Disco> Listar()
        {
            List<Disco> lista = new List<Disco>();
            //permite la conexion con la DB
            SqlConnection conexion = new SqlConnection();
            //permite enviar comandos a la DB
            SqlCommand comando = new SqlCommand();
            //permite leer la DB
            SqlDataReader lector;

            try
            {
                //conexion a la DB local
                conexion.ConnectionString = "server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true";
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "Select Titulo, CantidadCanciones as 'Cantidad Canciones', E.Descripcion Genero, TP.Descripcion Formato, FechaLanzamiento 'Fecha Lanzamiento', UrlImagenTapa From DISCOS D, ESTILOS E, TIPOSEDICION TP Where D.IdEstilo = E.Id AND D.IdTipoEdicion = TP.Id";
                comando.Connection = conexion;

                //se abre la conexion
                conexion.Open();
                //para que se produzca la lectura
                lector = comando.ExecuteReader();

                //se lee cada registro
                while (lector.Read())
                {
                    //variable auxiliar que almacena el registro actual
                    Disco aux = new Disco();
                    aux.Titulo = (string)lector["Titulo"];
                    aux.CantidadCanciones = (int)lector["Cantidad Canciones"];
                    aux.Genero = (string)lector["Genero"];
                    aux.Formato = (string)lector["Formato"];
                    aux.FechaLanzamiento = (DateTime)lector["Fecha Lanzamiento"];
                    aux.UrlImagen = (string)lector["UrlImagenTapa"];

                    //se lo añade en la lista
                    lista.Add(aux);
                }

                //se cierra conexion
                conexion.Close();
                //si todo funciona bien se devuelve la lista
                return lista;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw ex;
            }


        }
    }
}
