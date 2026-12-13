using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class EstiloBusiness
    {
        public List<Estilo> Listar()
        {
            List<Estilo> lista = new List<Estilo>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Select Id, Descripcion From ESTILOS");
                datos.LecturaDB();

                while (datos.Lector.Read())
                {
                    Estilo aux = new Estilo();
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

        public void Agregar_Genero(Estilo nuevo_genero)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.ConsultaDB("Insert Into ESTILOS(Descripcion, Detalles) values('" + nuevo_genero.Descripcion + "','" + nuevo_genero.Detalles + "')");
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

        public void Modificar_Genero(Estilo modif_genero)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.ConsultaDB("Update ESTILOS set Descripcion = '" + modif_genero.Descripcion + "', Detalles = '" + modif_genero.Detalles + "' Where id = " + modif_genero.Id + "");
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
