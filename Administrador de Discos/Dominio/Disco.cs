using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Disco
    {
        public string Titulo { get; set; }
        public Estilo Genero { get; set; }
        public TipoEdicion Formato { get; set; }
        public DateTime FechaLanzamiento { get; set; }
        public string UrlImagen { get; set; }
    }
}
