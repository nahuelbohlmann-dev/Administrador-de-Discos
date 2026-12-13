using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class TipoedicionBusiness
    {
        private TipoEdicion formato = null;
        public List<TipoEdicion> Listar()
        {
            List<TipoEdicion> lista = new List<TipoEdicion>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Select Id, Descripcion From TIPOSEDICION");
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    TipoEdicion aux = new TipoEdicion();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];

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

        public void Agregar_Formato(TipoEdicion agregar_formato)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Insert Into TIPOSEDICION(Descripcion, Detalles) values ('" + agregar_formato.Descripcion + "','" + agregar_formato.Detalles + "')");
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

        public void Modificar_Formato(TipoEdicion modif_formato)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Update TIPOSEDICION set Descripcion = '" + modif_formato.Descripcion + "', Detalles = '" + modif_formato.Detalles + "' Where Id = " + modif_formato.Id + "");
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
