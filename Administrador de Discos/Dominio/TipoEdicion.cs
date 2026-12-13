using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class TipoEdicion
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        
        public string Detalles { get; set; }

        //para que no devuelva "Dominio.TipoEdicion", sino que devuelva la descripcion que contiene
        public override string ToString()
        {
            return Descripcion;
        }
    }
}
