using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dominio;
using System.Net;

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
                datos.ConsultaDB("Select Titulo, E.Descripcion Genero, TP.Descripcion Formato, FechaLanzamiento 'Fecha Lanzamiento', UrlImagenTapa From DISCOS D, ESTILOS E, TIPOSEDICION TP Where D.IdEstilo = E.Id AND D.IdTipoEdicion = TP.Id");
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    //variable auxiliar que almacena el registro actual
                    Disco aux = new Disco();
                    aux.Titulo = (string)datos.Lector["Titulo"];
                    aux.Genero = new Estilo();
                    aux.Genero.Descripcion = (string)datos.Lector["Genero"];
                    aux.Formato = new TipoEdicion();
                    aux.Formato.Descripcion = (string)datos.Lector["Formato"];
                    aux.FechaLanzamiento = (DateTime)datos.Lector["Fecha Lanzamiento"];

                    //se verifica si UrlImagen no es NULL. Si no es NULL se lee, si no se lee
                    //como no se lee, queda un string vacio y se muestra la imagen por default
                    if (!(datos.Lector["UrlImagenTapa"] is DBNull))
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

        public void Agregar_Disco(Disco nuevo_disco)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.ConsultaDB("Insert Into DISCOS(Titulo, FechaLanzamiento, UrlImagenTapa, IdEstilo, IdTipoEdicion) values('" + nuevo_disco.Titulo + "','" + nuevo_disco.FechaLanzamiento + "','" + nuevo_disco.UrlImagen + "','" + nuevo_disco.Genero.Id + "','" + nuevo_disco.Formato.Id + "')");
                datos.AccionDB();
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
