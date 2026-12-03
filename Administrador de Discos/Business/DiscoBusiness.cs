using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dominio;

namespace Business
{
    public class DiscoBusiness
    {
        //metodo para obtener discos
        public List<Disco> Listar()
        {
            List<Disco> lista = new List<Disco>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Select Titulo, CantidadCanciones as 'Cantidad Canciones', E.Descripcion Genero, TP.Descripcion Formato, FechaLanzamiento 'Fecha Lanzamiento', UrlImagenTapa From DISCOS D, ESTILOS E, TIPOSEDICION TP Where D.IdEstilo = E.Id AND D.IdTipoEdicion = TP.Id");
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    //variable auxiliar que almacena el registro actual
                    Disco aux = new Disco();
                    aux.Titulo = (string)datos.Lector["Titulo"];
                    aux.CantidadCanciones = (int)datos.Lector["Cantidad Canciones"];
                    aux.Genero = (string)datos.Lector["Genero"];
                    aux.Formato = (string)datos.Lector["Formato"];
                    aux.FechaLanzamiento = (DateTime)datos.Lector["Fecha Lanzamiento"];
                    aux.UrlImagen = (string)datos.Lector["UrlImagenTapa"];

                    //se lo añade en la lista
                    lista.Add(aux);
                }

                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
           
        }
    }
}
