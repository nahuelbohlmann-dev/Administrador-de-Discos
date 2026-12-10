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
    //Se podria optimizar AccesoDatos haciendolo un atributo private y nacer en el constructor, para reutilizarlo en Agregar y Modificar
    public class DiscoBusiness
    {
        //metodo para obtener discos
        public List<Disco> Listar()
        {
            List<Disco> lista = new List<Disco>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Select D.Id, Titulo, E.Descripcion Genero, TP.Descripcion Formato, FechaLanzamiento 'Fecha Lanzamiento', UrlImagenTapa From DISCOS D, ESTILOS E, TIPOSEDICION TP Where D.IdEstilo = E.Id AND D.IdTipoEdicion = TP.Id AND D.Activo = 1");
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    //variable auxiliar que almacena el registro actual
                    Disco aux = new Disco();
                    aux.Id = (int)datos.Lector["Id"];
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

        public void Modificar_Disco(Disco modif_disco)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Update DISCOS Set Titulo = '" + modif_disco.Titulo + "', FechaLanzamiento = '" + modif_disco.FechaLanzamiento + "', UrlImagenTapa = '" + modif_disco.UrlImagen + "', IdEstilo = " + modif_disco.Genero.Id + ", IdTipoEdicion = " + modif_disco.Formato.Id + " Where Id = " + modif_disco.Id + "");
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

        public void Eliminar_Disco(int id)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.ConsultaDB("Delete From DISCOS Where Id = " + id + "");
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

        public void Desactivar_Disco(int id)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.ConsultaDB("Update DISCOS set Activo = 0 Where id = " + id + "");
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

        public List<Disco> filtrar(string campo, string criterio, string filtro)
        {
            List<Disco> lista = new List<Disco>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                string consulta = "Select D.Id, Titulo, E.Descripcion Genero, TP.Descripcion Formato, FechaLanzamiento 'Fecha Lanzamiento', UrlImagenTapa From DISCOS D, ESTILOS E, TIPOSEDICION TP Where D.IdEstilo = E.Id AND D.IdTipoEdicion = TP.Id AND D.Activo = 1 AND ";
                
                switch(campo)
                {
                    case "Genero":
                        switch (criterio)
                        {
                            case "Comienza con...":
                                consulta += "E.Descripcion LIKE '" + filtro + "%'";
                                break;
                            case "Contiene a...":
                                consulta += "E.Descripcion LIKE '%" + filtro + "%'";
                                break;
                            case "Termina con...":
                                consulta += "E.Descripcion LIKE '%" + filtro + "'";
                                break;
                        }
                        break;
                    case "Formato":
                        switch (criterio)
                        {
                            case "Comienza con...":
                                consulta += "TP.Descripcion LIKE '" + filtro + "%'";
                                break;
                            case "Contiene a...":
                                consulta += "TP.Descripcion LIKE '%" + filtro + "%'";
                                break;
                            case "Termina con...":
                                consulta += "TP.Descripcion LIKE '%" + filtro + "'";
                                break;
                        }
                        break;
                    case "Fecha Lanzamiento":
                        switch (criterio)
                        {
                            case "Año":
                                consulta += "YEAR(FechaLanzamiento) = '" + filtro + "'";
                                break;
                            case "Mes":
                                consulta += "MONTH(FechaLanzamiento) = '" + filtro + "'";
                                break;
                            case "Fecha exacta (AAAA-MM-DD)":
                                consulta += "FechaLanzamiento = '" + filtro + "'";
                                break;
                        }
                        break;
                }

                //despues de armar la consulta, se la pasa al metodo usual
                datos.ConsultaDB(consulta);
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    //variable auxiliar que almacena el registro actual
                    Disco aux = new Disco();
                    aux.Id = (int)datos.Lector["Id"];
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
    }

}
